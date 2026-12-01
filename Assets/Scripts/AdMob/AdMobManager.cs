using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GoogleMobileAds.Api;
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

        public string NetworkDisplayName => "Google AdMob";
        public event Action OnAdStateChanged;

        public bool IsBannerShowing { get; private set; }
        public bool IsInterstitialReady => interstitialAd != null && interstitialAd.CanShowAd();
        public bool IsInterstitialLoading => isLoadingInterstitial;
        public bool IsRewardedReady => rewardedAd != null && rewardedAd.CanShowAd();
        public bool IsRewardedLoading => isLoadingRewarded;

        private BannerView bannerView;
        private InterstitialAd interstitialAd;
        private RewardedAd rewardedAd;

        private bool isLoadingInterstitial;
        private bool isLoadingRewarded;

        private string BannerAdUnitId => config != null ? config.AdMobBannerId : "ca-app-pub-3940256099942544/6300978111";
        private string InterstitialAdUnitId => config != null ? config.AdMobInterstitialId : "ca-app-pub-3940256099942544/1033173712";
        private string RewardedAdUnitId => config != null ? config.AdMobRewardedId : "ca-app-pub-3940256099942544/5224354917";

        protected override void OnDestroy()
        {
            DestroyBanner();
            DestroyInterstitial();
            DestroyRewarded();
            OnAdStateChanged = null;
            base.OnDestroy();
        }

        private void NotifyAdStateChanged()
        {
            OnAdStateChanged?.Invoke();
        }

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

            UpdateSDKStatus(SDKStatus.Initializing, "Initializing Google Mobile Ads SDK...");

            try
            {
                MobileAds.RaiseAdEventsOnUnityMainThread = true;

                var initTcs = new UniTaskCompletionSource<InitializationStatus>();
                MobileAds.Initialize(status => initTcs.TrySetResult(status));

                using (cancellationToken.Register(() => initTcs.TrySetCanceled()))
                {
                    await initTcs.Task;
                }

                await UniTask.SwitchToMainThread(cancellationToken);

                string appId = config != null ? config.AdMobAppId : "ca-app-pub-3940256099942544~3347511713";
                UpdateSDKStatus(SDKStatus.Initialized, $"AdMob SDK Initialized (AppId: {appId})");
                LogMessage("[AdMob] Google Mobile Ads SDK ready. Preloading Interstitial & Rewarded ads...", SDKLogLevel.Success);

                LoadInterstitial();
                LoadRewarded();
            }
            catch (OperationCanceledException)
            {
                UpdateSDKStatus(SDKStatus.NotInitialized, "AdMob initialization canceled.");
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

            if (bannerView != null)
            {
                bannerView.Show();
                IsBannerShowing = true;
                NotifyAdStateChanged();
                LogMessage($"[AdMob] Showing existing BannerView (AdUnit: {BannerAdUnitId})", SDKLogLevel.Success);
                return;
            }

            string bannerId = BannerAdUnitId;
            // Top placement keeps the 4-tab Lobby bottom navigation bar unobstructed.
            bannerView = new BannerView(bannerId, AdSize.Banner, AdPosition.Top);

            bannerView.OnBannerAdLoaded += () =>
            {
                LogMessage($"[AdMob] BannerView loaded (AdUnit: {bannerId})", SDKLogLevel.Success);
                NotifyAdStateChanged();
            };
            bannerView.OnBannerAdLoadFailed += error =>
            {
                string msg = error != null ? error.GetMessage() : "Unknown error";
                LogMessage($"[AdMob] BannerView failed to load: {msg}", SDKLogLevel.Error);
                NotifyAdStateChanged();
            };
            bannerView.OnAdClicked += () =>
            {
                LogMessage("[AdMob] BannerView clicked.", SDKLogLevel.Info);
            };

            bannerView.LoadAd(new AdRequest());
            IsBannerShowing = true;
            NotifyAdStateChanged();
            LogMessage($"[AdMob] Requested Google Mobile Ads Top Banner (AdUnit: {bannerId})", SDKLogLevel.Info);
        }

        public void HideBanner()
        {
            if (bannerView == null)
            {
                IsBannerShowing = false;
                NotifyAdStateChanged();
                LogMessage("AdMob Banner is not created.", SDKLogLevel.Info);
                return;
            }

            bannerView.Hide();
            IsBannerShowing = false;
            NotifyAdStateChanged();
            LogMessage("[AdMob] BannerView hidden.", SDKLogLevel.Info);
        }

        public void OpenDiagnosticTool()
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot open AdMob Ad Inspector: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            LogMessage("[AdMob] Opening Ad Inspector...", SDKLogLevel.Info);
            MobileAds.OpenAdInspector(error =>
            {
                if (error != null)
                {
                    LogMessage($"[AdMob] Ad Inspector closed/error: {error.GetMessage()}", SDKLogLevel.Warning);
                }
                else
                {
                    LogMessage("[AdMob] Ad Inspector closed cleanly.", SDKLogLevel.Info);
                }
            });
        }

        public void LoadInterstitial()
        {
            if (!IsInitialized || isLoadingInterstitial) return;

            isLoadingInterstitial = true;
            DestroyInterstitial();
            NotifyAdStateChanged();

            string interId = InterstitialAdUnitId;
            LogMessage($"[AdMob] Loading InterstitialAd (AdUnit: {interId})...", SDKLogLevel.Info);

            InterstitialAd.Load(interId, new AdRequest(), (ad, error) =>
            {
                isLoadingInterstitial = false;
                if (this == null)
                {
                    if (ad != null) ad.Destroy();
                    return;
                }

                if (error != null || ad == null)
                {
                    string msg = error != null ? error.GetMessage() : "Null InterstitialAd";
                    LogMessage($"[AdMob] InterstitialAd failed to load: {msg}", SDKLogLevel.Error);
                    NotifyAdStateChanged();
                    return;
                }

                interstitialAd = ad;
                LogMessage("[AdMob] InterstitialAd loaded and ready.", SDKLogLevel.Success);
                NotifyAdStateChanged();
            });
        }

        public async UniTask ShowInterstitialAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AdMob Interstitial: SDK not initialized.", SDKLogLevel.Warning);
                return;
            }

            if (interstitialAd == null || !interstitialAd.CanShowAd())
            {
                LogMessage("AdMob Interstitial not ready yet. Requesting load...", SDKLogLevel.Warning);
                LoadInterstitial();
                return;
            }

            string interId = InterstitialAdUnitId;
            LogMessage($"[AdMob] Showing Google Mobile Ads InterstitialAd (AdUnit: {interId})", SDKLogLevel.Info);

            var adRef = interstitialAd;
            var closedTcs = new UniTaskCompletionSource();

            void HandleOpened()
            {
                LogMessage("[AdMob] InterstitialAd full screen opened.", SDKLogLevel.Info);
            }

            void HandleClosed()
            {
                closedTcs.TrySetResult();
            }

            void HandleFailed(AdError error)
            {
                string msg = error != null ? error.GetMessage() : "Unknown display error";
                LogMessage($"[AdMob] InterstitialAd failed to show: {msg}", SDKLogLevel.Error);
                closedTcs.TrySetResult();
            }

            void HandleClicked()
            {
                LogMessage("[AdMob] InterstitialAd clicked.", SDKLogLevel.Info);
            }

            adRef.OnAdFullScreenContentOpened += HandleOpened;
            adRef.OnAdFullScreenContentClosed += HandleClosed;
            adRef.OnAdFullScreenContentFailed += HandleFailed;
            adRef.OnAdClicked += HandleClicked;

            try
            {
                if (SoundManager.Instance != null) SoundManager.Instance.SetMusicPausedForAd(true);
                adRef.Show();
                NotifyAdStateChanged();

                using (cancellationToken.Register(() => closedTcs.TrySetCanceled()))
                {
                    await closedTcs.Task;
                }

                LogMessage("[AdMob] InterstitialAd closed.", SDKLogLevel.Info);
            }
            catch (OperationCanceledException)
            {
                LogMessage("Interstitial display canceled.", SDKLogLevel.Warning);
            }
            finally
            {
                if (SoundManager.Instance != null) SoundManager.Instance.SetMusicPausedForAd(false);
                adRef.OnAdFullScreenContentOpened -= HandleOpened;
                adRef.OnAdFullScreenContentClosed -= HandleClosed;
                adRef.OnAdFullScreenContentFailed -= HandleFailed;
                adRef.OnAdClicked -= HandleClicked;

                if (interstitialAd == adRef)
                {
                    DestroyInterstitial();
                }

                if (this != null)
                {
                    LoadInterstitial();
                }
            }
        }

        public void LoadRewarded()
        {
            if (!IsInitialized || isLoadingRewarded) return;

            isLoadingRewarded = true;
            DestroyRewarded();
            NotifyAdStateChanged();

            string rewardedId = RewardedAdUnitId;
            LogMessage($"[AdMob] Loading RewardedAd (AdUnit: {rewardedId})...", SDKLogLevel.Info);

            RewardedAd.Load(rewardedId, new AdRequest(), (ad, error) =>
            {
                isLoadingRewarded = false;
                if (this == null)
                {
                    if (ad != null) ad.Destroy();
                    return;
                }

                if (error != null || ad == null)
                {
                    string msg = error != null ? error.GetMessage() : "Null RewardedAd";
                    LogMessage($"[AdMob] RewardedAd failed to load: {msg}", SDKLogLevel.Error);
                    NotifyAdStateChanged();
                    return;
                }

                rewardedAd = ad;
                LogMessage("[AdMob] RewardedAd loaded and ready.", SDKLogLevel.Success);
                NotifyAdStateChanged();
            });
        }

        public async UniTask<RewardResult> ShowRewardedAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot show AdMob Rewarded: SDK not initialized.", SDKLogLevel.Warning);
                return new RewardResult(false, null, "Coins", 0);
            }

            if (rewardedAd == null || !rewardedAd.CanShowAd())
            {
                LogMessage("AdMob RewardedAd not ready yet. Preloading...", SDKLogLevel.Warning);
                LoadRewarded();
                return new RewardResult(false, null, "Coins", 0);
            }

            string rewardedId = RewardedAdUnitId;
            LogMessage($"[AdMob] Showing Google Mobile Ads RewardedAd (AdUnit: {rewardedId})", SDKLogLevel.Info);

            var adRef = rewardedAd;
            var closedTcs = new UniTaskCompletionSource();
            bool earnedReward = false;
            string rewardType = "Coins";
            int rewardAmount = 50;

            void HandleOpened()
            {
                LogMessage("[AdMob] RewardedAd full screen opened.", SDKLogLevel.Info);
            }

            void HandleClosed()
            {
                closedTcs.TrySetResult();
            }

            void HandleFailed(AdError error)
            {
                string msg = error != null ? error.GetMessage() : "Unknown display error";
                LogMessage($"[AdMob] RewardedAd failed to show: {msg}", SDKLogLevel.Error);
                closedTcs.TrySetResult();
            }

            void HandleClicked()
            {
                LogMessage("[AdMob] RewardedAd clicked.", SDKLogLevel.Info);
            }

            adRef.OnAdFullScreenContentOpened += HandleOpened;
            adRef.OnAdFullScreenContentClosed += HandleClosed;
            adRef.OnAdFullScreenContentFailed += HandleFailed;
            adRef.OnAdClicked += HandleClicked;

            try
            {
                if (SoundManager.Instance != null) SoundManager.Instance.SetMusicPausedForAd(true);
                adRef.Show(reward =>
                {
                    earnedReward = true;
                    if (reward != null)
                    {
                        if (!string.IsNullOrEmpty(reward.Type)) rewardType = reward.Type;
                        if (reward.Amount > 0) rewardAmount = (int)reward.Amount;
                    }
                    LogMessage($"[AdMob] Reward callback received: {rewardAmount} {rewardType}", SDKLogLevel.Success);
                });
                NotifyAdStateChanged();

                using (cancellationToken.Register(() => closedTcs.TrySetCanceled()))
                {
                    await closedTcs.Task;
                }

                if (earnedReward)
                {
                    LogMessage($"[AdMob] User completed rewarded ad! Reward earned: {rewardAmount} {rewardType}", SDKLogLevel.Success);
                    return new RewardResult(true, rewardedId, rewardType, rewardAmount);
                }

                LogMessage("[AdMob] Rewarded ad closed without completing reward.", SDKLogLevel.Warning);
                return new RewardResult(false, rewardedId, rewardType, 0);
            }
            catch (OperationCanceledException)
            {
                LogMessage("Rewarded ad display canceled.", SDKLogLevel.Warning);
                return new RewardResult(false, null, "Coins", 0);
            }
            finally
            {
                if (SoundManager.Instance != null) SoundManager.Instance.SetMusicPausedForAd(false);
                adRef.OnAdFullScreenContentOpened -= HandleOpened;
                adRef.OnAdFullScreenContentClosed -= HandleClosed;
                adRef.OnAdFullScreenContentFailed -= HandleFailed;
                adRef.OnAdClicked -= HandleClicked;

                if (rewardedAd == adRef)
                {
                    DestroyRewarded();
                }

                if (this != null)
                {
                    LoadRewarded();
                }
            }
        }

        private void DestroyBanner()
        {
            if (bannerView != null)
            {
                bannerView.Destroy();
                bannerView = null;
            }
            IsBannerShowing = false;
        }

        private void DestroyInterstitial()
        {
            if (interstitialAd != null)
            {
                interstitialAd.Destroy();
                interstitialAd = null;
            }
        }

        private void DestroyRewarded()
        {
            if (rewardedAd != null)
            {
                rewardedAd.Destroy();
                rewardedAd = null;
            }
        }
    }
}
