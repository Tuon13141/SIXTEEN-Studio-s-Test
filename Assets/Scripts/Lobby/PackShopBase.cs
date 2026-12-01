using System;
using SixteenStudio.SDKIntegration.IAP;
using SixteenStudio.SDKIntegration.Lobby;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum TypePackShop
{
    Coin = 0,
    Heart = 1,
    Starter = 2,
    NoAds = 3,
    Bonus = 4
}

public class PackShopBase : MonoBehaviour
{
    [SerializeField] protected TypePackShop _typePackShop;
    [SerializeField] protected string _productName;
    [SerializeField] protected TextMeshProUGUI _price;
    [SerializeField] protected TextMeshProUGUI _priceFake;
    [SerializeField] protected Button _purchaseButton;

    [Header("IAP Reward Configuration")]
    [SerializeField] protected int _coinReward;
    [SerializeField] protected int _infinityHeartMinutes;
    [SerializeField] protected bool _removesAds;

    public Action OnBuyComplete;

    private string defaultPriceText;

    protected virtual void Awake()
    {
        if (_price != null) defaultPriceText = _price.text;
    }

    protected virtual void Start()
    {
        if (_purchaseButton != null)
        {
            _purchaseButton.onClick.RemoveListener(OnClickButtonPurchase);
            _purchaseButton.onClick.AddListener(OnClickButtonPurchase);
        }

        SubscribeCatalogUpdates();
        RefreshLocalizedPrice();
    }

    protected virtual void OnEnable()
    {
        SubscribeCatalogUpdates();
        RefreshLocalizedPrice();
    }

    protected virtual void OnDisable()
    {
        UnsubscribeCatalogUpdates();
    }

    protected virtual void OnClickButtonPurchase()
    {
        if (_purchaseButton != null && _purchaseButton.GetComponent<CommandButton>() == null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(TypeSound.ClickButton);
        }

        if (LobbySDKCoordinator.Instance != null && !string.IsNullOrEmpty(_productName))
        {
            LobbySDKCoordinator.Instance.BuyShopProduct(
                _productName,
                _coinReward,
                _infinityHeartMinutes,
                _removesAds || _typePackShop == TypePackShop.NoAds,
                HandlePurchaseCompleted);
            return;
        }

        HandlePurchaseCompleted();
    }

    protected virtual void HandlePurchaseCompleted()
    {
        OnBuyComplete?.Invoke();
    }

    public virtual void RefreshState()
    {
        RefreshLocalizedPrice();
    }

    protected void RefreshLocalizedPrice()
    {
        if (_price == null || string.IsNullOrEmpty(_productName)) return;

        LobbySDKCoordinator coordinator = LobbySDKCoordinator.Instance;
        IAPManager iap = coordinator != null ? coordinator.IAPManager : null;
        if (iap != null && iap.IsInitialized)
        {
            string fallback = string.IsNullOrEmpty(defaultPriceText) ? _price.text : defaultPriceText;
            _price.text = iap.GetLocalizedPrice(_productName, fallback);
        }
    }

    private void SubscribeCatalogUpdates()
    {
        LobbySDKCoordinator coordinator = LobbySDKCoordinator.Instance;
        IAPManager iap = coordinator != null ? coordinator.IAPManager : null;
        if (iap != null)
        {
            iap.OnCatalogUpdated -= RefreshLocalizedPrice;
            iap.OnCatalogUpdated += RefreshLocalizedPrice;
        }
    }

    private void UnsubscribeCatalogUpdates()
    {
        LobbySDKCoordinator coordinator = LobbySDKCoordinator.Instance;
        IAPManager iap = coordinator != null ? coordinator.IAPManager : null;
        if (iap != null)
        {
            iap.OnCatalogUpdated -= RefreshLocalizedPrice;
        }
    }

    protected virtual void OnDestroy()
    {
        UnsubscribeCatalogUpdates();
        if (_purchaseButton != null) _purchaseButton.onClick.RemoveListener(OnClickButtonPurchase);
    }
}
