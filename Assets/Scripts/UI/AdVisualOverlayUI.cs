using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SixteenStudio.SDKIntegration.Core;

namespace SixteenStudio.SDKIntegration.UI
{
    [DisallowMultipleComponent]
    public class AdVisualOverlayUI : MonoBehaviour
    {
        public static AdVisualOverlayUI Instance { get; private set; }

        [Header("Banner Ad Elements")]
        [SerializeField] private GameObject bannerRoot;
        [SerializeField] private Image bannerAccentBar;
        [SerializeField] private TextMeshProUGUI bannerNetworkBadge;
        [SerializeField] private TextMeshProUGUI bannerTitleText;
        [SerializeField] private TextMeshProUGUI bannerSubtitleText;
        [SerializeField] private Button bannerActionButton;
        [SerializeField] private Button bannerCloseButton;

        [Header("Interstitial Ad Elements")]
        [SerializeField] private GameObject interstitialRoot;
        [SerializeField] private TextMeshProUGUI interstitialNetworkBadge;
        [SerializeField] private TextMeshProUGUI interstitialTimerText;
        [SerializeField] private Button interstitialCloseButton;
        [SerializeField] private TextMeshProUGUI interstitialCloseButtonText;
        [SerializeField] private Button interstitialCtaButton;

        [Header("Rewarded Ad Elements")]
        [SerializeField] private GameObject rewardedRoot;
        [SerializeField] private TextMeshProUGUI rewardedNetworkBadge;
        [SerializeField] private TextMeshProUGUI rewardedRewardTitle;
        [SerializeField] private TextMeshProUGUI rewardedTimerText;
        [SerializeField] private Image rewardedProgressBarFill;
        [SerializeField] private Button rewardedClaimButton;
        [SerializeField] private TextMeshProUGUI rewardedClaimButtonText;
        [SerializeField] private Button rewardedEarlyCloseButton;
        [SerializeField] private GameObject rewardedQuitConfirmDialog;
        [SerializeField] private Button rewardedQuitConfirmYes;
        [SerializeField] private Button rewardedQuitConfirmNo;

        [Header("IAP Sandbox Modal Elements")]
        [SerializeField] private GameObject purchaseRoot;
        [SerializeField] private TextMeshProUGUI purchaseTitleText;
        [SerializeField] private TextMeshProUGUI purchasePriceText;
        [SerializeField] private TextMeshProUGUI purchaseDescText;
        [SerializeField] private TextMeshProUGUI purchaseStatusText;
        [SerializeField] private Button purchaseConfirmButton;
        [SerializeField] private Button purchaseCancelButton;

        private Action onBannerActionClicked;
        private Action onBannerCloseRequested;

        public bool IsBannerActive => bannerRoot != null && bannerRoot.activeSelf;
        public bool IsInterstitialActive => interstitialRoot != null && interstitialRoot.activeSelf;
        public bool IsRewardedActive => rewardedRoot != null && rewardedRoot.activeSelf;
        public bool IsPurchaseModalActive => purchaseRoot != null && purchaseRoot.activeSelf;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // Ensure modals are initially inactive
            if (bannerRoot != null) bannerRoot.SetActive(false);
            if (interstitialRoot != null) interstitialRoot.SetActive(false);
            if (rewardedRoot != null) rewardedRoot.SetActive(false);
            if (purchaseRoot != null) purchaseRoot.SetActive(false);

            // Wire banner persistent clicks
            if (bannerActionButton != null)
            {
                bannerActionButton.onClick.AddListener(() => onBannerActionClicked?.Invoke());
            }

            if (bannerCloseButton != null)
            {
                bannerCloseButton.onClick.AddListener(() =>
                {
                    HideBanner();
                    onBannerCloseRequested?.Invoke();
                });
            }
        }

