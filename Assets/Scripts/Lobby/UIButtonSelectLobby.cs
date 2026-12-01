using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct LobbyTabView
{
    public int index;
    public RectTransform view;
}

public class UIButtonSelectLobby : MonoBehaviour
{
    public const int ShopTabIndex = 0;

    [SerializeField] private List<ButtonSelectLobby> _items = new List<ButtonSelectLobby>();
    [SerializeField] private RectTransform _lobbyContainer;

    [Header("Views")]
    [SerializeField] private List<LobbyTabView> _tabViews = new List<LobbyTabView>();
    [SerializeField] private RectTransform _homeView;
    [SerializeField] private RectTransform _shopView;
    [SerializeField] private RectTransform _collectionView;

    [Header("Highlight")]
    [SerializeField] private RectTransform _bgHighlight;
    [SerializeField] private float _highlightDuration = 0.25f;
    [SerializeField] private float _highlightOffset = 270f;

    [Header("UI Settings")]
    [SerializeField] private float _duration = 0.3f;
    [SerializeField] private TabLobbyManager tabLobbyManager;
    [SerializeField] private int _defaultIndex = 1;

    private int _currentIndex = 1;
    private bool _isBlocked;
    private bool _isTransitioning;
    private Sequence _transitionSequence;
    private bool _started;

    public static UIButtonSelectLobby Instance { get; private set; }

    public int CurrentIndex => _currentIndex;

    public void SetBlockSwitching(bool block)
    {
        _isBlocked = block;
        SetNavigationInteractable(!block && !_isTransitioning);
    }

