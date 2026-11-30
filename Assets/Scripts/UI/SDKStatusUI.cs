using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SixteenStudio.SDKIntegration.Core;

namespace SixteenStudio.SDKIntegration.UI
{
    public class SDKStatusUI : MonoBehaviour
    {
        [Header("Firebase Status UI")]
        [SerializeField] private TextMeshProUGUI firebaseStatusText;
        [SerializeField] private Image firebaseStatusIndicator;

        [Header("IAP Status UI")]
        [SerializeField] private TextMeshProUGUI iapStatusText;
        [SerializeField] private Image iapStatusIndicator;

        [Header("AdMob Status UI")]
        [SerializeField] private TextMeshProUGUI adMobStatusText;
        [SerializeField] private Image adMobStatusIndicator;

        [Header("AppLovin Status UI")]
        [SerializeField] private TextMeshProUGUI appLovinStatusText;
        [SerializeField] private Image appLovinStatusIndicator;

        [Header("Status Colors")]
        [SerializeField] private Color colorNotInitialized = new Color(0.6f, 0.6f, 0.6f, 1f);
        [SerializeField] private Color colorInitializing = new Color(1f, 0.75f, 0.1f, 1f);
        [SerializeField] private Color colorInitialized = new Color(0.2f, 0.8f, 0.3f, 1f);
        [SerializeField] private Color colorFailed = new Color(0.9f, 0.2f, 0.2f, 1f);

        public void BindService(ISDKService service)
        {
            if (service == null) return;

            service.OnStatusChanged += HandleStatusChanged;
            UpdateDisplay(service.Type, service.Status);
        }

        public void UnbindService(ISDKService service)
        {
            if (service == null) return;

            service.OnStatusChanged -= HandleStatusChanged;
        }

        private void HandleStatusChanged(SDKType type, SDKStatus status)
        {
            UpdateDisplay(type, status);
        }

        public void UpdateDisplay(SDKType type, SDKStatus status)
        {
            TextMeshProUGUI targetText = null;
            Image targetIndicator = null;

            switch (type)
            {
                case SDKType.Firebase:
                    targetText = firebaseStatusText;
                    targetIndicator = firebaseStatusIndicator;
                    break;
                case SDKType.InAppPurchase:
                    targetText = iapStatusText;
                    targetIndicator = iapStatusIndicator;
                    break;
                case SDKType.GoogleAdMob:
                    targetText = adMobStatusText;
                    targetIndicator = adMobStatusIndicator;
                    break;
                case SDKType.AppLovinMax:
                    targetText = appLovinStatusText;
                    targetIndicator = appLovinStatusIndicator;
                    break;
            }

            Color statusColor = GetStatusColor(status);
            string statusName = GetStatusString(status);

            if (targetText != null)
            {
                targetText.text = statusName;
                targetText.color = statusColor;
            }

            if (targetIndicator != null)
            {
                targetIndicator.color = statusColor;
            }
        }

        private Color GetStatusColor(SDKStatus status)
        {
            switch (status)
            {
                case SDKStatus.Initializing:
                    return colorInitializing;
                case SDKStatus.Initialized:
                    return colorInitialized;
                case SDKStatus.Failed:
                    return colorFailed;
                default:
                    return colorNotInitialized;
            }
        }

        private string GetStatusString(SDKStatus status)
        {
            switch (status)
            {
                case SDKStatus.Initializing:
                    return "Initializing...";
                case SDKStatus.Initialized:
                    return "Initialized";
                case SDKStatus.Failed:
                    return "Failed";
                default:
                    return "Not Initialized";
            }
        }
    }
}
