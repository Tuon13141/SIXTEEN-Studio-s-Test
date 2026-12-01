using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.ScriptableObjects;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using CoreProductDefinition = SixteenStudio.SDKIntegration.Core.ProductDefinition;
using CoreProductType = SixteenStudio.SDKIntegration.Core.ProductType;
using StoreProductType = UnityEngine.Purchasing.ProductType;

#pragma warning disable CS0612, CS0618

namespace SixteenStudio.SDKIntegration.IAP
{
    [DisallowMultipleComponent]
    public class IAPManager : SDKManagerBase, IIAPService
    {
        [SerializeField] private SDKConfig config;

        public override SDKType Type => SDKType.InAppPurchase;

        public event Action OnCatalogUpdated;

        private readonly HashSet<string> purchasedNonConsumables = new HashSet<string>();

        private IStoreController storeController;
        private IExtensionProvider extensionProvider;
        private StoreListener storeListener;

        private UniTaskCompletionSource<bool> initTcs;
        private UniTaskCompletionSource<PurchaseResult> activePurchaseTcs;
        private string activePurchaseProductId;

        protected override void OnDestroy()
        {
            OnCatalogUpdated = null;
            if (activePurchaseTcs != null)
            {
                activePurchaseTcs.TrySetResult(PurchaseResult.CreateFailure(activePurchaseProductId ?? string.Empty, "IAPManager destroyed."));
                activePurchaseTcs = null;
            }
            initTcs?.TrySetCanceled();
            initTcs = null;
            base.OnDestroy();
        }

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

            if (config == null || config.Products == null || config.Products.Count == 0)
            {
                HandleSDKError("SDKConfig or its product catalog is empty.");
                return;
            }

            UpdateSDKStatus(SDKStatus.Initializing, "Connecting to Store via Unity Purchasing...");

            try
            {
                StandardPurchasingModule module = StandardPurchasingModule.Instance();
#if UNITY_EDITOR
                // Surface Unity IAP's interactive FakeStore dialog in the Editor.
                module.useFakeStoreUIMode = FakeStoreUIMode.StandardUser;
#endif
                ConfigurationBuilder builder = ConfigurationBuilder.Instance(module);

                for (int i = 0; i < config.Products.Count; i++)
                {
                    CoreProductDefinition def = config.Products[i];
                    if (def == null || string.IsNullOrWhiteSpace(def.ProductId)) continue;
                    builder.AddProduct(def.ProductId, ConvertProductType(def.Type));
                }

                storeListener ??= new StoreListener(this);
                initTcs = new UniTaskCompletionSource<bool>();
                UnityPurchasing.Initialize(storeListener, builder);

                using (cancellationToken.Register(() => initTcs?.TrySetCanceled()))
                {
                    bool initialized = await initTcs.Task;
                    if (!initialized)
                    {
                        return;
                    }
                }

                await UniTask.SwitchToMainThread(cancellationToken);

                SyncOwnedNonConsumables();
                int catalogCount = storeController != null ? storeController.products.all.Length : 0;
                UpdateSDKStatus(SDKStatus.Initialized, $"Unity IAP initialized with {catalogCount} store products.");
                LogMessage($"[IAP] Store ready ({catalogCount} products loaded).", SDKLogLevel.Success);
                OnCatalogUpdated?.Invoke();
            }
            catch (OperationCanceledException)
            {
                UpdateSDKStatus(SDKStatus.NotInitialized, "IAP initialization was canceled.");
                LogMessage("IAP initialization was canceled.", SDKLogLevel.Warning);
            }
            catch (Exception ex)
            {
                HandleSDKError("IAP initialization failed", ex);
            }
            finally
            {
                initTcs = null;
            }
        }

