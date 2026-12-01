using System;
using System.Collections.Generic;
using SixteenStudio.SDKIntegration.UI.Popup;
using UnityEngine;
using UnityEngine.UI;

public sealed class GiftRewardPopupData
{
    public List<GiftRewardInfo> rewards;
    public bool grantOnClaim = true;
    public Action onClosed;
}

public class PopUpGiftReward : PopupBase
{
    [SerializeField] private Button claimButton;
    [SerializeField] private Transform rewardContainer;
    [SerializeField] private RewardItem rewardItem;

    private GiftRewardPopupData _data;
    public event Action OnClaimComplete;

    protected override void OnInitialized()
    {
        if (claimButton != null)
        {
            claimButton.onClick.RemoveListener(OnClickClaim);
            claimButton.onClick.AddListener(OnClickClaim);
        }
    }

    protected override void OnOpen(object data)
    {
        _data = data as GiftRewardPopupData;
    }

    private void OnClickClaim()
    {
        OnClaimComplete?.Invoke();
        _data?.onClosed?.Invoke();
        RequestClose();
    }
}
