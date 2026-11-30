namespace SixteenStudio.SDKIntegration.Core
{
    public enum SDKType
    {
        Firebase,
        InAppPurchase,
        GoogleAdMob,
        AppLovinMax
    }

    public enum SDKStatus
    {
        NotInitialized,
        Initializing,
        Initialized,
        Failed
    }

    public enum SDKLogLevel
    {
        Info,
        Warning,
        Error,
        Success
    }

    public enum ProductType
    {
        Consumable,
        NonConsumable,
        Subscription
    }
}
