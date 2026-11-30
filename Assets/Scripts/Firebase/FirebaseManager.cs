using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.ScriptableObjects;

namespace SixteenStudio.SDKIntegration.Firebase
{
    [DisallowMultipleComponent]
    public class FirebaseManager : SDKManagerBase, IFirebaseService
    {
        [SerializeField] private SDKConfig config;

        public override SDKType Type => SDKType.Firebase;

        public override UniTask InitializeAsync(CancellationToken cancellationToken = default)
        {
            return InitializeFirebaseAsync(cancellationToken);
        }

        public async UniTask InitializeFirebaseAsync(CancellationToken cancellationToken = default)
        {
            if (Status == SDKStatus.Initializing || Status == SDKStatus.Initialized)
            {
                LogMessage("Firebase initialization already requested or completed.", SDKLogLevel.Warning);
                return;
            }

            UpdateSDKStatus(SDKStatus.Initializing, "Checking dependencies & initializing Firebase App (UniTask)...");

            try
            {
                // In production: await FirebaseApp.CheckAndFixDependenciesAsync().AsUniTask();
                await UniTask.Delay(1000, cancellationToken: cancellationToken);

                bool success = true; // Simulating successful dependency check

                if (success)
                {
                    UpdateSDKStatus(SDKStatus.Initialized, "Firebase App & Analytics successfully initialized.");
                    LogMessage("Firebase Sandbox/Editor mode active. Ready to log analytics events.", SDKLogLevel.Success);
                }
                else
                {
                    HandleSDKError("Firebase dependency resolution failed.");
                }
            }
            catch (OperationCanceledException)
            {
                LogMessage("Firebase initialization was canceled.", SDKLogLevel.Warning);
            }
            catch (Exception ex)
            {
                HandleSDKError("Firebase initialization encountered an exception", ex);
            }
        }

        public void LogEvent(string eventName)
        {
            if (!IsInitialized)
            {
                LogMessage($"Cannot log event '{eventName}'. Firebase is not initialized.", SDKLogLevel.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(eventName))
            {
                LogMessage("Event name cannot be null or empty.", SDKLogLevel.Error);
                return;
            }

            LogMessage($"[Analytics] Logged Event: '{eventName}'", SDKLogLevel.Info);
        }

        public void LogEvent(string eventName, IDictionary<string, object> parameters)
        {
            if (!IsInitialized)
            {
                LogMessage($"Cannot log event '{eventName}'. Firebase is not initialized.", SDKLogLevel.Warning);
                return;
            }

            string paramSummary = parameters != null ? $"({parameters.Count} params)" : "()";
            LogMessage($"[Analytics] Logged Event: '{eventName}' with parameters {paramSummary}", SDKLogLevel.Info);
        }

        public void SetUserProperty(string propertyName, string propertyValue)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot set user property. Firebase is not initialized.", SDKLogLevel.Warning);
                return;
            }

            LogMessage($"[Analytics] User Property set: '{propertyName}' = '{propertyValue}'", SDKLogLevel.Info);
        }

        public void SetUserId(string userId)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot set User ID. Firebase is not initialized.", SDKLogLevel.Warning);
                return;
            }

            LogMessage($"[Analytics] User ID set to: '{userId}'", SDKLogLevel.Info);
        }
    }
}
