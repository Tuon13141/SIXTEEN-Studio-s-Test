using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SixteenStudio.SDKIntegration.Lobby
{
    public enum AdNetworkKind
    {
        AdMob = 0,
        AppLovin = 1
    }

    /// <summary>
    /// Reusable controller shared by both AdMob and AppLovin Lobby tabs (UIHome layout).
    /// Handles combined Show/Hide Banner toggle, Interstitial, Rewarded, and diagnostics.
    /// </summary>
    public class LobbyAdNetworkPanel : MonoBehaviour
    {
        [SerializeField] private AdNetworkKind _networkKind = AdNetworkKind.AdMob;

        [Header("Buttons")]
        [SerializeField] private Button _toggleBannerButton;
        [SerializeField] private TMP_Text _toggleBannerLabel;
        [SerializeField] private Button _showInterstitialButton;
        [SerializeField] private Button _showRewardedButton;
        [SerializeField] private Button _diagnosticButton;

        [Header("Status Badges")]
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private TMP_Text _interstitialStateText;
        [SerializeField] private TMP_Text _rewardedStateText;

        private IAdNetworkService subscribedNetwork;

        private void Start()
        {
            BindButton(_toggleBannerButton, OnClickToggleBanner);
            BindButton(_showInterstitialButton, OnClickShowInterstitial);
            BindButton(_showRewardedButton, OnClickShowRewarded);
            BindButton(_diagnosticButton, OnClickDiagnostic);
            SubscribeEvents();
            RefreshUI();
        }

        private void OnEnable()
        {
            SubscribeEvents();
            RefreshUI();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        private IAdNetworkService ResolveNetwork()
        {
            if (LobbySDKCoordinator.Instance == null) return null;
            return LobbySDKCoordinator.Instance.GetAdNetwork(_networkKind == AdNetworkKind.AppLovin);
        }

        private void OnClickToggleBanner()
        {
            IAdNetworkService network = ResolveNetwork();
            if (LobbySDKCoordinator.Instance != null && network != null)
            {
                LobbySDKCoordinator.Instance.ToggleBanner(network);
            }
            RefreshUI();
        }

        private void OnClickShowInterstitial()
        {
            IAdNetworkService network = ResolveNetwork();
            if (LobbySDKCoordinator.Instance != null && network != null)
            {
                LobbySDKCoordinator.Instance.ShowInterstitialAsync(network).Forget();
            }
            RefreshUI();
        }

        private void OnClickShowRewarded()
        {
            IAdNetworkService network = ResolveNetwork();
            if (LobbySDKCoordinator.Instance != null && network != null)
            {
                LobbySDKCoordinator.Instance.ShowRewardedAsync(network).Forget();
            }
            RefreshUI();
        }

        private void OnClickDiagnostic()
        {
            IAdNetworkService network = ResolveNetwork();
            if (LobbySDKCoordinator.Instance != null && network != null)
            {
                LobbySDKCoordinator.Instance.OpenDiagnosticTool(network);
            }
        }

        private void SubscribeEvents()
        {
            UserDataService.NoAdsPurchasedChanged -= OnNoAdsChanged;
            UserDataService.NoAdsPurchasedChanged += OnNoAdsChanged;

            IAdNetworkService network = ResolveNetwork();
            if (network != null && !ReferenceEquals(subscribedNetwork, network))
            {
                UnsubscribeNetwork();
                subscribedNetwork = network;
                subscribedNetwork.OnStatusChanged += OnNetworkStatusChanged;
                subscribedNetwork.OnAdStateChanged += RefreshUI;
            }
        }

        private void UnsubscribeEvents()
        {
            UserDataService.NoAdsPurchasedChanged -= OnNoAdsChanged;
            UnsubscribeNetwork();
        }

        private void UnsubscribeNetwork()
        {
            if (subscribedNetwork != null)
            {
                subscribedNetwork.OnStatusChanged -= OnNetworkStatusChanged;
                subscribedNetwork.OnAdStateChanged -= RefreshUI;
                subscribedNetwork = null;
            }
        }

        private void OnNetworkStatusChanged(SDKType _, SDKStatus __) => RefreshUI();
        private void OnNoAdsChanged(bool _) => RefreshUI();

        private void RefreshUI()
        {
            IAdNetworkService network = ResolveNetwork();
            string title = _networkKind == AdNetworkKind.AdMob ? "Google AdMob" : "AppLovin MAX";

            if (network == null)
            {
                if (_statusText != null) _statusText.text = $"{title}: Service missing";
                return;
            }

            if (_toggleBannerLabel != null)
            {
                _toggleBannerLabel.text = network.IsBannerShowing ? "HIDE BANNER" : "SHOW BANNER";
            }

            if (_interstitialStateText != null)
            {
                _interstitialStateText.text = FormatAdState("Interstitial", network.IsInitialized, network.IsInterstitialReady, network.IsInterstitialLoading);
            }

            if (_rewardedStateText != null)
            {
                _rewardedStateText.text = FormatAdState("Rewarded", network.IsInitialized, network.IsRewardedReady, network.IsRewardedLoading);
            }

            if (_statusText != null)
            {
                string bannerLabel = network.IsBannerShowing ? "Banner ON (Top)" : "Banner OFF";
                string noAdsNote = UserDataService.Data.lobby.noAdsPurchased ? " | NoAds Active" : string.Empty;
                _statusText.text = $"{title}: {network.Status} | {bannerLabel}{noAdsNote}";
            }
        }

        private static string FormatAdState(string adType, bool sdkReady, bool adReady, bool loading)
        {
            if (!sdkReady) return $"{adType}: Waiting SDK";
            if (adReady) return $"{adType}: Ready";
            return loading ? $"{adType}: Loading..." : $"{adType}: Reloading";
        }

        private static void BindButton(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveListener(action);
            btn.onClick.AddListener(action);
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }
    }
}
