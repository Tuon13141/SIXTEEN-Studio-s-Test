using System;
using SixteenStudio.SDKIntegration.UI.Popup;
using UnityEngine;
using UnityEngine.UI;

public class PopUpShop : PopupBase
{
    [SerializeField] private GameObject _uiLobbyContainer;
    public ScrollRect scrollRect;
    public Action closeShop;

    protected override void OnOpen(object data)
    {
        if (_uiLobbyContainer != null) _uiLobbyContainer.SetActive(false);
        if (scrollRect != null) scrollRect.verticalNormalizedPosition = 1f;
    }

    protected override void OnClose()
    {
        if (_uiLobbyContainer != null) _uiLobbyContainer.SetActive(true);
        closeShop?.Invoke();
    }
}
