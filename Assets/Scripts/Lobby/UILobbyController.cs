using System;
using SixteenStudio.SDKIntegration.UI.Popup;
using UnityEngine;

public class UILobbyController : MonoBehaviour
{
    public static UILobbyController Ins { get; private set; }
    public static Action<int> OnRequestSelectLobby;

    [SerializeField] private UITop uiTop;

    private void Awake() => Ins = this;

    private void Update()
    {
        bool escapePressed = false;
#if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            escapePressed = UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        escapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif
        if (escapePressed && PopupService.Ins != null && PopupService.Ins.Current != null)
        {
            PopupService.Ins.CloseTop();
        }
    }

    public void SetUITopActive(bool active)
    {
        if (uiTop != null) uiTop.SetActiveState(active);
    }

    public void SelectLevel(int level)
    {
        GameData.SelectLevel(level);
        UIButtonSelectLobby.Instance?.RefreshUnlockState(true);
    }

    private void OnDestroy()
    {
        if (Ins == this) Ins = null;
    }
}
