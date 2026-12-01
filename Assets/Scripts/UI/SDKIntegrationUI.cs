using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SixteenStudio.SDKIntegration.AdMob;
using SixteenStudio.SDKIntegration.AppLovin;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.Firebase;
using SixteenStudio.SDKIntegration.IAP;

namespace SixteenStudio.SDKIntegration.UI
{
    public class SDKIntegrationUI : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private FirebaseManager firebaseManager;
        [SerializeField] private IAPManager iapManager;
        [SerializeField] private AdMobManager adMobManager;
        [SerializeField] private AppLovinManager appLovinManager;

        [Header("Status UI")]
        [SerializeField] private SDKStatusUI statusUI;

        [Header("Firebase Test Buttons")]
        [SerializeField] private Button btnInitFirebase;
        [SerializeField] private Button btnFirebaseLogEvent;
        [SerializeField] private Button btnFirebaseLogEventParams;
        [SerializeField] private Button btnFirebaseSetUser;

        [Header("IAP Test Buttons")]
        [SerializeField] private Button btnInitIAP;
        [SerializeField] private Button btnIAPBuyConsumable;
        [SerializeField] private Button btnIAPBuyNonConsumable;
        [SerializeField] private Button btnIAPRestore;

        [Header("IAP Store Mockup Economy")]
        [SerializeField] private TextMeshProUGUI playerCoinsText;
        [SerializeField] private TextMeshProUGUI adsStatusText;
        private int playerCoins = 100;

        [Header("AdMob Test Buttons")]
        [SerializeField] private Button btnInitAdMob;
        [SerializeField] private Button btnAdMobShowBanner;
        [SerializeField] private Button btnAdMobHideBanner;
        [SerializeField] private Button btnAdMobShowInterstitial;
        [SerializeField] private Button btnAdMobShowRewarded;

        [Header("AppLovin MAX Test Buttons")]
        [SerializeField] private Button btnInitAppLovin;
        [SerializeField] private Button btnAppLovinShowBanner;
        [SerializeField] private Button btnAppLovinHideBanner;
        [SerializeField] private Button btnAppLovinShowInterstitial;
        [SerializeField] private Button btnAppLovinShowRewarded;

        [Header("Debug Log Console")]
        [SerializeField] private TextMeshProUGUI logDisplayText;
        [SerializeField] private ScrollRect logScrollRect;
        [SerializeField] private Button btnClearLogs;

        private readonly StringBuilder logBuilder = new StringBuilder(4096);

        private void Awake()
        {
            // Keep dashboard canvas below runtime SDK ad canvases (e.g., Google Mobile Ads Editor placeholders at order 0)
            Canvas canvas = GetComponent<Canvas>();
            if (canvas != null && canvas.sortingOrder >= 0)
            {
                canvas.sortingOrder = -1;
            }
        }

        private void OnEnable()
        {
            RegisterButtonCallbacks();
            RegisterLogger();
            BindStatusUI();
        }

        private void OnDisable()
        {
            UnregisterButtonCallbacks();
            UnregisterLogger();
            UnbindStatusUI();
        }

        private void BindStatusUI()
        {
            if (statusUI == null) return;

            if (firebaseManager != null) statusUI.BindService(firebaseManager);
            if (iapManager != null) statusUI.BindService(iapManager);
            if (adMobManager != null) statusUI.BindService(adMobManager);
            if (appLovinManager != null) statusUI.BindService(appLovinManager);
        }

        private void UnbindStatusUI()
        {
            if (statusUI == null) return;

            if (firebaseManager != null) statusUI.UnbindService(firebaseManager);
            if (iapManager != null) statusUI.UnbindService(iapManager);
            if (adMobManager != null) statusUI.UnbindService(adMobManager);
            if (appLovinManager != null) statusUI.UnbindService(appLovinManager);
        }

        private void RegisterLogger()
        {
            DebugLogger.OnLogAdded += HandleLogAdded;
            DebugLogger.OnLogsCleared += HandleLogsCleared;

            logBuilder.Clear();
            foreach (var entry in DebugLogger.Logs)
            {
                AppendLogEntryToBuilder(entry);
            }
            UpdateLogDisplay();
        }

        private void UnregisterLogger()
        {
            DebugLogger.OnLogAdded -= HandleLogAdded;
            DebugLogger.OnLogsCleared -= HandleLogsCleared;
        }

        private void HandleLogAdded(LogEntry entry)
        {
            AppendLogEntryToBuilder(entry);
            UpdateLogDisplay();
        }

