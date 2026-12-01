using SixteenStudio.SDKIntegration.Data;
using UnityEngine;
using UnityEngine.UI;

public class StarterPack : PackShopBase
{
    [SerializeField] private Text _timeTxt;
    [SerializeField] private GameObject _continueLevel;

    public bool IsSold
    {
        get => UserDataService.Data.lobby.starterPackPurchased;
        set
        {
            UserDataService.Data.lobby.starterPackPurchased = value;
            UserDataService.Save();
            gameObject.SetActive(!value);
        }
    }

    protected override void Start()
    {
        base.Start();
        RefreshState();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        RefreshState();
    }

    protected override void HandlePurchaseCompleted()
    {
        IsSold = true;
        base.HandlePurchaseCompleted();
    }

    public override void RefreshState()
    {
        base.RefreshState();
        gameObject.SetActive(!UserDataService.Data.lobby.starterPackPurchased);
    }

    public void SetContinueLevelVisible(bool visible)
    {
        if (_continueLevel != null) _continueLevel.SetActive(visible);
    }
}
