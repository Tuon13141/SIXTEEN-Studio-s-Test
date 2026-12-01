using System.Collections;
using SixteenStudio.SDKIntegration.Data;
using SixteenStudio.SDKIntegration.UI.Popup;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class ButtonNoAds : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private SkeletonGraphic _skeleton;
    [SerializeField] private string _animIdle;

    private void Awake()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClick);
            _button.onClick.AddListener(OnClick);
        }
    }

    private void Start() => CheckActive();
    private void OnEnable()
    {
        UserDataService.NoAdsPurchasedChanged -= OnNoAdsChanged;
        UserDataService.NoAdsPurchasedChanged += OnNoAdsChanged;
        CheckActive();
        if (gameObject.activeInHierarchy && _skeleton != null && !string.IsNullOrEmpty(_animIdle))
        {
            _skeleton.AnimationState?.SetAnimation(0, _animIdle, true);
        }
    }

    private void OnDisable() => UserDataService.NoAdsPurchasedChanged -= OnNoAdsChanged;

    private void OnNoAdsChanged(bool purchased) => gameObject.SetActive(!purchased);
    public void CheckActive() => gameObject.SetActive(!UserDataService.Data.lobby.noAdsPurchased);

    private void OnClick()
    {
        if (_button != null && _button.GetComponent<CommandButton>() == null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(TypeSound.ClickButton);
        }
        if (PopupService.Ins != null) PopupService.Ins.Show(PopupIds.PopupNoAds);
    }
}