        private void HandleLogsCleared()
        {
            logBuilder.Clear();
            UpdateLogDisplay();
        }

        private void AppendLogEntryToBuilder(LogEntry entry)
        {
            string colorHex = GetColorHexForLogLevel(entry.Level);
            logBuilder.Append("<color=#").Append(colorHex).Append(">[")
                      .Append(entry.Timestamp.ToString("HH:mm:ss")).Append("] [")
                      .Append(entry.Type).Append("] ")
                      .Append(entry.Message).Append("</color>\n");
        }

        private void UpdateLogDisplay()
        {
            if (logDisplayText != null)
            {
                logDisplayText.text = logBuilder.ToString();
            }

            if (logScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                logScrollRect.verticalNormalizedPosition = 0f;
            }
        }

        private string GetColorHexForLogLevel(SDKLogLevel level)
        {
            switch (level)
            {
                case SDKLogLevel.Success: return "55FF55";
                case SDKLogLevel.Warning: return "FFAA00";
                case SDKLogLevel.Error:   return "FF5555";
                default:                  return "DDDDDD";
            }
        }

        private void RegisterButtonCallbacks()
        {
            // Firebase Buttons
            if (btnInitFirebase != null) btnInitFirebase.onClick.AddListener(OnInitFirebaseClicked);
            if (btnFirebaseLogEvent != null) btnFirebaseLogEvent.onClick.AddListener(OnFirebaseLogEventClicked);
            if (btnFirebaseLogEventParams != null) btnFirebaseLogEventParams.onClick.AddListener(OnFirebaseLogEventWithParamsClicked);
            if (btnFirebaseSetUser != null) btnFirebaseSetUser.onClick.AddListener(OnFirebaseSetUserClicked);

            // IAP Buttons
            if (btnInitIAP != null) btnInitIAP.onClick.AddListener(OnInitIAPClicked);
            if (btnIAPBuyConsumable != null) btnIAPBuyConsumable.onClick.AddListener(OnIAPBuyConsumableClicked);
            if (btnIAPBuyNonConsumable != null) btnIAPBuyNonConsumable.onClick.AddListener(OnIAPBuyNonConsumableClicked);
            if (btnIAPRestore != null) btnIAPRestore.onClick.AddListener(OnIAPRestoreClicked);

            // AdMob Buttons
            if (btnInitAdMob != null) btnInitAdMob.onClick.AddListener(OnInitAdMobClicked);
            if (btnAdMobShowBanner != null) btnAdMobShowBanner.onClick.AddListener(OnAdMobShowBannerClicked);
            if (btnAdMobHideBanner != null) btnAdMobHideBanner.onClick.AddListener(OnAdMobHideBannerClicked);
            if (btnAdMobShowInterstitial != null) btnAdMobShowInterstitial.onClick.AddListener(OnAdMobShowInterstitialClicked);
            if (btnAdMobShowRewarded != null) btnAdMobShowRewarded.onClick.AddListener(OnAdMobShowRewardedClicked);

            // AppLovin MAX Buttons
            if (btnInitAppLovin != null) btnInitAppLovin.onClick.AddListener(OnInitAppLovinClicked);
            if (btnAppLovinShowBanner != null) btnAppLovinShowBanner.onClick.AddListener(OnAppLovinShowBannerClicked);
            if (btnAppLovinHideBanner != null) btnAppLovinHideBanner.onClick.AddListener(OnAppLovinHideBannerClicked);
            if (btnAppLovinShowInterstitial != null) btnAppLovinShowInterstitial.onClick.AddListener(OnAppLovinShowInterstitialClicked);
            if (btnAppLovinShowRewarded != null) btnAppLovinShowRewarded.onClick.AddListener(OnAppLovinShowRewardedClicked);

            // Clear Log Button
            if (btnClearLogs != null) btnClearLogs.onClick.AddListener(OnClearLogsClicked);
        }

