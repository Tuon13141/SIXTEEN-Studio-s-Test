using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.Core
{
    public abstract class SDKManagerBase : MonoBehaviour, ISDKService
    {
        public abstract SDKType Type { get; }

        public SDKStatus Status { get; protected set; } = SDKStatus.NotInitialized;

        public bool IsInitialized => Status == SDKStatus.Initialized;

        public event Action<SDKType, SDKStatus> OnStatusChanged;
        public event Action<LogEntry> OnLogEmitted;
        public event Action<SDKType, string> OnErrorOccurred;

        public abstract UniTask InitializeAsync(CancellationToken cancellationToken = default);

        public virtual void Initialize()
        {
            InitializeAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }

        protected virtual void UpdateSDKStatus(SDKStatus newStatus, string details = null)
        {
            if (Status == newStatus && string.IsNullOrEmpty(details))
            {
                return;
            }

            Status = newStatus;

            string statusMsg = string.IsNullOrEmpty(details) 
                ? $"Status changed to {newStatus}" 
                : $"Status changed to {newStatus}: {details}";

            SDKLogLevel level = (newStatus == SDKStatus.Failed) 
                ? SDKLogLevel.Error 
                : (newStatus == SDKStatus.Initialized ? SDKLogLevel.Success : SDKLogLevel.Info);

            LogMessage(statusMsg, level);
            OnStatusChanged?.Invoke(Type, newStatus);
        }

        protected virtual void LogMessage(string message, SDKLogLevel level = SDKLogLevel.Info)
        {
            var entry = new LogEntry(Type, message, level);

            // Forward to centralized DebugLogger
            DebugLogger.Log(entry);

            OnLogEmitted?.Invoke(entry);
        }

        protected virtual void HandleSDKError(string errorMessage, Exception ex = null)
        {
            string fullMessage = (ex != null) ? $"{errorMessage} | Exception: {ex.Message}" : errorMessage;

            UpdateSDKStatus(SDKStatus.Failed, fullMessage);
            OnErrorOccurred?.Invoke(Type, fullMessage);
        }

        protected virtual void OnDestroy()
        {
            OnStatusChanged = null;
            OnLogEmitted = null;
            OnErrorOccurred = null;
        }
    }
}
