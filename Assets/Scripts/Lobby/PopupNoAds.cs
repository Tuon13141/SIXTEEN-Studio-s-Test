using SixteenStudio.SDKIntegration.Lobby;
using SixteenStudio.SDKIntegration.UI.Popup;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupNoAds : PopupBase
{
    [SerializeField] private RewardItem[] _rewardItem;
    [SerializeField] private TextMeshProUGUI _textPrice;
    [SerializeField] private TextMeshProUGUI _textFakePrice;
    [SerializeField] private Button _purchaseButton;
    [SerializeField] private string _productId = "com.sixteenstudio.noads_remove";
    [SerializeField] private SkeletonGraphic _skeleton;
    [SerializeField] private string _animSpawn;
    [SerializeField] private string _animIdle;

    protected override void OnInitialized()
    {
        if (_purchaseButton != null)
        {
            _purchaseButton.onClick.RemoveListener(OnClickPurchase);
            _purchaseButton.onClick.AddListener(OnClickPurchase);
        }
    }

    protected override void OnOpen(object data)
    {
        if (_skeleton != null && _skeleton.AnimationState != null && !string.IsNullOrEmpty(_animIdle))
        {
            _skeleton.AnimationState.SetAnimation(0, _animIdle, true);
        }

        if (_textPrice != null && LobbySDKCoordinator.Instance != null && LobbySDKCoordinator.Instance.IAPManager != null)
        {
            _textPrice.text = LobbySDKCoordinator.Instance.IAPManager.GetLocalizedPrice(_productId, _textPrice.text);
        }
    }

    private void OnClickPurchase()
    {
        if (LobbySDKCoordinator.Instance != null)
        {
            LobbySDKCoordinator.Instance.BuyShopProduct(_productId, 0, 0, true, RequestClose);
            return;
        }
        RequestClose();
    }
}
