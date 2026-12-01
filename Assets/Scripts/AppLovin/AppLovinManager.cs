using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.ScriptableObjects;

namespace SixteenStudio.SDKIntegration.AppLovin
{
    [DisallowMultipleComponent]
    public class AppLovinManager : SDKManagerBase, IAppLovinService
    {
        [SerializeField] private SDKConfig config;

        public override SDKType Type => SDKType.AppLovinMax;

        public string NetworkDisplayName => "AppLovin MAX";
        public event Action OnAdStateChanged;

        public bool IsBannerShowing { get; private set; }
        public bool IsInterstitialReady => IsInitialized && hasRequestedInterstitial && MaxSdk.IsInterstitialReady(InterstitialAdUnitId);
        public bool IsInterstitialLoading => isLoadingInterstitial;
        public bool IsRewardedReady => IsInitialized && hasRequestedRewarded && MaxSdk.IsRewardedAdReady(RewardedAdUnitId);
        public bool IsRewardedLoading => isLoadingRewarded;

        private string BannerAdUnitId => config != null ? config.AppLovinBannerId : "demo_max_banner_android";
        private string InterstitialAdUnitId => config != null ? config.AppLovinInterstitialId : "demo_max_interstitial_android";
        private string RewardedAdUnitId => config != null ? config.AppLovinRewardedId : "demo_max_rewarded_android";

        private bool callbacksRegistered;
        private bool isBannerCreated;
        private bool hasRequestedInterstitial;
        private bool hasRequestedRewarded;
        private bool isLoadingInterstitial;
        private bool isLoadingRewarded;

        private UniTaskCompletionSource<MaxSdkBase.SdkConfiguration> initTcs;
        private UniTaskCompletionSource interstitialCloseTcs;
        private UniTaskCompletionSource rewardedCloseTcs;

        private bool pendingRewardEarned;
        private string pendingRewardType = "Gems";
        private int pendingRewardAmount = 20;

        protected override void OnDestroy()
        {
            UnregisterMaxCallbacks();
            if (isBannerCreated)
            {
                MaxSdk.DestroyBanner(BannerAdUnitId);
                isBannerCreated = false;
            }
            IsBannerShowing = false;
            OnAdStateChanged = null;
            base.OnDestroy();
        }

        private void NotifyAdStateChanged()
        {
            OnAdStateChanged?.Invoke();
        }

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

            RegisterMaxCallbacks();
            UpdateSDKStatus(SDKStatus.Initializing, "Initializing AppLovin MAX SDK...");

            try
            {
                if (!MaxSdk.IsInitialized())
                {
                    initTcs = new UniTaskCompletionSource<MaxSdkBase.SdkConfiguration>();
                    MaxSdk.InitializeSdk();

                    using (cancellationToken.Register(() => initTcs?.TrySetCanceled()))
                    {
                        await initTcs.Task;
                    }
                }

                await UniTask.SwitchToMainThread(cancellationToken);

                string sdkKey = config != null ? config.AppLovinSdkKey : "DEFAULT_MAX_KEY";
                UpdateSDKStatus(SDKStatus.Initialized, $"AppLovin MAX SDK v{MaxSdk.Version} Initialized (Key: {sdkKey.Substring(0, Math.Min(sdkKey.Length, 12))}...)");
                LogMessage("[AppLovin MAX] SDK Initialized. Preloading Interstitial & Rewarded ads...", SDKLogLevel.Success);

                LoadInterstitial();
                LoadRewarded();
            }
            catch (OperationCanceledException)
            {
                UpdateSDKStatus(SDKStatus.NotInitialized, "AppLovin initialization canceled.");
                LogMessage("AppLovin initialization was canceled.", SDKLogLevel.Warning);
            }
            catch (Exception ex)
            {
                HandleSDKError("AppLovin MAX initialization failed", ex);
            }
            finally
            {
                initTcs = null;
            }
        }

