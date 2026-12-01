using System.Threading;
using Cysharp.Threading.Tasks;

namespace SixteenStudio.SDKIntegration.Core
{
    public interface IAdMobService : IAdNetworkService
    {
        UniTask InitializeAdMobAsync(CancellationToken cancellationToken = default);
    }
}