    private void SetNavigationInteractable(bool interactable)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            ButtonSelectLobby item = _items[i];
            if (item != null) item.SetInteractable(interactable);
        }
    }

    private void Awake()
    {
        Instance = this;
        _currentIndex = _defaultIndex;
        for (int i = 0; i < _items.Count; i++)
        {
            ButtonSelectLobby item = _items[i];
            if (item != null) item.Init(this);
        }
        RefreshUnlockState(false);
    }

    private void Start()
    {
        _started = true;
        ApplyLayout();
        RefreshUnlockState(false);
        SelectImmediately(_defaultIndex);
    }

    private void ApplyLayout()
    {
        Canvas.ForceUpdateCanvases();
        ButtonSelectLobby firstItem = GetFirstValidItem();
        RectTransform tabContainer = firstItem != null ? firstItem.transform.parent as RectTransform : null;
        if (tabContainer != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(tabContainer);
        }

        if (_lobbyContainer != null)
        {
            RectTransform viewport = _lobbyContainer.parent as RectTransform;
            float viewWidth = viewport != null && viewport.rect.width > 0f ? viewport.rect.width : 1080f;

            if (_tabViews != null && _tabViews.Count > 0)
            {
                int defaultOrder = FindTabOrderIndex(_defaultIndex);
                if (defaultOrder < 0) defaultOrder = 0;

                for (int i = 0; i < _tabViews.Count; i++)
                {
                    ConfigureView(_tabViews[i].view, (i - defaultOrder) * viewWidth);
                }
            }
            else
            {
                ConfigureView(_shopView, -viewWidth);
                ConfigureView(_homeView, 0f);
            }
        }
        Canvas.ForceUpdateCanvases();
    }

    private void OnEnable()
    {
        UILobbyController.OnRequestSelectLobby -= Select;
        UILobbyController.OnRequestSelectLobby += Select;
        RefreshUnlockState(false);
    }

    private void OnDisable()
    {
        UILobbyController.OnRequestSelectLobby -= Select;
        if (_transitionSequence != null)
        {
            _transitionSequence.Kill();
            _transitionSequence = null;
        }
        _isTransitioning = false;
    }

    public void Select(int index)
    {
        ButtonSelectLobby target = GetItem(index);
        if (_isBlocked || _isTransitioning || target == null || target.IsLocked) return;
        if (_started && index == _currentIndex)
        {
            SelectImmediately(index);
            return;
        }

        _currentIndex = index;
        _isTransitioning = true;
        SetNavigationInteractable(false);
        SyncSelectionVisuals(index, false);

        if (_lobbyContainer == null)
        {
            _isTransitioning = false;
            SetNavigationInteractable(!_isBlocked);
            return;
        }

        if (_transitionSequence != null)
        {
            _transitionSequence.Kill();
        }
        float dur = Mathf.Max(0.01f, _duration);
        _transitionSequence = DOTween.Sequence().SetUpdate(true);
        _transitionSequence.Join(_lobbyContainer.DOAnchorPosX(GetPositionByIndex(index), dur).SetEase(Ease.OutCubic));
        if (_bgHighlight != null)
        {
            _transitionSequence.Join(_bgHighlight.DOAnchorPosX(GetHighlightPosition(index), dur).SetEase(Ease.OutCubic));
        }
        _transitionSequence.OnComplete(() =>
        {
            _isTransitioning = false;
            SetNavigationInteractable(!_isBlocked);
        });
    }

    public void RefreshUnlockState(bool animate = true)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            ButtonSelectLobby item = _items[i];
            if (item != null) item.SetLocked(false, animate);
        }
        SetNavigationInteractable(!_isBlocked && !_isTransitioning);
    }

    private void SelectImmediately(int index)
    {
        if (GetItem(index) == null)
        {
            ButtonSelectLobby fallback = GetFirstValidItem();
            if (fallback != null) index = fallback.Index;
        }

        if (_transitionSequence != null)
        {
            _transitionSequence.Kill();
            _transitionSequence = null;
        }
        _isTransitioning = false;
        if (_lobbyContainer != null) _lobbyContainer.DOKill();
        if (_bgHighlight != null) _bgHighlight.DOKill();
        _currentIndex = index;
        SyncSelectionVisuals(index, true);

        if (_lobbyContainer != null)
        {
            _lobbyContainer.anchoredPosition = new Vector2(GetPositionByIndex(index), _lobbyContainer.anchoredPosition.y);
        }
        if (_bgHighlight != null)
        {
            _bgHighlight.anchoredPosition = new Vector2(GetHighlightPosition(index), _bgHighlight.anchoredPosition.y);
        }
        SetNavigationInteractable(!_isBlocked);
    }

    private void SyncSelectionVisuals(int index, bool snapHighlight)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            ButtonSelectLobby item = _items[i];
            if (item != null) item.SetSelected(item.Index == index, snapHighlight);
        }

        if (UILobbyController.Ins != null)
        {
            UILobbyController.Ins.SetUITopActive(true);
        }
    }

    private float GetPositionByIndex(int index)
    {
        RectTransform view = GetViewByIndex(index);
        if (view != null)
        {
            return -view.anchoredPosition.x;
        }

        RectTransform viewport = _lobbyContainer != null ? _lobbyContainer.parent as RectTransform : null;
        float viewWidth = viewport != null && viewport.rect.width > 0f ? viewport.rect.width : 1080f;
        int defaultOrder = Mathf.Max(0, FindTabOrderIndex(_defaultIndex));
        int targetOrder = FindTabOrderIndex(index);
        if (targetOrder >= 0)
        {
            return -(targetOrder - defaultOrder) * viewWidth;
        }

        return index == ShopTabIndex ? viewWidth : 0f;
    }

    private RectTransform GetViewByIndex(int index)
    {
        if (_tabViews != null)
        {
            for (int i = 0; i < _tabViews.Count; i++)
            {
                if (_tabViews[i].index == index && _tabViews[i].view != null)
                {
                    return _tabViews[i].view;
                }
            }
        }

        if (index == ShopTabIndex) return _shopView;
        if (index == _defaultIndex) return _homeView;
        return _collectionView;
    }

    private int FindTabOrderIndex(int index)
    {
        if (_tabViews != null && _tabViews.Count > 0)
        {
            for (int i = 0; i < _tabViews.Count; i++)
            {
                if (_tabViews[i].index == index) return i;
            }
        }
        return -1;
    }

    private float GetHighlightPosition(int index)
    {
        ButtonSelectLobby item = GetItem(index);
        if (item == null || item.HighlightTarget == null || _bgHighlight == null || _bgHighlight.parent == null)
        {
            return (index - _defaultIndex) * _highlightOffset;
        }
        RectTransform target = item.HighlightTarget;
        Vector3 worldCenter = target.TransformPoint(target.rect.center);
        return _bgHighlight.parent.InverseTransformPoint(worldCenter).x;
    }

    private ButtonSelectLobby GetItem(int index)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            ButtonSelectLobby item = _items[i];
            if (item != null && item.Index == index) return item;
        }
        return null;
    }

    private ButtonSelectLobby GetFirstValidItem()
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i] != null) return _items[i];
        }
        return null;
    }

    private static void ConfigureView(RectTransform view, float anchoredX)
    {
        if (view == null) return;
        view.anchorMin = Vector2.zero;
        view.anchorMax = Vector2.one;
        view.pivot = new Vector2(0.5f, 0.5f);
        view.anchoredPosition = new Vector2(anchoredX, 0f);
        view.sizeDelta = Vector2.zero;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
