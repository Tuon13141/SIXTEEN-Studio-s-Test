using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SixteenStudio.SDKIntegration.AdMob;
using SixteenStudio.SDKIntegration.AppLovin;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.Data;
using SixteenStudio.SDKIntegration.Firebase;
using SixteenStudio.SDKIntegration.IAP;
using SixteenStudio.SDKIntegration.UI.Toast;
using UnityEngine;
using FirebaseAnalyticsSdk = global::Firebase.Analytics.FirebaseAnalytics;

namespace SixteenStudio.SDKIntegration.Lobby
{
    /// <summary>
    /// Coordinates all 4 SDK services (Firebase, Unity IAP, AdMob, AppLovin MAX)
    /// for the Lobby UI, handling auto-initialization, cross-network banner exclusivity,
    /// economy/data sync, and concise console + toast feedback.
    /// </summary>
    public class LobbySDKCoordinator : MonoBehaviour
    {
        public static LobbySDKCoordinator Instance { get; private set; }

        [Header("SDK Services")]
        [SerializeField] private FirebaseManager _firebaseManager;
        [SerializeField] private IAPManager _iapManager;
        [SerializeField] private AdMobManager _adMobManager;
        [SerializeField] private AppLovinManager _appLovinManager;

        [Header("Shop & UI")]
        [SerializeField] private Transform _shopPacksRoot;

        public FirebaseManager FirebaseManager => _firebaseManager;
        public IAPManager IAPManager => _iapManager;
        public AdMobManager AdMobManager => _adMobManager;
        public AppLovinManager AppLovinManager => _appLovinManager;

        public event Action OnTestDataReset;

        private bool isPurchaseInFlight;
        private bool isAdInFlight;
        private int userProfileCounter;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            ResolveServices();
        }

        private void Start()
        {
            InitializeAllSDKsAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }

        private void ResolveServices()
        {
            if (_firebaseManager == null) _firebaseManager = FindAnyObjectByType<FirebaseManager>();
            if (_iapManager == null) _iapManager = FindAnyObjectByType<IAPManager>();
            if (_adMobManager == null) _adMobManager = FindAnyObjectByType<AdMobManager>();
            if (_appLovinManager == null) _appLovinManager = FindAnyObjectByType<AppLovinManager>();
        }

        private async UniTaskVoid InitializeAllSDKsAsync(CancellationToken ct)
        {
            ResolveServices();
            var tasks = new List<UniTask>(4);
            if (_firebaseManager != null) tasks.Add(_firebaseManager.InitializeAsync(ct));
            if (_iapManager != null) tasks.Add(_iapManager.InitializeAsync(ct));
            if (_adMobManager != null) tasks.Add(_adMobManager.InitializeAsync(ct));
            if (_appLovinManager != null) tasks.Add(_appLovinManager.InitializeAsync(ct));

            if (tasks.Count > 0)
            {
                await UniTask.WhenAll(tasks);
                DebugLogger.Log(SDKType.System, "Lobby auto-initialization finished for all configured SDKs.", SDKLogLevel.Success);
            }
        }

        public IAdNetworkService GetAdNetwork(bool isAppLovin)
        {
            return isAppLovin ? (IAdNetworkService)_appLovinManager : _adMobManager;
        }

        public void LogLevelResult(bool isWin)
        {
            int playedLevel = GameData.SelectedLevel;

            if (isWin)
            {
                GameData.SelectLevel(playedLevel + 1);
                GameData.AddCoin(50);
                if (UICoin.Ins != null) UICoin.Ins.PlayCoinGainFeedback(50);
            }
            else
            {
                HeartSystem.UseHeart(1);
            }

            if (_firebaseManager != null && _firebaseManager.IsInitialized)
            {
                var parameters = new Dictionary<string, object>
                {
                    { FirebaseAnalyticsSdk.ParameterLevelName, $"level_{playedLevel}" },
                    { FirebaseAnalyticsSdk.ParameterLevel, playedLevel },
                    { FirebaseAnalyticsSdk.ParameterSuccess, isWin ? 1 : 0 },
                    { "result", isWin ? "win" : "lose" }
                };
                _firebaseManager.LogEvent(FirebaseAnalyticsSdk.EventLevelEnd, parameters);
            }
            else
            {
                DebugLogger.Log(SDKType.Firebase, $"Firebase not ready; local level {(isWin ? "Win" : "Lose")} recorded.", SDKLogLevel.Warning);
            }

            string feedback = isWin
                ? $"Win Level {playedLevel}! Next: Lv.{GameData.SelectedLevel} (+50 Coin)"
                : $"Lose Level {playedLevel} (Heart: {GameData.HeartBalance})";
            ShowToast(feedback);
        }