        private void UnregisterButtonCallbacks()
        {
            if (btnInitFirebase != null) btnInitFirebase.onClick.RemoveListener(OnInitFirebaseClicked);
            if (btnFirebaseLogEvent != null) btnFirebaseLogEvent.onClick.RemoveListener(OnFirebaseLogEventClicked);
            if (btnFirebaseLogEventParams != null) btnFirebaseLogEventParams.onClick.RemoveListener(OnFirebaseLogEventWithParamsClicked);
            if (btnFirebaseSetUser != null) btnFirebaseSetUser.onClick.RemoveListener(OnFirebaseSetUserClicked);

            if (btnInitIAP != null) btnInitIAP.onClick.RemoveListener(OnInitIAPClicked);
            if (btnIAPBuyConsumable != null) btnIAPBuyConsumable.onClick.RemoveListener(OnIAPBuyConsumableClicked);
            if (btnIAPBuyNonConsumable != null) btnIAPBuyNonConsumable.onClick.RemoveListener(OnIAPBuyNonConsumableClicked);
            if (btnIAPRestore != null) btnIAPRestore.onClick.RemoveListener(OnIAPRestoreClicked);

            if (btnInitAdMob != null) btnInitAdMob.onClick.RemoveListener(OnInitAdMobClicked);
            if (btnAdMobShowBanner != null) btnAdMobShowBanner.onClick.RemoveListener(OnAdMobShowBannerClicked);
            if (btnAdMobHideBanner != null) btnAdMobHideBanner.onClick.RemoveListener(OnAdMobHideBannerClicked);
            if (btnAdMobShowInterstitial != null) btnAdMobShowInterstitial.onClick.RemoveListener(OnAdMobShowInterstitialClicked);
            if (btnAdMobShowRewarded != null) btnAdMobShowRewarded.onClick.RemoveListener(OnAdMobShowRewardedClicked);

            if (btnInitAppLovin != null) btnInitAppLovin.onClick.RemoveListener(OnInitAppLovinClicked);
            if (btnAppLovinShowBanner != null) btnAppLovinShowBanner.onClick.RemoveListener(OnAppLovinShowBannerClicked);
            if (btnAppLovinHideBanner != null) btnAppLovinHideBanner.onClick.RemoveListener(OnAppLovinHideBannerClicked);
            if (btnAppLovinShowInterstitial != null) btnAppLovinShowInterstitial.onClick.RemoveListener(OnAppLovinShowInterstitialClicked);
            if (btnAppLovinShowRewarded != null) btnAppLovinShowRewarded.onClick.RemoveListener(OnAppLovinShowRewardedClicked);

            if (btnClearLogs != null) btnClearLogs.onClick.RemoveListener(OnClearLogsClicked);
        }

        // Firebase Event Handlers (UniTask Async)
        private async void OnInitFirebaseClicked()
        {
            if (firebaseManager != null)
            {
                await firebaseManager.InitializeFirebaseAsync(this.GetCancellationTokenOnDestroy());
            }
        }

        private void OnFirebaseLogEventClicked()
        {
            if (firebaseManager != null) firebaseManager.LogEvent("test_simple_event");
        }

        private void OnFirebaseLogEventWithParamsClicked()
        {
            if (firebaseManager != null)
            {
                var dict = new Dictionary<string, object>
                {
                    { "level_number", 1 },
                    { "difficulty", "Normal" },
                    { "score", 999 }
                };
                firebaseManager.LogEvent("level_completed", dict);
            }
        }

        private void OnFirebaseSetUserClicked()
        {
            if (firebaseManager != null)
            {
                firebaseManager.SetUserId("tester_user_001");
                firebaseManager.SetUserProperty("subscription_tier", "FreeTier");
            }
        }

        // IAP Event Handlers (UniTask Async)
        private async void OnInitIAPClicked()
        {
            if (iapManager != null)
            {
                await iapManager.InitializeIAPAsync(this.GetCancellationTokenOnDestroy());
            }
        }

        private async void OnIAPBuyConsumableClicked()
        {
            if (iapManager != null)
            {
                var result = await iapManager.BuyProductAsync("com.sixteenstudio.demo.coins100", this.GetCancellationTokenOnDestroy());
                DebugLogger.Log(SDKType.InAppPurchase, $"UniTask Buy Result: Success={result.Success}, ProductId={result.ProductId}", SDKLogLevel.Info);

                if (result.Success)
                {
                    playerCoins += 100;
                    if (playerCoinsText != null) playerCoinsText.text = $"BALANCE: {playerCoins} COINS";
                }
            }
        }

        private async void OnIAPBuyNonConsumableClicked()
        {
            if (iapManager != null)
            {
                var result = await iapManager.BuyProductAsync("com.sixteenstudio.demo.remove_ads", this.GetCancellationTokenOnDestroy());
                DebugLogger.Log(SDKType.InAppPurchase, $"UniTask Buy Result: Success={result.Success}, ProductId={result.ProductId}", SDKLogLevel.Info);

                if (result.Success)
                {
                    if (adMobManager != null) adMobManager.HideBanner();
                    if (appLovinManager != null) appLovinManager.HideBanner();
                    if (adsStatusText != null) adsStatusText.text = "ADS STATUS: REMOVED";
                    DebugLogger.Log(SDKType.InAppPurchase, "[CROSS-SDK SYNERGY] 'Remove Ads' purchased! Ad banners automatically deactivated across all networks.", SDKLogLevel.Success);
                }
            }
        }

