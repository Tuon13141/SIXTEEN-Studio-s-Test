using System;

namespace SixteenStudio.SDKIntegration.Core
{
    [Serializable]
    public struct LogEntry
    {
        public DateTime Timestamp { get; }
        public SDKType Type { get; }
        public string Message { get; }
        public SDKLogLevel Level { get; }

        public LogEntry(SDKType type, string message, SDKLogLevel level = SDKLogLevel.Info)
        {
            Timestamp = DateTime.Now;
            Type = type;
            Message = message ?? string.Empty;
            Level = level;
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss}] [{Type}] [{Level}] {Message}";
        }
    }

    [Serializable]
    public class PurchaseResult
    {
        public bool Success { get; }
        public string ProductId { get; }
        public string TransactionId { get; }
        public string ErrorMessage { get; }

        public PurchaseResult(bool success, string productId, string transactionId = null, string errorMessage = null)
        {
            Success = success;
            ProductId = productId ?? string.Empty;
            TransactionId = transactionId ?? string.Empty;
            ErrorMessage = errorMessage ?? string.Empty;
        }

        public static PurchaseResult CreateSuccess(string productId, string transactionId)
        {
            return new PurchaseResult(true, productId, transactionId, null);
        }

        public static PurchaseResult CreateFailure(string productId, string errorMessage)
        {
            return new PurchaseResult(false, productId, null, errorMessage);
        }
    }

    [Serializable]
    public class RewardResult
    {
        public bool Earned { get; }
        public string PlacementId { get; }
        public string RewardType { get; }
        public int Amount { get; }

        public RewardResult(bool earned, string placementId, string rewardType, int amount)
        {
            Earned = earned;
            PlacementId = placementId ?? string.Empty;
            RewardType = rewardType ?? "Reward";
            Amount = amount;
        }
    }

    [Serializable]
    public class ProductDefinition
    {
        public string ProductId;
        public string DisplayName;
        public ProductType Type;
        public string FormattedPrice;

        public ProductDefinition(string productId, string displayName, ProductType type, string formattedPrice = "$0.99")
        {
            ProductId = productId;
            DisplayName = displayName;
            Type = type;
            FormattedPrice = formattedPrice;
        }
    }
}