        public void ApplySampleUserProfile()
        {
            if (_firebaseManager == null || !_firebaseManager.IsInitialized)
            {
                ShowToast("Firebase is still initializing.");
                return;
            }

            userProfileCounter++;
            string userId = $"player_test_{userProfileCounter:000}";
            _firebaseManager.SetUserId(userId);
            _firebaseManager.SetUserProperty("player_level", GameData.SelectedLevel.ToString());
            _firebaseManager.SetUserProperty("no_ads_owner", UserDataService.Data.lobby.noAdsPurchased ? "true" : "false");
            ShowToast($"Firebase User: {userId}");
        }

        public void ToggleBanner(IAdNetworkService network)
        {
            if (network == null) return;
            if (!network.IsInitialized)
            {
                ShowToast($"{network.NetworkDisplayName} not initialized yet.");
                network.Initialize();
                return;
            }

            if (network.IsBannerShowing)
            {
                network.HideBanner();
                ShowToast($"{network.NetworkDisplayName} Banner Hidden");
                return;
            }

            // Ensure sibling network's banner does not overlap on top bar.
            HideOtherNetworkBanner(network);
            network.ShowBanner();
            ShowToast($"{network.NetworkDisplayName} Banner Shown");
        }

        public async UniTaskVoid ShowInterstitialAsync(IAdNetworkService network)
        {
            if (network == null || isAdInFlight) return;
            if (!network.IsInitialized)
            {
                ShowToast($"{network.NetworkDisplayName} not initialized yet.");
                return;
            }

            if (!network.IsInterstitialReady)
            {
                ShowToast($"{network.NetworkDisplayName} Interstitial loading...");
            }

            isAdInFlight = true;
            try
            {
                await network.ShowInterstitialAsync(this.GetCancellationTokenOnDestroy());
            }
            finally
            {
                isAdInFlight = false;
            }
        }

        public async UniTaskVoid ShowRewardedAsync(IAdNetworkService network)
        {
            if (network == null || isAdInFlight) return;
            if (!network.IsInitialized)
            {
                ShowToast($"{network.NetworkDisplayName} not initialized yet.");
                return;
            }

            if (!network.IsRewardedReady)
            {
                ShowToast($"{network.NetworkDisplayName} Rewarded loading...");
            }

            isAdInFlight = true;
            try
            {
                RewardResult result = await network.ShowRewardedAsync(this.GetCancellationTokenOnDestroy());
                if (result.Earned)
                {
                    int grantAmount = result.Amount > 0 ? result.Amount : 50;
                    GameData.AddCoin(grantAmount);
                    if (UICoin.Ins != null) UICoin.Ins.PlayCoinGainFeedback(grantAmount);

                    if (_firebaseManager != null && _firebaseManager.IsInitialized)
                    {
                        var parameters = new Dictionary<string, object>
                        {
                            { "currency", "Coins" },
                            { "value", grantAmount },
                            { "ad_network", network.NetworkDisplayName }
                        };
                        _firebaseManager.LogEvent(FirebaseAnalyticsSdk.EventEarnVirtualCurrency, parameters);
                    }

                    ShowToast($"Reward Earned: +{grantAmount} Coins!");
                }
            }
            finally
            {
                isAdInFlight = false;
            }
        }

        public void OpenDiagnosticTool(IAdNetworkService network)
        {
            if (network == null) return;
            if (!network.IsInitialized)
            {
                ShowToast($"{network.NetworkDisplayName} not initialized yet.");
                return;
            }
            network.OpenDiagnosticTool();
        }

        public void BuyShopProduct(
            string productId,
            int coinReward,
            int infinityHeartMinutes,
            bool removesAds,
            Action onSuccess = null)
        {
            BuyShopProductAsync(productId, coinReward, infinityHeartMinutes, removesAds, onSuccess).Forget();
        }