        private async void OnIAPRestoreClicked()
        {
            if (iapManager != null)
            {
                var (success, msg) = await iapManager.RestorePurchaseAsync(this.GetCancellationTokenOnDestroy());
                DebugLogger.Log(SDKType.InAppPurchase, $"UniTask Restore Result: {msg}", success ? SDKLogLevel.Success : SDKLogLevel.Error);
            }
        }

        // AdMob Event Handlers (UniTask Async)
        private async void OnInitAdMobClicked()
        {
            if (adMobManager != null)
            {
                await adMobManager.InitializeAdMobAsync(this.GetCancellationTokenOnDestroy());
            }
        }

        private void OnAdMobShowBannerClicked()
        {
            if (adMobManager != null) adMobManager.ShowBanner();
        }

        private void OnAdMobHideBannerClicked()
        {
            if (adMobManager != null) adMobManager.HideBanner();
        }

        private async void OnAdMobShowInterstitialClicked()
        {
            if (adMobManager != null)
            {
                await adMobManager.ShowInterstitialAsync(this.GetCancellationTokenOnDestroy());
            }
        }

        private async void OnAdMobShowRewardedClicked()
        {
            if (adMobManager != null)
            {
                var reward = await adMobManager.ShowRewardedAsync(this.GetCancellationTokenOnDestroy());
                DebugLogger.Log(SDKType.GoogleAdMob, $"UniTask Rewarded Result: Earned={reward.Earned}, Amount={reward.Amount} {reward.RewardType}", SDKLogLevel.Success);

                if (reward.Earned)
                {
                    playerCoins += reward.Amount;
                    if (playerCoinsText != null) playerCoinsText.text = $"BALANCE: {playerCoins} COINS";

                    if (firebaseManager != null)
                    {
                        var dict = new Dictionary<string, object>
                        {
                            { "ad_network", "GoogleAdMob" },
                            { "reward_type", reward.RewardType },
                            { "reward_amount", reward.Amount }
                        };
                        firebaseManager.LogEvent("ad_reward_claimed", dict);
                        DebugLogger.Log(SDKType.Firebase, $"[CROSS-SDK] Logged 'ad_reward_claimed' to Firebase Analytics (+{reward.Amount} {reward.RewardType}).", SDKLogLevel.Success);
                    }
                }
            }
        }

        // AppLovin Event Handlers (UniTask Async)
        private async void OnInitAppLovinClicked()
        {
            if (appLovinManager != null)
            {
                await appLovinManager.InitializeAppLovinAsync(this.GetCancellationTokenOnDestroy());
            }
        }

        private void OnAppLovinShowBannerClicked()
        {
            if (appLovinManager != null) appLovinManager.ShowBanner();
        }

        private void OnAppLovinHideBannerClicked()
        {
            if (appLovinManager != null) appLovinManager.HideBanner();
        }

        private async void OnAppLovinShowInterstitialClicked()
        {
            if (appLovinManager != null)
            {
                await appLovinManager.ShowInterstitialAsync(this.GetCancellationTokenOnDestroy());
            }
        }

        private async void OnAppLovinShowRewardedClicked()
        {
            if (appLovinManager != null)
            {
                var reward = await appLovinManager.ShowRewardedAsync(this.GetCancellationTokenOnDestroy());
                DebugLogger.Log(SDKType.AppLovinMax, $"UniTask Rewarded Result: Earned={reward.Earned}, Amount={reward.Amount} {reward.RewardType}", SDKLogLevel.Success);

                if (reward.Earned)
                {
                    playerCoins += reward.Amount;
                    if (playerCoinsText != null) playerCoinsText.text = $"BALANCE: {playerCoins} COINS";

                    if (firebaseManager != null)
                    {
                        var dict = new Dictionary<string, object>
                        {
                            { "ad_network", "AppLovinMAX" },
                            { "reward_type", reward.RewardType },
                            { "reward_amount", reward.Amount }
                        };
                        firebaseManager.LogEvent("ad_reward_claimed", dict);
                        DebugLogger.Log(SDKType.Firebase, $"[CROSS-SDK] Logged 'ad_reward_claimed' to Firebase Analytics (+{reward.Amount} {reward.RewardType}).", SDKLogLevel.Success);
                    }
                }
            }
        }

        private void OnClearLogsClicked()
        {
            DebugLogger.Clear();
        }
    }
}
