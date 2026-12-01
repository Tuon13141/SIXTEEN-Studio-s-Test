using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHeart : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button _addHeart;
    [SerializeField] private TextMeshProUGUI _quantityHeart;
    [SerializeField] private TextMeshProUGUI _maxHeart;
    [SerializeField] private TextMeshProUGUI _timeHeart;

    [Header("Icon")]
    [SerializeField] private Image _heart;
    [SerializeField] private Sprite _heartNormal;
    [SerializeField] private Sprite _heartInfinity;

    [Header("+")]
    [SerializeField] private GameObject add;

    private IDisposable _heartSubscription;
    private float _nextTimerRefresh;

    private void Awake()
    {
        ResolveReferences();
        UpdateHeartUI();
    }

    private void Start()
    {
        ResolveReferences();
        if (_addHeart != null)
        {
            _addHeart.onClick.RemoveListener(OnClickAddHeart);
            _addHeart.onClick.AddListener(OnClickAddHeart);
        }
        UpdateHeartUI();
    }

    private void OnClickAddHeart()
    {
        Debug.Log("[UIHeart] Clicked Add Heart.");
    }

    private void OnEnable()
    {
        ResolveReferences();
        _heartSubscription?.Dispose();
        _heartSubscription = GameData.Heart.Subscribe(_ => UpdateHeartUI());
        GameManager.On_UpdateHeart -= UpdateHeartUI;
        GameManager.On_UpdateHeart += UpdateHeartUI;
        UpdateHeartUI();
    }

    private void OnDisable()
    {
        _heartSubscription?.Dispose();
        _heartSubscription = null;
        GameManager.On_UpdateHeart -= UpdateHeartUI;
    }

    private void Update()
    {
        if (Time.unscaledTime < _nextTimerRefresh) return;
        _nextTimerRefresh = Time.unscaledTime + 1f;
        HeartSystem.RecoverHeart();
        UpdateHeartUI();
    }

    private void UpdateHeartUI()
    {
        if (HeartSystem.IsInfinity()) UpdateInfinityUI();
        else UpdateNormalUI();
    }

    private void UpdateNormalUI()
    {
        int heart = GameData.HeartBalance;
        int maxHeart = HeartSystem.MaxHeart;
        bool isFull = heart >= maxHeart;

        if (_quantityHeart != null)
        {
            _quantityHeart.gameObject.SetActive(true);
            _quantityHeart.text = heart.ToString();
        }
        if (_maxHeart != null)
        {
            _maxHeart.gameObject.SetActive(isFull);
            _maxHeart.text = "MAX";
        }
        if (_timeHeart != null) _timeHeart.gameObject.SetActive(!isFull);
        if (_timeHeart != null && !isFull)
        {
            long remain = HeartSystem.GetNextRecoverTime();
            _timeHeart.text = string.Format("{0:00}:{1:00}", remain / 60, remain % 60);
        }
        if (_heart != null && _heartNormal != null) _heart.sprite = _heartNormal;
        if (add != null) add.SetActive(true);
    }

    private void UpdateInfinityUI()
    {
        bool hasInfinityIcon = _heart != null && _heartInfinity != null;
        if (_quantityHeart != null)
        {
            _quantityHeart.gameObject.SetActive(!hasInfinityIcon);
            _quantityHeart.text = "∞";
        }
        if (_maxHeart != null) _maxHeart.gameObject.SetActive(false);
        if (_timeHeart != null)
        {
            long remain = HeartSystem.GetInfinityRemain();
            _timeHeart.gameObject.SetActive(true);
            _timeHeart.text = string.Format("{0:00}:{1:00}", remain / 60, remain % 60);
        }
        if (hasInfinityIcon) _heart.sprite = _heartInfinity;
        if (add != null) add.SetActive(false);
    }

    private void ResolveReferences()
    {
        if (_quantityHeart == null)
        {
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                string n = texts[i].gameObject.name.Replace(" ", string.Empty).ToLower();
                if (n.Contains("quantity")) _quantityHeart = texts[i];
                else if (n.Contains("max")) _maxHeart = texts[i];
                else if (n.Contains("time") || n.Contains("timer")) _timeHeart = texts[i];
            }
        }
        if (_addHeart == null)
        {
            Button[] buttons = GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].gameObject.name.Replace(" ", string.Empty).ToLower().Contains("addheart"))
                {
                    _addHeart = buttons[i];
                    break;
                }
            }
        }
    }

    private void OnDestroy()
    {
        _heartSubscription?.Dispose();
        GameManager.On_UpdateHeart -= UpdateHeartUI;
        if (_addHeart != null) _addHeart.onClick.RemoveListener(OnClickAddHeart);
    }
}
