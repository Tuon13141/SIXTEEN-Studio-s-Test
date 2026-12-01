using System;
using System.Collections;
using SixteenStudio.SDKIntegration.Data;
using SixteenStudio.SDKIntegration.UI.Popup;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonStarterPack : MonoBehaviour
{
    [SerializeField] private Button _starterPackButton;
    [SerializeField] private TextMeshProUGUI _timeText;
    [SerializeField] private SkeletonGraphic _skeleton;
    [SerializeField] private string _animIdle;
    [SerializeField] private GameObject noti;

    private void Start()
    {
        if (_starterPackButton != null)
        {
            _starterPackButton.onClick.RemoveListener(OnClick);
            _starterPackButton.onClick.AddListener(OnClick);
        }
    }

    private void OnEnable()
    {
        if (UserDataService.Data.lobby.starterPackPurchased)
        {
            gameObject.SetActive(false);
            return;
        }
        if (noti != null) noti.SetActive(true);
        if (_skeleton != null && !string.IsNullOrEmpty(_animIdle))
        {
            _skeleton.AnimationState?.SetAnimation(0, _animIdle, true);
        }
    }

    private void OnClick()
    {
        if (_starterPackButton != null && _starterPackButton.GetComponent<CommandButton>() == null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(TypeSound.ClickButton);
        }
        if (noti != null) noti.SetActive(false);
        if (PopupService.Ins != null) PopupService.Ins.Show(PopupIds.PopupStarterPack);
    }
}
