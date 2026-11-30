using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.ScriptableObjects;
using SixteenStudio.SDKIntegration.UI;

namespace SixteenStudio.SDKIntegration.IAP
{
    [DisallowMultipleComponent]
    public class IAPManager : SDKManagerBase, IIAPService
    {
        [SerializeField] private SDKConfig config;

        private readonly HashSet<string> purchasedNonConsumables = new HashSet<string>();

        public override SDKType Type => SDKType.InAppPurchase;

        public override UniTask InitializeAsync(CancellationToken cancellationToken = default)
        {
            return InitializeIAPAsync(cancellationToken);
        }

        public async UniTask InitializeIAPAsync(CancellationToken cancellationToken = default)
        {
            if (Status == SDKStatus.Initializing || Status == SDKStatus.Initialized)
            {
                LogMessage("IAP initialization already requested or completed.", SDKLogLevel.Warning);
                return;
            }

            UpdateSDKStatus(SDKStatus.Initializing, "Connecting to Store & Fetching product catalog (UniTask)...");

            try
            {
                await UniTask.Delay(1200, cancellationToken: cancellationToken);

                int productCount = (config != null && config.Products != null) ? config.Products.Count : 0;
                UpdateSDKStatus(SDKStatus.Initialized, $"Store connected. Catalog loaded with {productCount} products.");
                LogMessage("IAP Sandbox environment ready for test transactions.", SDKLogLevel.Success);
            }
            catch (OperationCanceledException)
            {
                LogMessage("IAP initialization was canceled.", SDKLogLevel.Warning);
            }
            catch (Exception ex)
            {
                HandleSDKError("IAP initialization failed", ex);
            }
        }

        public async UniTask<PurchaseResult> BuyProductAsync(string productId, CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage($"Cannot purchase '{productId}'. IAP is not initialized.", SDKLogLevel.Warning);
                return PurchaseResult.CreateFailure(productId, "IAP not initialized.");
            }

            if (string.IsNullOrWhiteSpace(productId))
            {
                LogMessage("Invalid Product ID.", SDKLogLevel.Error);
                return PurchaseResult.CreateFailure(productId, "Product ID is empty.");
            }

            LogMessage($"Starting purchase flow for product: '{productId}'...", SDKLogLevel.Info);

            try
            {
                string title = productId;
                string price = "$0.99";
                string desc = "In-App Purchase Sandbox Item";

                if (config != null && config.Products != null)
                {
                    for (int i = 0; i < config.Products.Count; i++)
                    {
                        var prod = config.Products[i];
                        if (prod != null && prod.ProductId == productId)
                        {
                            title = prod.DisplayName;
                            price = prod.FormattedPrice;
                            desc = $"In-Game Item ({prod.Type})";
                            break;
                        }
                    }
                }

                if (AdVisualOverlayUI.Instance != null)
                {
                    bool confirmed = await AdVisualOverlayUI.Instance.ShowPurchaseModalAsync(title, price, desc, productId, cancellationToken);
                    if (!confirmed)
                    {
                        LogMessage($"[IAP Sandbox] User canceled purchase of '{productId}'.", SDKLogLevel.Warning);
                        return PurchaseResult.CreateFailure(productId, "Transaction canceled by user.");
                    }
                }
                else
                {
                    // In production: wait on UniTaskCompletionSource hooked into IStoreListener.ProcessPurchase
                    await UniTask.Delay(1000, cancellationToken: cancellationToken);
                }

                string transactionId = "TXN_" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                purchasedNonConsumables.Add(productId);

                var result = PurchaseResult.CreateSuccess(productId, transactionId);
                LogMessage($"Purchase Successful! Product: '{productId}' | TransId: {transactionId}", SDKLogLevel.Success);
                return result;
            }
            catch (OperationCanceledException)
            {
                LogMessage($"Purchase of '{productId}' was canceled.", SDKLogLevel.Warning);
                return PurchaseResult.CreateFailure(productId, "Transaction canceled.");
            }
            catch (Exception ex)
            {
                LogMessage($"Purchase exception: {ex.Message}", SDKLogLevel.Error);
                return PurchaseResult.CreateFailure(productId, ex.Message);
            }
        }

        public async UniTask<(bool success, string message)> RestorePurchaseAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized)
            {
                LogMessage("Cannot restore purchases. IAP is not initialized.", SDKLogLevel.Warning);
                return (false, "IAP not initialized.");
            }

            LogMessage("Querying Store for past purchases to restore...", SDKLogLevel.Info);

            try
            {
                await UniTask.Delay(1200, cancellationToken: cancellationToken);

                int restoredCount = purchasedNonConsumables.Count;
                string msg = $"Restore completed. {restoredCount} items validated.";
                LogMessage(msg, SDKLogLevel.Success);
                return (true, msg);
            }
            catch (OperationCanceledException)
            {
                LogMessage("Restore purchases was canceled.", SDKLogLevel.Warning);
                return (false, "Restore canceled.");
            }
            catch (Exception ex)
            {
                LogMessage($"Restore exception: {ex.Message}", SDKLogLevel.Error);
                return (false, ex.Message);
            }
        }

        public bool IsProductPurchased(string productId)
        {
            return purchasedNonConsumables.Contains(productId);
        }
    }
}