        private void OnDestroy()
        {
            if (bannerActionButton != null) bannerActionButton.onClick.RemoveAllListeners();
            if (bannerCloseButton != null) bannerCloseButton.onClick.RemoveAllListeners();

            if (Instance == this)
            {
                Instance = null;
            }
        }

        #region --- Banner Ad Control ---

        public void ShowBanner(string networkName, string adUnitId, Color accentColor, Action onClick = null, Action onClose = null)
        {
            if (bannerRoot == null) return;

            onBannerActionClicked = onClick;
            onBannerCloseRequested = onClose;

            if (bannerAccentBar != null) bannerAccentBar.color = accentColor;
            if (bannerNetworkBadge != null) bannerNetworkBadge.text = $"[TEST AD • {networkName.ToUpper()}]";
            if (bannerTitleText != null) bannerTitleText.text = $"Special Promo ({networkName} Banner 320x50)";
            if (bannerSubtitleText != null) bannerSubtitleText.text = $"AdUnit: {adUnitId} • Click to test conversion";

            bannerRoot.SetActive(true);
        }

        public void HideBanner()
        {
            if (bannerRoot != null)
            {
                bannerRoot.SetActive(false);
            }
        }

        #endregion

        #region --- Interstitial Ad Modal ---

        public async UniTask<bool> ShowInterstitialAsync(string networkName, string adUnitId, CancellationToken cancellationToken = default)
        {
            if (interstitialRoot == null) return false;

            var tcs = new UniTaskCompletionSource<bool>();
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this.GetCancellationTokenOnDestroy());

            if (interstitialNetworkBadge != null)
            {
                interstitialNetworkBadge.text = $"SPONSORED INTERSTITIAL • {networkName.ToUpper()}";
            }

            if (interstitialCloseButton != null)
            {
                interstitialCloseButton.interactable = false;
            }

            if (interstitialCloseButtonText != null)
            {
                interstitialCloseButtonText.text = "Skip in 5s";
            }

            void OnCloseClicked()
            {
                tcs.TrySetResult(true);
            }

            void OnCtaClicked()
            {
                DebugLogger.LogSuccess($"[Ad Click] User tapped Interstitial CTA! Conversion tracked for {networkName}.");
            }

            if (interstitialCloseButton != null) interstitialCloseButton.onClick.AddListener(OnCloseClicked);
            if (interstitialCtaButton != null) interstitialCtaButton.onClick.AddListener(OnCtaClicked);

            interstitialRoot.SetActive(true);

            // 5-second countdown timer
            for (int remaining = 5; remaining >= 1; remaining--)
            {
                if (interstitialTimerText != null) interstitialTimerText.text = $"Skip in {remaining}s...";
                if (interstitialCloseButtonText != null) interstitialCloseButtonText.text = $"Skip in {remaining}s";

                try
                {
                    await UniTask.Delay(1000, cancellationToken: linkedCts.Token);
                }
                catch (OperationCanceledException)
                {
                    CleanupInterstitial();
                    return false;
                }
            }

            // Enable close button after countdown
            if (interstitialTimerText != null) interstitialTimerText.text = "You can close now";
            if (interstitialCloseButton != null) interstitialCloseButton.interactable = true;
            if (interstitialCloseButtonText != null) interstitialCloseButtonText.text = "X CLOSE AD";

            try
            {
                await tcs.Task.AttachExternalCancellation(linkedCts.Token);
            }
            catch (OperationCanceledException)
            {
                // Canceled externally
            }
            finally
            {
                CleanupInterstitial();
            }

            return true;