        public async UniTask<PurchaseResult> BuyProductAsync(string productId, CancellationToken cancellationToken = default)
        {
            if (!IsInitialized || storeController == null)
            {
                LogMessage($"Cannot purchase '{productId}'. IAP is not initialized.", SDKLogLevel.Warning);
                return PurchaseResult.CreateFailure(productId, "IAP not initialized.");
            }

            if (string.IsNullOrWhiteSpace(productId))
            {
                LogMessage("Invalid Product ID.", SDKLogLevel.Error);
                return PurchaseResult.CreateFailure(productId, "Product ID is empty.");
            }

            if (activePurchaseTcs != null)
            {
                LogMessage("Another purchase is currently in progress.", SDKLogLevel.Warning);
                return PurchaseResult.CreateFailure(productId, "Another purchase is already in progress.");
            }

            Product product = storeController.products.WithID(productId);
            if (product == null || !product.availableToPurchase)
            {
                string reason = product == null ? "Product not found in store catalog." : "Product is not available for purchase.";
                LogMessage($"[IAP] Cannot buy '{productId}': {reason}", SDKLogLevel.Error);
                return PurchaseResult.CreateFailure(productId, reason);
            }

            LogMessage($"[IAP] Initiating Unity Purchasing flow for '{productId}' ({product.metadata.localizedPriceString})...", SDKLogLevel.Info);

            activePurchaseProductId = productId;
            activePurchaseTcs = new UniTaskCompletionSource<PurchaseResult>();

            try
            {
                storeController.InitiatePurchase(product);

                using (cancellationToken.Register(() => activePurchaseTcs?.TrySetCanceled()))
                {
                    return await activePurchaseTcs.Task;
                }
            }
            catch (OperationCanceledException)
            {
                LogMessage($"[IAP] Purchase of '{productId}' was canceled.", SDKLogLevel.Warning);
                return PurchaseResult.CreateFailure(productId, "Transaction canceled.");
            }
            catch (Exception ex)
            {
                LogMessage($"[IAP] Purchase exception for '{productId}': {ex.Message}", SDKLogLevel.Error);
                return PurchaseResult.CreateFailure(productId, ex.Message);
            }
            finally
            {
                activePurchaseTcs = null;
                activePurchaseProductId = null;
            }
        }

