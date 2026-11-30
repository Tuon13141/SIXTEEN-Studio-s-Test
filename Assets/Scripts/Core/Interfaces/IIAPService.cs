using System.Threading;
using Cysharp.Threading.Tasks;

namespace SixteenStudio.SDKIntegration.Core
{
    public interface IIAPService : ISDKService
    {
        UniTask InitializeIAPAsync(CancellationToken cancellationToken = default);
        UniTask<PurchaseResult> BuyProductAsync(string productId, CancellationToken cancellationToken = default);
        UniTask<(bool success, string message)> RestorePurchaseAsync(CancellationToken cancellationToken = default);
        bool IsProductPurchased(string productId);
    }
}