            void CleanupInterstitial()
            {
                if (interstitialCloseButton != null) interstitialCloseButton.onClick.RemoveListener(OnCloseClicked);
                if (interstitialCtaButton != null) interstitialCtaButton.onClick.RemoveListener(OnCtaClicked);
                if (interstitialRoot != null) interstitialRoot.SetActive(false);
            }
        }

        #endregion

        #region --- Rewarded Video Modal ---

        public async UniTask<RewardResult> ShowRewardedAsync(
            string networkName,
            string adUnitId,
            string rewardType,
            int rewardAmount,
            CancellationToken cancellationToken = default)
        {
            if (rewardedRoot == null)
            {
                return new RewardResult(false, null, rewardType, 0);
            }

            var tcs = new UniTaskCompletionSource<bool>();
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this.GetCancellationTokenOnDestroy());

            if (rewardedNetworkBadge != null)
            {
                rewardedNetworkBadge.text = $"REWARDED VIDEO AD • {networkName.ToUpper()}";
            }

            if (rewardedRewardTitle != null)
            {
                rewardedRewardTitle.text = $"WATCH FULL TO EARN: +{rewardAmount} {rewardType.ToUpper()}";
            }

            if (rewardedProgressBarFill != null)
            {
                rewardedProgressBarFill.fillAmount = 0f;
            }

            if (rewardedClaimButton != null)
            {
                rewardedClaimButton.gameObject.SetActive(false);
            }

            if (rewardedEarlyCloseButton != null)
            {
                rewardedEarlyCloseButton.gameObject.SetActive(true);
            }

            if (rewardedQuitConfirmDialog != null)
            {
                rewardedQuitConfirmDialog.SetActive(false);
            }

            bool quitEarly = false;

            void OnEarlyCloseClicked()
            {
                if (rewardedQuitConfirmDialog != null)
                {
                    rewardedQuitConfirmDialog.SetActive(true);
                }
            }

            void OnConfirmQuitYes()
            {
                quitEarly = true;
                if (rewardedQuitConfirmDialog != null) rewardedQuitConfirmDialog.SetActive(false);
                tcs.TrySetResult(false);
            }

            void OnConfirmQuitNo()
            {
                if (rewardedQuitConfirmDialog != null) rewardedQuitConfirmDialog.SetActive(false);
            }

            void OnClaimClicked()
            {
                tcs.TrySetResult(true);
            }

            if (rewardedEarlyCloseButton != null) rewardedEarlyCloseButton.onClick.AddListener(OnEarlyCloseClicked);
            if (rewardedQuitConfirmYes != null) rewardedQuitConfirmYes.onClick.AddListener(OnConfirmQuitYes);
            if (rewardedQuitConfirmNo != null) rewardedQuitConfirmNo.onClick.AddListener(OnConfirmQuitNo);
            if (rewardedClaimButton != null) rewardedClaimButton.onClick.AddListener(OnClaimClicked);

            rewardedRoot.SetActive(true);

            // Video Playback Simulation: 5 seconds progress bar
            float totalDuration = 5f;
            float elapsed = 0f;

            while (elapsed < totalDuration && !quitEarly)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / totalDuration);

                if (rewardedProgressBarFill != null)
                {
                    rewardedProgressBarFill.fillAmount = progress;
                }

                int secondsLeft = Mathf.CeilToInt(totalDuration - elapsed);
                if (rewardedTimerText != null)
                {
                    rewardedTimerText.text = $"Reward in {secondsLeft}s...";
                }

                try
                {
                    await UniTask.Yield(PlayerLoopTiming.Update, linkedCts.Token);
                }
                catch (OperationCanceledException)
                {
                    CleanupRewarded();
                    return new RewardResult(false, null, rewardType, 0);
                }
            }

            if (quitEarly)
            {
                CleanupRewarded();
                DebugLogger.LogWarning($"[{networkName}] User quit rewarded video early. Reward forfeited.");
                return new RewardResult(false, null, rewardType, 0);
            }

            // Completion state
            if (rewardedTimerText != null) rewardedTimerText.text = "VIDEO COMPLETE!";
            if (rewardedEarlyCloseButton != null) rewardedEarlyCloseButton.gameObject.SetActive(false);

            if (rewardedClaimButton != null)
            {
                rewardedClaimButton.gameObject.SetActive(true);
                if (rewardedClaimButtonText != null)
                {
                    rewardedClaimButtonText.text = $"CLAIM +{rewardAmount} {rewardType.ToUpper()} & CLOSE";
                }
            }

            try
            {
                bool claimed = await tcs.Task.AttachExternalCancellation(linkedCts.Token);
                CleanupRewarded();

                if (claimed)
                {
                    return new RewardResult(true, $"{networkName.ToLower()}_reward_txn", rewardType, rewardAmount);
                }
                else
                {
                    return new RewardResult(false, null, rewardType, 0);
                }
            }
            catch (OperationCanceledException)
            {
                CleanupRewarded();
                return new RewardResult(false, null, rewardType, 0);
            }

            void CleanupRewarded()
            {
                if (rewardedEarlyCloseButton != null) rewardedEarlyCloseButton.onClick.RemoveListener(OnEarlyCloseClicked);
                if (rewardedQuitConfirmYes != null) rewardedQuitConfirmYes.onClick.RemoveListener(OnConfirmQuitYes);
                if (rewardedQuitConfirmNo != null) rewardedQuitConfirmNo.onClick.RemoveListener(OnConfirmQuitNo);
                if (rewardedClaimButton != null) rewardedClaimButton.onClick.RemoveListener(OnClaimClicked);
                if (rewardedRoot != null) rewardedRoot.SetActive(false);
            }
        }

        #endregion

        #region --- IAP Purchase Sandbox Modal ---

        public async UniTask<bool> ShowPurchaseModalAsync(
            string title,
            string price,
            string description,
            string productId,
            CancellationToken cancellationToken = default)
        {
            if (purchaseRoot == null) return true; // Default to allow if no UI attached

            var tcs = new UniTaskCompletionSource<bool>();
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this.GetCancellationTokenOnDestroy());

            if (purchaseTitleText != null) purchaseTitleText.text = title;
            if (purchasePriceText != null) purchasePriceText.text = price;
            if (purchaseDescText != null) purchaseDescText.text = $"{description}\nProduct ID: {productId}";
            if (purchaseStatusText != null) purchaseStatusText.text = "Ready to test purchase with Google Play Sandbox.";

            if (purchaseConfirmButton != null) purchaseConfirmButton.interactable = true;
            if (purchaseCancelButton != null) purchaseCancelButton.interactable = true;

            void OnConfirmClicked()
            {
                if (purchaseConfirmButton != null) purchaseConfirmButton.interactable = false;
                if (purchaseCancelButton != null) purchaseCancelButton.interactable = false;
                if (purchaseStatusText != null) purchaseStatusText.text = "Authorizing sandbox transaction...";
                ProcessConfirmAsync().Forget();
            }

            async UniTaskVoid ProcessConfirmAsync()
            {
                await UniTask.Delay(800, cancellationToken: linkedCts.Token);
                if (purchaseStatusText != null) purchaseStatusText.text = "Payment Approved! Finishing transaction...";
                await UniTask.Delay(400, cancellationToken: linkedCts.Token);
                tcs.TrySetResult(true);
            }

            void OnCancelClicked()
            {
                tcs.TrySetResult(false);
            }

            if (purchaseConfirmButton != null) purchaseConfirmButton.onClick.AddListener(OnConfirmClicked);
            if (purchaseCancelButton != null) purchaseCancelButton.onClick.AddListener(OnCancelClicked);

            purchaseRoot.SetActive(true);

            try
            {
                bool success = await tcs.Task.AttachExternalCancellation(linkedCts.Token);
                return success;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
            finally
            {
                if (purchaseConfirmButton != null) purchaseConfirmButton.onClick.RemoveListener(OnConfirmClicked);
                if (purchaseCancelButton != null) purchaseCancelButton.onClick.RemoveListener(OnCancelClicked);
                if (purchaseRoot != null) purchaseRoot.SetActive(false);
            }
        }

        #endregion
    }
}
