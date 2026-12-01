using System.Threading;
using Cysharp.Threading.Tasks;

namespace SixteenStudio.SDKIntegration.Core
{
    public interface IAppLovinService : IAdNetworkService
    {
        UniTask InitializeAppLovinAsync(CancellationToken cancellationToken = default);
    }
}
