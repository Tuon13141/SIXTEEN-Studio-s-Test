using System.Threading;
using Cysharp.Threading.Tasks;

namespace SixteenStudio.SDKIntegration.Core
{
    public interface IAdMobService : ISDKService
    {
        UniTask InitializeAdMobAsync(CancellationToken cancellationToken = default);
        void ShowBanner();
        void HideBanner();
        UniTask ShowInterstitialAsync(CancellationToken cancellationToken = default);
        UniTask<RewardResult> ShowRewardedAsync(CancellationToken cancellationToken = default);
        bool IsBannerShowing { get; }
        bool IsInterstitialReady { get; }
        bool IsRewardedReady { get; }
    }
}
