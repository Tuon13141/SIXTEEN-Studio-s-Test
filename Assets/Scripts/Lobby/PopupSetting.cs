using SixteenStudio.SDKIntegration.UI.Popup;
using UnityEngine;
using UnityEngine.UI;

public class PopupSetting : PopupBase
{
    [SerializeField] private Button _cheatButton;
    private int _cheatTapCount;
    [SerializeField] private Button _homeButton;
    [SerializeField] private Button _soundButton;
    [SerializeField] private Button _musicButton;
    [SerializeField] private Button _vibranceButton;
    [SerializeField] private Button _helpAndSupportButton;
    [SerializeField] private Button _restoreButton;
    [SerializeField] private Button _notificationButton;
    [SerializeField] private Image _iconSound;
    [SerializeField] private Image _iconMusic;
    [SerializeField] private Image _iconVibrance;
    [SerializeField] private Image _iconNotification;
    [SerializeField] private Sprite _SoundOff;
    [SerializeField] private Sprite _SoundOn;
    [SerializeField] private Sprite _musicOff;
    [SerializeField] private Sprite _musicOn;
    [SerializeField] private Sprite _VibranceOff;
    [SerializeField] private Sprite _VibranceOn;
    [SerializeField] private Sprite _notificationOff;
    [SerializeField] private Sprite _notificationOn;
    [SerializeField] private RectTransform _popupRect;
    [SerializeField] private RectTransform _homeRect;
    [SerializeField] private RectTransform _helpAndSupportRect;

    private const string EmailAddress = "contact.unicorn.gamestudio@gmail.com";

    protected override void OnInitialized()
    {
        BindButtons();
        RefreshUI();
    }

    protected override void OnOpen(object data)
    {
        _cheatTapCount = 0;
        BindButtons();
        if (CanvasGroup != null)
        {
            CanvasGroup.interactable = true;
            CanvasGroup.blocksRaycasts = true;
        }
        RefreshUI();
    }

    private void BindButtons()
    {
        BindButton(_homeButton, OnClickHome);
        BindButton(_soundButton, OnClickSound);
        BindButton(_musicButton, OnClickMusic);
        BindButton(_vibranceButton, OnClickVibrate);
        BindButton(_notificationButton, OnClickNotification);
        BindButton(_helpAndSupportButton, OnClickHelpAndSupport);
        BindButton(_restoreButton, OnClickRestore);
        BindButton(_cheatButton, OnClickCheat);
    }

    private static void BindButton(Button btn, UnityEngine.Events.UnityAction action)
    {
        if (btn == null) return;
        btn.onClick.RemoveListener(action);
        btn.onClick.AddListener(action);
    }

    private void RefreshUI()
    {
        bool muteSound = SoundManager.Instance != null && SoundManager.Instance.IsMuteSound;
        bool muteMusic = SoundManager.Instance != null && SoundManager.Instance.IsMuteMusic;
        bool muteVibrate = SoundManager.Instance != null && SoundManager.Instance.IsMuteVibrate;

        if (_iconSound != null) _iconSound.sprite = muteSound ? _SoundOff : _SoundOn;
        if (_iconMusic != null) _iconMusic.sprite = muteMusic ? _musicOff : _musicOn;
        if (_iconVibrance != null) _iconVibrance.sprite = muteVibrate ? _VibranceOff : _VibranceOn;
        if (_iconNotification != null) _iconNotification.sprite = _notificationOn;
    }

    private void OnClickSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.IsMuteSound = !SoundManager.Instance.IsMuteSound;
            SoundManager.Instance.PlaySound(TypeSound.ClickButton);
        }
        RefreshUI();
    }

    private void OnClickMusic()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.IsMuteMusic = !SoundManager.Instance.IsMuteMusic;
            SoundManager.Instance.PlaySound(TypeSound.ClickButton);
        }
        RefreshUI();
    }

    private void OnClickVibrate()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.IsMuteVibrate = !SoundManager.Instance.IsMuteVibrate;
            SoundManager.Instance.PlaySound(TypeSound.ClickButton);
        }
        RefreshUI();
    }

    private void OnClickNotification()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlaySound(TypeSound.ClickButton);
    }

    private void OnClickHome()
    {
        RequestClose();
    }

    private void OnClickHelpAndSupport()
    {
        Application.OpenURL($"mailto:{EmailAddress}");
    }

    private void OnClickRestore()
    {
        if (SixteenStudio.SDKIntegration.Lobby.LobbySDKCoordinator.Instance != null)
        {
            SixteenStudio.SDKIntegration.Lobby.LobbySDKCoordinator.Instance.RestorePurchases();
        }
        else
        {
            Debug.Log("[PopupSetting] Restore purchases requested.");
        }
    }

    private void OnClickCheat()
    {
        _cheatTapCount++;
        if (_cheatTapCount >= 5)
        {
            _cheatTapCount = 0;
            if (PopupService.Ins != null) PopupService.Ins.Show(PopupIds.PopupDebugCheat);
        }
    }
}
