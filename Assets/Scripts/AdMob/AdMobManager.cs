using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.ScriptableObjects;

namespace SixteenStudio.SDKIntegration.AdMob
{
    [DisallowMultipleComponent]
    public class AdMobManager : SDKManagerBase, IAdMobService
    {
        [SerializeField] private SDKConfig config;

        public override SDKType Type => SDKType.GoogleAdMob;

        public bool IsBannerShowing { get; private set; }
        public bool IsInterstitialReady { get; private set; }
        public bool IsRewardedReady { get; private set; }

        public override UniTask InitializeAsync(CancellationToken cancellationToken = default)
        {
            return InitializeAdMobAsync(cancellationToken);
        }

        public async UniTask InitializeAdMobAsync(CancellationToken cancellationToken = default)
        {
            if (Status == SDKStatus.Initializing || Status == SDKStatus.Initialized)
            {
                LogMessage("Google AdMob initialization already requested or completed.", SDKLogLevel.Warning);
                return;
            }

            UpdateSDKStatus(SDKStatus.Initializing, "Initializing Google Mobile Ads SDK (UniTask)...");

            try
            {
                await UniTask.Delay(1000, cancellationToken: cancellationToken);

                IsInterstitialReady = true;
                IsRewardedReady = true;

                string appId = (config != null) ? config.AdMobAppId : "ca-app-pub-3940256099942544~3347511713";
                UpdateSDKStatus(SDKStatus.Initialized, $"AdMob SDK Initialized (AppId: {appId})");
                LogMessage("Google AdMob Test Ads ready (Banner, Interstitial, Rewarded).", SDKLogLevel.Success);
            }
            catch (OperationCanceledException)
            {
                LogMessage("AdMob initialization was canceled.", SDKLogLevel.Warning);
            }
            catch (Exception ex)
            {
                HandleSDKError("AdMob initialization failed", ex);
            }
        }

        public void ShowBanner()
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AdMob Banner: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            if (IsBannerShowing)
            {
                LogMessage("AdMob Banner is already displaying.", SDKLogLevel.Info);
                return;
            }

            IsBannerShowing = true;
            string bannerId = (config != null) ? config.AdMobBannerId : "Test Banner";
            LogMessage($"[AdMob] Displaying Test Banner Ad (AdUnit: {bannerId})", SDKLogLevel.Success);
        }

        public void HideBanner()
        {
            if (!IsBannerShowing)
            {
                LogMessage("AdMob Banner is not currently displayed.", SDKLogLevel.Info);
                return;
            }

            IsBannerShowing = false;
            LogMessage("[AdMob] Banner Ad hidden.", SDKLogLevel.Info);
        }

        public async UniTask ShowInterstitialAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AdMob Interstitial: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            if (!IsInterstitialReady)
            {
                LogMessage("AdMob Interstitial not loaded yet. Requesting load...", SDKLogLevel.Warning);
                ReloadInterstitialAsync(cancellationToken).Forget();
                return;
            }

            string interId = (config != null) ? config.AdMobInterstitialId : "Test Interstitial";
            LogMessage($"[AdMob] Opening Interstitial Ad (AdUnit: {interId})", SDKLogLevel.Info);

            try
            {
                await UniTask.Delay(1500, cancellationToken: cancellationToken);

                LogMessage("[AdMob] Interstitial Ad closed by user.", SDKLogLevel.Info);
                IsInterstitialReady = false;

                // Preload next interstitial
                ReloadInterstitialAsync(this.GetCancellationTokenOnDestroy()).Forget();
            }
            catch (OperationCanceledException)
            {
                LogMessage("Interstitial display canceled.", SDKLogLevel.Warning);
            }
        }

        private async UniTaskVoid ReloadInterstitialAsync(CancellationToken cancellationToken)
        {
            try
            {
                await UniTask.Delay(2000, cancellationToken: cancellationToken);
                IsInterstitialReady = true;
                LogMessage("[AdMob] New Interstitial Ad preloaded and ready.", SDKLogLevel.Info);
            }
            catch (OperationCanceledException) { }
        }

        public async UniTask<RewardResult> ShowRewardedAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AdMob Rewarded: SDK not initialized.", SDKLogLevel.Warning);
                return new RewardResult(false, null, "Coins", 0);
            }

            if (!IsRewardedReady)
            {
                LogMessage("AdMob Rewarded Ad not ready. Preloading...", SDKLogLevel.Warning);
                ReloadRewardedAsync(cancellationToken).Forget();
                return new RewardResult(false, null, "Coins", 0);
            }

            string rewardedId = (config != null) ? config.AdMobRewardedId : "Test Rewarded";
            LogMessage($"[AdMob] Playing Rewarded Ad (AdUnit: {rewardedId})", SDKLogLevel.Info);

            try
            {
                await UniTask.Delay(2000, cancellationToken: cancellationToken);

                var reward = new RewardResult(true, "admob_rewarded_test", "Coins", 50);
                LogMessage($"[AdMob] User completed rewarded ad! Reward earned: {reward.Amount} {reward.RewardType}", SDKLogLevel.Success);

                IsRewardedReady = false;

                // Preload next rewarded ad
                ReloadRewardedAsync(this.GetCancellationTokenOnDestroy()).Forget();

                return reward;
            }
            catch (OperationCanceledException)
            {
                LogMessage("Rewarded ad display canceled.", SDKLogLevel.Warning);
                return new RewardResult(false, null, "Coins", 0);
            }
        }

        private async UniTaskVoid ReloadRewardedAsync(CancellationToken cancellationToken)
        {
            try
            {
                await UniTask.Delay(2000, cancellationToken: cancellationToken);
                IsRewardedReady = true;
                LogMessage("[AdMob] New Rewarded Ad preloaded and ready.", SDKLogLevel.Info);
            }
            catch (OperationCanceledException) { }
        }
    }
}