        public async UniTask<(bool success, string message)> RestorePurchaseAsync(CancellationToken cancellationToken = default)
        {
            if (!IsInitialized || storeController == null || extensionProvider == null)
            {
                LogMessage("Cannot restore purchases. IAP is not initialized.", SDKLogLevel.Warning);
                return (false, "IAP not initialized.");
            }

            LogMessage("[IAP] Requesting transaction restore from store...", SDKLogLevel.Info);

            try
            {
                if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer)
                {
                    var restoreTcs = new UniTaskCompletionSource<(bool, string)>();
                    IAppleExtensions apple = extensionProvider.GetExtension<IAppleExtensions>();
                    apple.RestoreTransactions((success, error) =>
                    {
                        restoreTcs.TrySetResult((success, error));
                    });

                    using (cancellationToken.Register(() => restoreTcs.TrySetCanceled()))
                    {
                        (bool ok, string err) = await restoreTcs.Task;
                        await UniTask.SwitchToMainThread(cancellationToken);
                        SyncOwnedNonConsumables();
                        string msg = ok
                            ? $"Apple restore finished. {purchasedNonConsumables.Count} non-consumables active."
                            : $"Apple restore failed: {err}";
                        LogMessage(msg, ok ? SDKLogLevel.Success : SDKLogLevel.Error);
                        OnCatalogUpdated?.Invoke();
                        return (ok, msg);
                    }
                }

                if (Application.platform == RuntimePlatform.Android)
                {
                    var restoreTcs = new UniTaskCompletionSource<(bool, string)>();
                    IGooglePlayStoreExtensions googlePlay = extensionProvider.GetExtension<IGooglePlayStoreExtensions>();
                    googlePlay.RestoreTransactions((success, error) =>
                    {
                        restoreTcs.TrySetResult((success, error));
                    });

                    using (cancellationToken.Register(() => restoreTcs.TrySetCanceled()))
                    {
                        (bool ok, string err) = await restoreTcs.Task;
                        await UniTask.SwitchToMainThread(cancellationToken);
                        SyncOwnedNonConsumables();
                        string msg = ok
                            ? $"Google Play restore finished. {purchasedNonConsumables.Count} owned items synced."
                            : $"Google Play restore failed: {err}";
                        LogMessage(msg, ok ? SDKLogLevel.Success : SDKLogLevel.Error);
                        OnCatalogUpdated?.Invoke();
                        return (ok, msg);
                    }
                }

                // Editor / Standalone FakeStore fallback: query receipts currently held in StoreController
                SyncOwnedNonConsumables();
                string editorMsg = $"Restore completed (FakeStore). {purchasedNonConsumables.Count} owned non-consumable(s) synced.";
                LogMessage($"[IAP] {editorMsg}", SDKLogLevel.Success);
                OnCatalogUpdated?.Invoke();
                return (true, editorMsg);
            }
            catch (OperationCanceledException)
            {
                LogMessage("[IAP] Restore purchases canceled.", SDKLogLevel.Warning);
                return (false, "Restore canceled.");
            }
            catch (Exception ex)
            {
                LogMessage($"[IAP] Restore failed: {ex.Message}", SDKLogLevel.Error);
                return (false, ex.Message);
            }
        }

        public bool IsProductPurchased(string productId)
        {
            if (string.IsNullOrEmpty(productId)) return false;

            if (storeController != null)
            {
                Product product = storeController.products.WithID(productId);
                if (product != null && product.hasReceipt) return true;
            }

            return purchasedNonConsumables.Contains(productId);
        }

        public Product GetStoreProduct(string productId)
        {
            if (storeController == null || string.IsNullOrEmpty(productId)) return null;
            return storeController.products.WithID(productId);
        }

        public string GetLocalizedPrice(string productId, string fallbackPrice)
        {
            Product storeProduct = GetStoreProduct(productId);
            if (storeProduct != null && storeProduct.metadata != null && !string.IsNullOrEmpty(storeProduct.metadata.localizedPriceString))
            {
                return storeProduct.metadata.localizedPriceString;
            }

            if (config != null && config.Products != null)
            {
                for (int i = 0; i < config.Products.Count; i++)
                {
                    CoreProductDefinition def = config.Products[i];
                    if (def != null && def.ProductId == productId && !string.IsNullOrEmpty(def.FormattedPrice))
                    {
                        return def.FormattedPrice;
                    }
                }
            }

            return fallbackPrice;
        }

        /// <summary>
        /// Clears local non-consumable receipt cache & Unity Purchasing transaction log for QA re-testing.
        /// </summary>
        public void ResetLocalTestState()
        {
            purchasedNonConsumables.Clear();
            UnityPurchasing.ClearTransactionLog();
            LogMessage("[IAP] Cleared local transaction log & non-consumable cache for test reset.", SDKLogLevel.Info);
            OnCatalogUpdated?.Invoke();
        }

        private void SyncOwnedNonConsumables()
        {
            if (storeController == null) return;
            Product[] all = storeController.products.all;
            for (int i = 0; i < all.Length; i++)
            {
                Product prod = all[i];
                if (prod != null && prod.hasReceipt && prod.definition.type != StoreProductType.Consumable)
                {
                    purchasedNonConsumables.Add(prod.definition.id);
                }
            }
        }

        private static StoreProductType ConvertProductType(CoreProductType type)
        {
            switch (type)
            {
                case CoreProductType.NonConsumable:
                    return StoreProductType.NonConsumable;
                case CoreProductType.Subscription:
                    return StoreProductType.Subscription;
                default:
                    return StoreProductType.Consumable;
            }
        }

        private sealed class StoreListener : IDetailedStoreListener
        {
            private readonly IAPManager owner;

            public StoreListener(IAPManager owner)
            {
                this.owner = owner;
            }

            public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
            {
                owner.storeController = controller;
                owner.extensionProvider = extensions;
                owner.initTcs?.TrySetResult(true);
            }

            public void OnInitializeFailed(InitializationFailureReason error)
            {
                OnInitializeFailed(error, null);
            }

            public void OnInitializeFailed(InitializationFailureReason error, string message)
            {
                string detail = string.IsNullOrEmpty(message) ? error.ToString() : $"{error}: {message}";
                owner.HandleSDKError($"Unity IAP initialization failed ({detail})");
                owner.initTcs?.TrySetResult(false);
            }

            public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
            {
                Product product = purchaseEvent.purchasedProduct;
                string productId = product.definition.id;
                string transactionId = string.IsNullOrEmpty(product.transactionID)
                    ? "TXN_" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant()
                    : product.transactionID;

                if (product.definition.type != StoreProductType.Consumable)
                {
                    owner.purchasedNonConsumables.Add(productId);
                }

                owner.LogMessage($"[IAP] Purchase Completed: '{productId}' (Txn: {transactionId})", SDKLogLevel.Success);
                owner.activePurchaseTcs?.TrySetResult(PurchaseResult.CreateSuccess(productId, transactionId));
                owner.OnCatalogUpdated?.Invoke();
                return PurchaseProcessingResult.Complete;
            }

            public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
            {
                OnPurchaseFailed(product, new PurchaseFailureDescription(product.definition.id, failureReason, failureReason.ToString()));
            }

            public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
            {
                string productId = product != null ? product.definition.id : failureDescription.productId;
                string reason = $"{failureDescription.reason}: {failureDescription.message}";
                owner.LogMessage($"[IAP] Purchase Failed for '{productId}' - {reason}", SDKLogLevel.Warning);
                owner.activePurchaseTcs?.TrySetResult(PurchaseResult.CreateFailure(productId, reason));
            }
        }
    }
}

#pragma warning restore CS0612, CS0618
