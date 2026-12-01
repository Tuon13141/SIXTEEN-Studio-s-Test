using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICoin : MonoBehaviour
{
    public static UICoin Ins { get; private set; }

    [SerializeField] private Button _addCoin;
    [SerializeField] private TextMeshProUGUI _quantityCoin;
    [SerializeField] private TextMeshProUGUI _gainText;
    [SerializeField] private float _gainFloatDistance = 80f;
    [SerializeField] private float _gainFloatDuration = 0.6f;

    private Vector3 _coinTextDefaultScale = Vector3.one;
    private Vector2 _gainTextDefaultPos;
    private IDisposable _coinSubscription;

    private void Awake()
    {
        Ins = this;
        ResolveReferences();
        if (_quantityCoin != null) _coinTextDefaultScale = _quantityCoin.transform.localScale;
        if (_gainText != null)
        {
            _gainTextDefaultPos = _gainText.rectTransform.anchoredPosition;
            _gainText.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        ResolveReferences();
        if (_addCoin != null)
        {
            _addCoin.onClick.RemoveListener(OnClickAddCoin);
            _addCoin.onClick.AddListener(OnClickAddCoin);
        }
        UpdateCoin();
    }

    private void OnEnable()
    {
        ResolveReferences();
        _coinSubscription?.Dispose();
        _coinSubscription = GameData.Coin.Subscribe(_ => UpdateCoin());
        GameManager.On_UpdateCoin -= UpdateCoin;
        GameManager.On_UpdateCoin += UpdateCoin;
        UpdateCoin();
    }

    private void OnDisable()
    {
        _coinSubscription?.Dispose();
        _coinSubscription = null;
        GameManager.On_UpdateCoin -= UpdateCoin;
        _quantityCoin?.transform.DOKill();
        _gainText?.rectTransform.DOKill();
    }

    private void UpdateCoin()
    {
        if (_quantityCoin != null) _quantityCoin.text = GameData.CoinBalance.ToString();
    }

    private void OnClickAddCoin()
    {
        UILobbyController.OnRequestSelectLobby?.Invoke(UIButtonSelectLobby.ShopTabIndex);
    }

    public float PlayCoinGainFeedback(int amount)
    {
        UpdateCoin();
        SoundManager.Instance?.PlaySound(TypeSound.CoinWinDone, 0.8f);
        float duration = Mathf.Max(0.1f, _gainFloatDuration);

        if (_quantityCoin != null)
        {
            _quantityCoin.transform.DOKill(true);
            _quantityCoin.transform.localScale = _coinTextDefaultScale;
            _quantityCoin.transform.DOPunchScale(Vector3.one * 0.18f, duration, 6, 0.65f).SetUpdate(true);
        }

        if (_gainText != null)
        {
            _gainText.gameObject.SetActive(true);
            _gainText.text = (amount >= 0 ? "+" : string.Empty) + amount;
            _gainText.rectTransform.anchoredPosition = _gainTextDefaultPos;
            _gainText.alpha = 1f;
            Sequence seq = DOTween.Sequence().SetUpdate(true);
            seq.Join(_gainText.rectTransform.DOAnchorPosY(_gainTextDefaultPos.y + _gainFloatDistance, duration));
            seq.Join(_gainText.DOFade(0f, duration));
            seq.OnComplete(() => { if (_gainText != null) _gainText.gameObject.SetActive(false); });
        }
        return duration;
    }

    private void ResolveReferences()
    {
        if (_quantityCoin == null || _gainText == null)
        {
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                string n = texts[i].gameObject.name.Replace(" ", string.Empty).ToLower();
                if (_quantityCoin == null && n.Contains("quantity")) _quantityCoin = texts[i];
                else if (_gainText == null && n.Contains("gain")) _gainText = texts[i];
            }
        }

        if (_addCoin == null)
        {
            Button[] buttons = GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].gameObject.name.Replace(" ", string.Empty).ToLower().Contains("addcoin"))
                {
                    _addCoin = buttons[i];
                    break;
                }
            }
        }
    }

    private void OnDestroy()
    {
        GameManager.On_UpdateCoin -= UpdateCoin;
        if (_addCoin != null) _addCoin.onClick.RemoveListener(OnClickAddCoin);
        if (Ins == this) Ins = null;
    }
}
