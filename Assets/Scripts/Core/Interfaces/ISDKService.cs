using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace SixteenStudio.SDKIntegration.Core
{
    public interface ISDKService
    {
        SDKType Type { get; }
        SDKStatus Status { get; }
        bool IsInitialized { get; }

        event Action<SDKType, SDKStatus> OnStatusChanged;
        event Action<LogEntry> OnLogEmitted;
        event Action<SDKType, string> OnErrorOccurred;

        UniTask InitializeAsync(CancellationToken cancellationToken = default);
        void Initialize();
    }
}
