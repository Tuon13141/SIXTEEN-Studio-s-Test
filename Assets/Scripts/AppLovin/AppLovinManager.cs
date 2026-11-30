using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.ScriptableObjects;
using SixteenStudio.SDKIntegration.UI;

namespace SixteenStudio.SDKIntegration.AppLovin
{
    [DisallowMultipleComponent]
    public class AppLovinManager : SDKManagerBase, IAppLovinService
    {
        [SerializeField] private SDKConfig config;

        public override SDKType Type => SDKType.AppLovinMax;

        public bool IsBannerShowing { get; private set; }
        public bool IsInterstitialReady { get; private set; }
        public bool IsRewardedReady { get; private set; }

        public override UniTask InitializeAsync(CancellationToken cancellationToken = default)
        {
            return InitializeAppLovinAsync(cancellationToken);
        }

        public async UniTask InitializeAppLovinAsync(CancellationToken cancellationToken = default)
        {
            if (Status == SDKStatus.Initializing || Status == SDKStatus.Initialized)
            {
                LogMessage("AppLovin MAX initialization already requested or completed.", SDKLogLevel.Warning);
                return;
            }

            UpdateSDKStatus(SDKStatus.Initializing, "Initializing AppLovin MAX SDK with Mediation Config (UniTask)...");

            try
            {
                await UniTask.Delay(1000, cancellationToken: cancellationToken);

                IsInterstitialReady = true;
                IsRewardedReady = true;

                string sdkKey = (config != null) ? config.AppLovinSdkKey : "DEFAULT_MAX_KEY";
                UpdateSDKStatus(SDKStatus.Initialized, $"AppLovin MAX SDK Initialized (Key: {sdkKey.Substring(0, Math.Min(sdkKey.Length, 12))}...)");
                LogMessage("AppLovin MAX Test Mode enabled. Mediation networks simulated.", SDKLogLevel.Success);
            }
            catch (OperationCanceledException)
            {
                LogMessage("AppLovin initialization was canceled.", SDKLogLevel.Warning);
            }
            catch (Exception ex)
            {
                HandleSDKError("AppLovin MAX initialization failed", ex);
            }
        }

        public void ShowBanner()
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AppLovin Banner: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            if (IsBannerShowing)
            {
                LogMessage("AppLovin Banner is already active.", SDKLogLevel.Info);
                return;
            }

            IsBannerShowing = true;
            string bannerId = (config != null) ? config.AppLovinBannerId : "Test MAX Banner";
            LogMessage($"[AppLovin MAX] Displaying Banner Ad (AdUnit: {bannerId})", SDKLogLevel.Success);

            if (AdVisualOverlayUI.Instance != null)
            {
                AdVisualOverlayUI.Instance.ShowBanner(
                    "AppLovin MAX",
                    bannerId,
                    new Color(0.08f, 0.72f, 0.42f),
                    onClick: () => LogMessage("[AppLovin Banner] User clicked banner ad!", SDKLogLevel.Info),
                    onClose: () => HideBanner()
                );
            }
        }

        public void HideBanner()
        {
            if (!IsBannerShowing)
            {
                LogMessage("AppLovin Banner is not currently displayed.", SDKLogLevel.Info);
                return;
            }

            IsBannerShowing = false;
            LogMessage("[AppLovin MAX] Banner Ad hidden.", SDKLogLevel.Info);

            if (AdVisualOverlayUI.Instance != null)
            {
                AdVisualOverlayUI.Instance.HideBanner();
            }
        }

        public async UniTask ShowInterstitialAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AppLovin Interstitial: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            if (!IsInterstitialReady)
            {
                LogMessage("AppLovin Interstitial not ready yet. Preloading...", SDKLogLevel.Warning);
                ReloadInterstitialAsync(cancellationToken).Forget();
                return;
            }

            string interId = (config != null) ? config.AppLovinInterstitialId : "Test MAX Interstitial";
            LogMessage($"[AppLovin MAX] Opening Interstitial Ad (AdUnit: {interId})", SDKLogLevel.Info);

            try
            {
                if (AdVisualOverlayUI.Instance != null)
                {
                    await AdVisualOverlayUI.Instance.ShowInterstitialAsync("AppLovin MAX", interId, cancellationToken);
                }
                else
                {
                    await UniTask.Delay(1500, cancellationToken: cancellationToken);
                }

                LogMessage("[AppLovin MAX] Interstitial Ad dismissed.", SDKLogLevel.Info);
                IsInterstitialReady = false;

                // Preload next interstitial
                ReloadInterstitialAsync(this.GetCancellationTokenOnDestroy()).Forget();
            }
            catch (OperationCanceledException)
            {
                LogMessage("AppLovin Interstitial display canceled.", SDKLogLevel.Warning);
            }
        }

        private async UniTaskVoid ReloadInterstitialAsync(CancellationToken cancellationToken)
        {
            try
            {
                await UniTask.Delay(2000, cancellationToken: cancellationToken);
                IsInterstitialReady = true;
                LogMessage("[AppLovin MAX] New Interstitial Ad preloaded.", SDKLogLevel.Info);
            }
            catch (OperationCanceledException) { }
        }

        public async UniTask<RewardResult> ShowRewardedAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AppLovin Rewarded: SDK not initialized.", SDKLogLevel.Warning);
                return new RewardResult(false, null, "Gems", 0);
            }

            if (!IsRewardedReady)
            {
                LogMessage("AppLovin Rewarded Ad not ready. Preloading...", SDKLogLevel.Warning);
                ReloadRewardedAsync(cancellationToken).Forget();
                return new RewardResult(false, null, "Gems", 0);
            }

            string rewardedId = (config != null) ? config.AppLovinRewardedId : "Test MAX Rewarded";
            LogMessage($"[AppLovin MAX] Playing Rewarded Ad (AdUnit: {rewardedId})", SDKLogLevel.Info);

            try
            {
                RewardResult reward;
                if (AdVisualOverlayUI.Instance != null)
                {
                    reward = await AdVisualOverlayUI.Instance.ShowRewardedAsync("AppLovin MAX", rewardedId, "Gems", 20, cancellationToken);
                }
                else
                {
                    await UniTask.Delay(2000, cancellationToken: cancellationToken);
                    reward = new RewardResult(true, "applovin_rewarded_test", "Gems", 20);
                }

                if (reward.Earned)
                {
                    LogMessage($"[AppLovin MAX] User rewarded! Reward earned: {reward.Amount} {reward.RewardType}", SDKLogLevel.Success);
                }
                else
                {
                    LogMessage("[AppLovin MAX] Rewarded ad closed without completing.", SDKLogLevel.Warning);
                }

                IsRewardedReady = false;

                // Preload next rewarded ad
                ReloadRewardedAsync(this.GetCancellationTokenOnDestroy()).Forget();

                return reward;
            }
            catch (OperationCanceledException)
            {
                LogMessage("AppLovin Rewarded ad display canceled.", SDKLogLevel.Warning);
                return new RewardResult(false, null, "Gems", 0);
            }
        }

        private async UniTaskVoid ReloadRewardedAsync(CancellationToken cancellationToken)
        {
            try
            {
                await UniTask.Delay(2000, cancellationToken: cancellationToken);
                IsRewardedReady = true;
                LogMessage("[AppLovin MAX] New Rewarded Ad preloaded.", SDKLogLevel.Info);
            }
            catch (OperationCanceledException) { }
        }
    }
}
