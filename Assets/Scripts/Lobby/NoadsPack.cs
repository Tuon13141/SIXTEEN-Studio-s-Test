using SixteenStudio.SDKIntegration.Data;
using UnityEngine;

public class NoadsPack : PackShopBase
{
    [SerializeField] private GameObject _containerAds;

    protected override void Start()
    {
        base.Start();
        SetActivePack(!UserDataService.Data.lobby.noAdsPurchased);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        UserDataService.NoAdsPurchasedChanged -= OnNoAdsChanged;
        UserDataService.NoAdsPurchasedChanged += OnNoAdsChanged;
        SetActivePack(!UserDataService.Data.lobby.noAdsPurchased);
    }

    protected override void OnDisable()
    {
        UserDataService.NoAdsPurchasedChanged -= OnNoAdsChanged;
        base.OnDisable();
    }

    protected override void HandlePurchaseCompleted()
    {
        UserDataService.SetNoAdsPurchased(true);
        SetActivePack(false);
        base.HandlePurchaseCompleted();
    }

    public override void RefreshState()
    {
        base.RefreshState();
        SetActivePack(!UserDataService.Data.lobby.noAdsPurchased);
    }

    public void SetActivePack(bool active)
    {
        if (_containerAds != null) _containerAds.SetActive(active);
    }

    private void OnNoAdsChanged(bool purchased)
    {
        SetActivePack(!purchased);
    }
}
