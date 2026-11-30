using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace SixteenStudio.SDKIntegration.Core
{
    public interface IFirebaseService : ISDKService
    {
        UniTask InitializeFirebaseAsync(CancellationToken cancellationToken = default);
        void LogEvent(string eventName);
        void LogEvent(string eventName, IDictionary<string, object> parameters);
        void SetUserProperty(string propertyName, string propertyValue);
        void SetUserId(string userId);
    }
}
