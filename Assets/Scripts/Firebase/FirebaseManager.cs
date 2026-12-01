using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.ScriptableObjects;
using UnityEngine;
using FirebaseAnalyticsSdk = global::Firebase.Analytics.FirebaseAnalytics;
using FirebaseAppSdk = global::Firebase.FirebaseApp;
using FirebaseDependencyStatus = global::Firebase.DependencyStatus;
using FirebaseParameter = global::Firebase.Analytics.Parameter;

namespace SixteenStudio.SDKIntegration.Firebase
{
    [DisallowMultipleComponent]
    public class FirebaseManager : SDKManagerBase, IFirebaseService
    {
        [SerializeField] private SDKConfig config;

        public override SDKType Type => SDKType.Firebase;

        private FirebaseAppSdk firebaseApp;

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

            UpdateSDKStatus(SDKStatus.Initializing, "Checking Google Play dependencies & initializing Firebase App...");

            try
            {
                FirebaseDependencyStatus status = await FirebaseAppSdk.CheckAndFixDependenciesAsync().AsUniTask();
                await UniTask.SwitchToMainThread(cancellationToken);

                if (status == FirebaseDependencyStatus.Available)
                {
                    firebaseApp = FirebaseAppSdk.DefaultInstance;
                    bool analyticsEnabled = config == null || config.EnableAnalytics;
                    FirebaseAnalyticsSdk.SetAnalyticsCollectionEnabled(analyticsEnabled);

                    UpdateSDKStatus(SDKStatus.Initialized, $"Firebase App '{firebaseApp.Name}' & Analytics initialized.");
                    LogMessage($"[Firebase] SDK ready (AnalyticsEnabled={analyticsEnabled}).", SDKLogLevel.Success);
                }
                else
                {
                    HandleSDKError($"Could not resolve all Firebase dependencies: {status}");
                }
            }
            catch (OperationCanceledException)
            {
                UpdateSDKStatus(SDKStatus.NotInitialized, "Firebase initialization was canceled.");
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

            FirebaseAnalyticsSdk.LogEvent(eventName);
            LogMessage($"[Firebase Analytics] Event: '{eventName}'", SDKLogLevel.Success);
        }

        public void LogEvent(string eventName, IDictionary<string, object> parameters)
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

            if (parameters == null || parameters.Count == 0)
            {
                FirebaseAnalyticsSdk.LogEvent(eventName);
                LogMessage($"[Firebase Analytics] Event: '{eventName}' ()", SDKLogLevel.Success);
                return;
            }

            var sdkParams = new FirebaseParameter[parameters.Count];
            var summary = new StringBuilder();
            int index = 0;

            foreach (KeyValuePair<string, object> kvp in parameters)
            {
                sdkParams[index] = CreateParameter(kvp.Key, kvp.Value);
                if (index > 0) summary.Append(", ");
                summary.Append(kvp.Key).Append('=').Append(kvp.Value);
                index++;
            }

            FirebaseAnalyticsSdk.LogEvent(eventName, sdkParams);
            LogMessage($"[Firebase Analytics] Event: '{eventName}' ({summary})", SDKLogLevel.Success);
        }

        public void SetUserProperty(string propertyName, string propertyValue)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot set user property. Firebase is not initialized.", SDKLogLevel.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(propertyName))
            {
                LogMessage("Property name cannot be null or empty.", SDKLogLevel.Error);
                return;
            }

            FirebaseAnalyticsSdk.SetUserProperty(propertyName, propertyValue ?? string.Empty);
            LogMessage($"[Firebase Analytics] User Property: '{propertyName}' = '{propertyValue}'", SDKLogLevel.Success);
        }

        public void SetUserId(string userId)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot set User ID. Firebase is not initialized.", SDKLogLevel.Warning);
                return;
            }

            FirebaseAnalyticsSdk.SetUserId(userId ?? string.Empty);
            LogMessage($"[Firebase Analytics] User ID set to: '{userId}'", SDKLogLevel.Success);
        }

        private static FirebaseParameter CreateParameter(string key, object value)
        {
            if (value == null) return new FirebaseParameter(key, string.Empty);

            switch (value)
            {
                case int intVal:
                    return new FirebaseParameter(key, (long)intVal);
                case long longVal:
                    return new FirebaseParameter(key, longVal);
                case short shortVal:
                    return new FirebaseParameter(key, (long)shortVal);
                case byte byteVal:
                    return new FirebaseParameter(key, (long)byteVal);
                case bool boolVal:
                    return new FirebaseParameter(key, boolVal ? 1L : 0L);
                case float floatVal:
                    return new FirebaseParameter(key, (double)floatVal);
                case double doubleVal:
                    return new FirebaseParameter(key, doubleVal);
                case decimal decimalVal:
                    return new FirebaseParameter(key, (double)decimalVal);
                default:
                    return new FirebaseParameter(key, value.ToString());
            }
        }
    }
}