        public void ShowBanner()
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AppLovin Banner: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            string bannerId = BannerAdUnitId;
            if (!isBannerCreated)
            {
                // TopCenter placement keeps the 4-tab Lobby bottom navigation bar unobstructed.
                MaxSdk.CreateBanner(bannerId, new MaxSdkBase.AdViewConfiguration(MaxSdkBase.AdViewPosition.TopCenter));
                isBannerCreated = true;
            }

            MaxSdk.ShowBanner(bannerId);
            IsBannerShowing = true;
            NotifyAdStateChanged();
            LogMessage($"[AppLovin MAX] Showing MAX Top Banner (AdUnit: {bannerId})", SDKLogLevel.Success);
        }

        public void HideBanner()
        {
            if (!isBannerCreated)
            {
                IsBannerShowing = false;
                NotifyAdStateChanged();
                LogMessage("AppLovin Banner is not created.", SDKLogLevel.Info);
                return;
            }

            MaxSdk.HideBanner(BannerAdUnitId);
            IsBannerShowing = false;
            NotifyAdStateChanged();
            LogMessage("[AppLovin MAX] Banner hidden.", SDKLogLevel.Info);
        }

        public void OpenDiagnosticTool()
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot open AppLovin Mediation Debugger: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            LogMessage("[AppLovin MAX] Opening Mediation Debugger...", SDKLogLevel.Info);
            MaxSdk.ShowMediationDebugger();
        }

        public void LoadInterstitial()
        {
            if (!IsInitialized) return;
            hasRequestedInterstitial = true;
            isLoadingInterstitial = true;
            NotifyAdStateChanged();
            string interId = InterstitialAdUnitId;
            LogMessage($"[AppLovin MAX] Loading Interstitial (AdUnit: {interId})...", SDKLogLevel.Info);
            MaxSdk.LoadInterstitial(interId);
        }

        public async UniTask ShowInterstitialAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AppLovin Interstitial: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            string interId = InterstitialAdUnitId;
            if (!IsInterstitialReady)
            {
                LogMessage("AppLovin Interstitial not ready yet. Preloading...", SDKLogLevel.Warning);
                LoadInterstitial();
                return;
            }

            LogMessage($"[AppLovin MAX] Showing MAX Interstitial (AdUnit: {interId})", SDKLogLevel.Info);

            interstitialCloseTcs = new UniTaskCompletionSource();
            try
            {
                if (SoundManager.Instance != null) SoundManager.Instance.SetMusicPausedForAd(true);
                MaxSdk.ShowInterstitial(interId);
                NotifyAdStateChanged();

                using (cancellationToken.Register(() => interstitialCloseTcs?.TrySetCanceled()))
                {
                    await interstitialCloseTcs.Task;
                }

                LogMessage("[AppLovin MAX] Interstitial dismissed.", SDKLogLevel.Info);
            }
            catch (OperationCanceledException)
            {
                LogMessage("AppLovin Interstitial display canceled.", SDKLogLevel.Warning);
            }
            finally
            {
                if (SoundManager.Instance != null) SoundManager.Instance.SetMusicPausedForAd(false);
                interstitialCloseTcs = null;
                if (this != null)
                {
                    LoadInterstitial();
                }
            }
        }

        public void LoadRewarded()
        {
            if (!IsInitialized) return;
            hasRequestedRewarded = true;
            isLoadingRewarded = true;
            NotifyAdStateChanged();
            string rewardedId = RewardedAdUnitId;
            LogMessage($"[AppLovin MAX] Loading RewardedAd (AdUnit: {rewardedId})...", SDKLogLevel.Info);
            MaxSdk.LoadRewardedAd(rewardedId);
        }

        public async UniTask<RewardResult> ShowRewardedAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AppLovin Rewarded: SDK not initialized.", SDKLogLevel.Warning);
                return new RewardResult(false, null, "Gems", 0);
            }

            string rewardedId = RewardedAdUnitId;
            if (!IsRewardedReady)
            {
                LogMessage("AppLovin Rewarded Ad not ready yet. Preloading...", SDKLogLevel.Warning);
                LoadRewarded();
                return new RewardResult(false, null, "Gems", 0);
            }

            LogMessage($"[AppLovin MAX] Showing MAX RewardedAd (AdUnit: {rewardedId})", SDKLogLevel.Info);

            pendingRewardEarned = false;
            pendingRewardType = "Coins";
            pendingRewardAmount = 50;
            rewardedCloseTcs = new UniTaskCompletionSource();

            try
            {
                if (SoundManager.Instance != null) SoundManager.Instance.SetMusicPausedForAd(true);
                MaxSdk.ShowRewardedAd(rewardedId);
                NotifyAdStateChanged();

                using (cancellationToken.Register(() => rewardedCloseTcs?.TrySetCanceled()))
                {
                    await rewardedCloseTcs.Task;
                }

                if (pendingRewardEarned)
                {
                    LogMessage($"[AppLovin MAX] User rewarded! Reward earned: {pendingRewardAmount} {pendingRewardType}", SDKLogLevel.Success);
                    return new RewardResult(true, rewardedId, pendingRewardType, pendingRewardAmount);
                }

                LogMessage("[AppLovin MAX] Rewarded ad closed without completing.", SDKLogLevel.Warning);
                return new RewardResult(false, rewardedId, pendingRewardType, 0);
            }
            catch (OperationCanceledException)
            {
                LogMessage("AppLovin Rewarded ad display canceled.", SDKLogLevel.Warning);
                return new RewardResult(false, null, "Coins", 0);
            }
            finally
            {
                if (SoundManager.Instance != null) SoundManager.Instance.SetMusicPausedForAd(false);
                rewardedCloseTcs = null;
                if (this != null)
                {
                    LoadRewarded();
                }
            }
        }

        private void RegisterMaxCallbacks()
        {
            if (callbacksRegistered) return;
            callbacksRegistered = true;

            MaxSdkCallbacks.OnSdkInitializedEvent += HandleSdkInitialized;

            MaxSdkCallbacks.Banner.OnAdLoadedEvent += HandleBannerLoaded;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += HandleBannerLoadFailed;
            MaxSdkCallbacks.Banner.OnAdClickedEvent += HandleBannerClicked;

            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += HandleInterstitialLoaded;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += HandleInterstitialLoadFailed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += HandleInterstitialDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += HandleInterstitialDisplayFailed;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += HandleInterstitialHidden;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent += HandleInterstitialClicked;

            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += HandleRewardedLoaded;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += HandleRewardedLoadFailed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += HandleRewardedDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += HandleRewardedDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += HandleRewardedReceivedReward;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += HandleRewardedHidden;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += HandleRewardedClicked;
        }

        private void UnregisterMaxCallbacks()
        {
            if (!callbacksRegistered) return;
            callbacksRegistered = false;

            MaxSdkCallbacks.OnSdkInitializedEvent -= HandleSdkInitialized;

            MaxSdkCallbacks.Banner.OnAdLoadedEvent -= HandleBannerLoaded;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent -= HandleBannerLoadFailed;
            MaxSdkCallbacks.Banner.OnAdClickedEvent -= HandleBannerClicked;

            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent -= HandleInterstitialLoaded;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent -= HandleInterstitialLoadFailed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent -= HandleInterstitialDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= HandleInterstitialDisplayFailed;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent -= HandleInterstitialHidden;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent -= HandleInterstitialClicked;

            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent -= HandleRewardedLoaded;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent -= HandleRewardedLoadFailed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= HandleRewardedDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= HandleRewardedDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= HandleRewardedReceivedReward;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= HandleRewardedHidden;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent -= HandleRewardedClicked;
        }

        private void HandleSdkInitialized(MaxSdkBase.SdkConfiguration sdkConfiguration)
        {
            initTcs?.TrySetResult(sdkConfiguration);
        }

        private void HandleBannerLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != BannerAdUnitId) return;
            LogMessage($"[AppLovin MAX] Banner loaded (AdUnit: {adUnitId})", SDKLogLevel.Success);
        }

        private void HandleBannerLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (adUnitId != BannerAdUnitId) return;
            LogMessage($"[AppLovin MAX] Banner failed to load: {errorInfo}", SDKLogLevel.Error);
        }

        private void HandleBannerClicked(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != BannerAdUnitId) return;
            LogMessage("[AppLovin MAX] Banner clicked.", SDKLogLevel.Info);
        }

        private void HandleInterstitialLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != InterstitialAdUnitId) return;
            isLoadingInterstitial = false;
            LogMessage("[AppLovin MAX] Interstitial loaded and ready.", SDKLogLevel.Success);
            NotifyAdStateChanged();
        }

        private void HandleInterstitialLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (adUnitId != InterstitialAdUnitId) return;
            isLoadingInterstitial = false;
            LogMessage($"[AppLovin MAX] Interstitial failed to load: {errorInfo}", SDKLogLevel.Error);
            NotifyAdStateChanged();
        }

        private void HandleInterstitialDisplayed(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != InterstitialAdUnitId) return;
            LogMessage("[AppLovin MAX] Interstitial displayed.", SDKLogLevel.Info);
        }

        private void HandleInterstitialDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != InterstitialAdUnitId) return;
            LogMessage($"[AppLovin MAX] Interstitial failed to display: {errorInfo}", SDKLogLevel.Error);
            interstitialCloseTcs?.TrySetResult();
            NotifyAdStateChanged();
        }

        private void HandleInterstitialHidden(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != InterstitialAdUnitId) return;
            interstitialCloseTcs?.TrySetResult();
            NotifyAdStateChanged();
        }

        private void HandleInterstitialClicked(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != InterstitialAdUnitId) return;
            LogMessage("[AppLovin MAX] Interstitial clicked.", SDKLogLevel.Info);
        }

        private void HandleRewardedLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != RewardedAdUnitId) return;
            isLoadingRewarded = false;
            LogMessage("[AppLovin MAX] RewardedAd loaded and ready.", SDKLogLevel.Success);
            NotifyAdStateChanged();
        }

        private void HandleRewardedLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (adUnitId != RewardedAdUnitId) return;
            isLoadingRewarded = false;
            LogMessage($"[AppLovin MAX] RewardedAd failed to load: {errorInfo}", SDKLogLevel.Error);
            NotifyAdStateChanged();
        }

        private void HandleRewardedDisplayed(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != RewardedAdUnitId) return;
            LogMessage("[AppLovin MAX] RewardedAd displayed.", SDKLogLevel.Info);
        }

        private void HandleRewardedDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != RewardedAdUnitId) return;
            LogMessage($"[AppLovin MAX] RewardedAd failed to display: {errorInfo}", SDKLogLevel.Error);
            rewardedCloseTcs?.TrySetResult();
            NotifyAdStateChanged();
        }

        private void HandleRewardedReceivedReward(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != RewardedAdUnitId) return;
            pendingRewardEarned = true;
            if (!string.IsNullOrEmpty(reward.Label)) pendingRewardType = reward.Label;
            if (reward.Amount > 0) pendingRewardAmount = reward.Amount;
            LogMessage($"[AppLovin MAX] Reward callback received: {pendingRewardAmount} {pendingRewardType}", SDKLogLevel.Success);
        }

        private void HandleRewardedHidden(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != RewardedAdUnitId) return;
            rewardedCloseTcs?.TrySetResult();
            NotifyAdStateChanged();
        }

        private void HandleRewardedClicked(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != RewardedAdUnitId) return;
            LogMessage("[AppLovin MAX] RewardedAd clicked.", SDKLogLevel.Info);
        }
    }
}
