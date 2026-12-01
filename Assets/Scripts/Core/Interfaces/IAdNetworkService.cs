using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace SixteenStudio.SDKIntegration.Core
{
    /// <summary>
    /// Shared abstraction for banner, interstitial, and rewarded ad networks
    /// so Lobby UI panels can control AdMob and AppLovin uniformly.
    /// </summary>
    public interface IAdNetworkService : ISDKService
    {
        event Action OnAdStateChanged;

        string NetworkDisplayName { get; }
        bool IsBannerShowing { get; }
        bool IsInterstitialReady { get; }
        bool IsInterstitialLoading { get; }
        bool IsRewardedReady { get; }
        bool IsRewardedLoading { get; }

        void ShowBanner();
        void HideBanner();
        UniTask ShowInterstitialAsync(CancellationToken cancellationToken = default);
        UniTask<RewardResult> ShowRewardedAsync(CancellationToken cancellationToken = default);
        void OpenDiagnosticTool();
    }
}