        private async UniTaskVoid BuyShopProductAsync(
            string productId,
            int coinReward,
            int infinityHeartMinutes,
            bool removesAds,
            Action onSuccess)
        {
            if (isPurchaseInFlight)
            {
                ShowToast("Purchase already in progress.");
                return;
            }

            if (_iapManager == null || !_iapManager.IsInitialized)
            {
                ShowToast("IAP Store is still connecting...");
                return;
            }

            isPurchaseInFlight = true;
            if (UIToastManager.Ins != null) UIToastManager.Ins.SetWaiting(true);

            try
            {
                PurchaseResult result = await _iapManager.BuyProductAsync(productId, this.GetCancellationTokenOnDestroy());
                if (UIToastManager.Ins != null) UIToastManager.Ins.SetWaiting(false);

                if (result != null && result.Success)
                {
                    if (coinReward > 0)
                    {
                        GameData.AddCoin(coinReward);
                        if (UICoin.Ins != null) UICoin.Ins.PlayCoinGainFeedback(coinReward);
                    }

                    if (infinityHeartMinutes > 0)
                    {
                        HeartSystem.AddInfinityTime(infinityHeartMinutes);
                    }

                    if (removesAds)
                    {
                        UserDataService.SetNoAdsPurchased(true);
                        if (_adMobManager != null && _adMobManager.IsBannerShowing) _adMobManager.HideBanner();
                        if (_appLovinManager != null && _appLovinManager.IsBannerShowing) _appLovinManager.HideBanner();
                    }

                    if (_firebaseManager != null && _firebaseManager.IsInitialized)
                    {
                        var parameters = new Dictionary<string, object>
                        {
                            { "product_id", productId },
                            { "transaction_id", result.TransactionId ?? string.Empty },
                            { "coins_granted", coinReward }
                        };
                        _firebaseManager.LogEvent("iap_purchase_success", parameters);
                    }

                    onSuccess?.Invoke();
                    ShowToast($"Purchased: {productId}");
                }
                else
                {
                    string err = result != null ? result.ErrorMessage : "Purchase failed";
                    ShowToast(err);
                }
            }
            finally
            {
                if (UIToastManager.Ins != null) UIToastManager.Ins.SetWaiting(false);
                isPurchaseInFlight = false;
            }
        }

        public void RestorePurchases()
        {
            RestorePurchasesAsync().Forget();
        }

        private async UniTaskVoid RestorePurchasesAsync()
        {
            if (isPurchaseInFlight) return;
            if (_iapManager == null || !_iapManager.IsInitialized)
            {
                ShowToast("IAP Store not ready yet.");
                return;
            }

            isPurchaseInFlight = true;
            if (UIToastManager.Ins != null) UIToastManager.Ins.SetWaiting(true);

            try
            {
                (bool success, string message) = await _iapManager.RestorePurchaseAsync(this.GetCancellationTokenOnDestroy());
                if (success)
                {
                    bool restoredNoAds = _iapManager.IsProductPurchased("com.sixteenstudio.noads_bundle")
                                      || _iapManager.IsProductPurchased("com.sixteenstudio.noads_remove")
                                      || _iapManager.IsProductPurchased("com.sixteenstudio.demo.remove_ads");
                    if (restoredNoAds)
                    {
                        UserDataService.SetNoAdsPurchased(true);
                        if (_adMobManager != null && _adMobManager.IsBannerShowing) _adMobManager.HideBanner();
                        if (_appLovinManager != null && _appLovinManager.IsBannerShowing) _appLovinManager.HideBanner();
                    }

                    if (_iapManager.IsProductPurchased("com.sixteenstudio.starter_pack"))
                    {
                        UserDataService.Data.lobby.starterPackPurchased = true;
                        UserDataService.Save();
                    }

                    RefreshShopPackViews();
                }
                ShowToast(message);
            }
            finally
            {
                if (UIToastManager.Ins != null) UIToastManager.Ins.SetWaiting(false);
                isPurchaseInFlight = false;
            }
        }

        public void ResetTestData()
        {
            UserDataService.DeleteAllData();
            if (_iapManager != null) _iapManager.ResetLocalTestState();

            UserData freshData = UserDataService.Data;
            GameData.SetCoinBalance(freshData.economy.coin);
            GameData.SetHeartBalance(freshData.economy.heart);
            GameData.SelectLevel(freshData.level.selectedLevel);
            UserDataService.SetNoAdsPurchased(false);

            RefreshShopPackViews();
            OnTestDataReset?.Invoke();
            DebugLogger.Log(SDKType.System, "Local UserData & IAP test state reset to defaults.", SDKLogLevel.Info);
            ShowToast("Test Data Reset!");
        }

        private void RefreshShopPackViews()
        {
            if (_shopPacksRoot == null) return;
            PackShopBase[] packs = _shopPacksRoot.GetComponentsInChildren<PackShopBase>(true);
            for (int i = 0; i < packs.Length; i++)
            {
                if (packs[i] != null) packs[i].RefreshState();
            }
        }

        private void HideOtherNetworkBanner(IAdNetworkService activeNetwork)
        {
            if (!ReferenceEquals(activeNetwork, _adMobManager) && _adMobManager != null && _adMobManager.IsBannerShowing)
            {
                _adMobManager.HideBanner();
            }

            if (!ReferenceEquals(activeNetwork, _appLovinManager) && _appLovinManager != null && _appLovinManager.IsBannerShowing)
            {
                _appLovinManager.HideBanner();
            }
        }

        private static void ShowToast(string message)
        {
            if (UIToastManager.Ins != null && !string.IsNullOrEmpty(message))
            {
                UIToastManager.Ins.ShowToast(message);
            }
        }

        private void OnDestroy()
        {
            OnTestDataReset = null;
            if (Instance == this) Instance = null;
        }
    }
}
