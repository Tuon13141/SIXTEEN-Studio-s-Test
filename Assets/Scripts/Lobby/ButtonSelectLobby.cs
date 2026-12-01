using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSelectLobby : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button _button;
    [SerializeField] private RectTransform _icon;
    [SerializeField] private TextMeshProUGUI _text;

    [Header("Config")]
    [SerializeField] private int _index;
    [SerializeField] private GameObject _lockVisual;
    [SerializeField, Min(1f)] private int _unlockLevel = 1;
    [SerializeField] private bool _persistUnlock;
    [SerializeField] private float _moveY = 50f;
    [SerializeField] private float _duration = 0.25f;
    [SerializeField] private float _scaleSelected = 1.2f;

    private bool _isSelected;
    private bool _isLocked;
    private UIButtonSelectLobby _manager;
    private Vector2 _defaultIconPos;
    private Vector2 _defaultTextPos;

    public int Index => _index;
    public bool IsLocked => _isLocked;
    public int UnlockLevel => _unlockLevel;
    public bool PersistUnlock => _persistUnlock;
    public RectTransform HighlightTarget => _icon != null ? _icon : transform as RectTransform;

    public void Init(UIButtonSelectLobby manager)
    {
        _manager = manager;
        if (_icon != null) _defaultIconPos = _icon.anchoredPosition;
        if (_text != null) _defaultTextPos = _text.rectTransform.anchoredPosition;

        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClick);
            _button.onClick.AddListener(OnClick);
        }
    }

    private void OnClick()
    {
        if (_isLocked)
        {
            return;
        }
        if (_manager != null) _manager.Select(_index);
    }

    public void SetSelected(bool selected, bool snap = false)
    {
        _isSelected = selected;
        if (_icon != null)
        {
            _icon.DOKill();
            float targetY = _defaultIconPos.y + (selected ? _moveY : 0f);
            float targetScale = selected ? _scaleSelected : 1f;

            if (snap)
            {
                _icon.anchoredPosition = new Vector2(_defaultIconPos.x, targetY);
                _icon.localScale = Vector3.one * targetScale;
            }
            else
            {
                _icon.DOAnchorPosY(targetY, _duration).SetUpdate(true);
                _icon.DOScale(targetScale, _duration).SetUpdate(true);
            }
        }

        if (_text != null)
        {
            _text.gameObject.SetActive(selected);
        }
    }

    public void SetLocked(bool locked, bool animate = false)
    {
        _isLocked = locked;
        if (_lockVisual != null) _lockVisual.SetActive(locked);
        if (_button != null) _button.interactable = !locked;
    }

    public void SetInteractable(bool interactable)
    {
        if (_button != null && !_isLocked) _button.interactable = interactable;
    }

    private void OnDestroy()
    {
        if (_button != null) _button.onClick.RemoveListener(OnClick);
        _icon?.DOKill();
    }
}
