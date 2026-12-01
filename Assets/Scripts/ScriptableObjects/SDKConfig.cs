using System;
using System.Collections.Generic;
using UnityEngine;
using SixteenStudio.SDKIntegration.Core;

namespace SixteenStudio.SDKIntegration.ScriptableObjects
{
    [CreateAssetMenu(fileName = "SDKConfig", menuName = "SIXTEEN Studio/SDK Config", order = 1)]
    public class SDKConfig : ScriptableObject
    {
        [Header("Firebase Configuration")]
        [SerializeField] private bool enableAnalytics = true;
        [SerializeField] private bool enableCrashlytics = true;

        [Header("In-App Purchase Configuration")]
        [SerializeField] private List<ProductDefinition> products = new List<ProductDefinition>
        {
            new ProductDefinition("com.sixteenstudio.demo.coins100", "100 Gold Coins", ProductType.Consumable, "$0.99"),
            new ProductDefinition("com.sixteenstudio.demo.remove_ads", "Remove Ads", ProductType.NonConsumable, "$2.99"),
            new ProductDefinition("com.sixteenstudio.demo.vip_monthly", "VIP Monthly Pass", ProductType.Subscription, "$4.99"),
            new ProductDefinition("com.sixteenstudio.starter_pack", "Starter Pack", ProductType.NonConsumable, "$2.99"),
            new ProductDefinition("com.sixteenstudio.noads_bundle", "No Ads Bundle", ProductType.NonConsumable, "$4.99"),
            new ProductDefinition("com.sixteenstudio.noads_remove", "Remove Ads", ProductType.NonConsumable, "$2.99"),
            new ProductDefinition("com.sixteenstudio.coins_pack_1", "500 Coins", ProductType.Consumable, "$0.99"),
            new ProductDefinition("com.sixteenstudio.coins_pack_2", "1,200 Coins", ProductType.Consumable, "$1.99"),
            new ProductDefinition("com.sixteenstudio.coins_pack_3", "2,500 Coins", ProductType.Consumable, "$4.99"),
            new ProductDefinition("com.sixteenstudio.coins_pack_4", "5,500 Coins", ProductType.Consumable, "$9.99"),
            new ProductDefinition("com.sixteenstudio.coins_pack_5", "12,000 Coins", ProductType.Consumable, "$19.99"),
            new ProductDefinition("com.sixteenstudio.coins_pack_6", "30,000 Coins", ProductType.Consumable, "$49.99")
        };

        [Header("Google AdMob Configuration (Official Test IDs)")]
        [SerializeField] private string adMobAppIdAndroid = "ca-app-pub-3940256099942544~3347511713";
        [SerializeField] private string adMobBannerIdAndroid = "ca-app-pub-3940256099942544/6300978111";
        [SerializeField] private string adMobInterstitialIdAndroid = "ca-app-pub-3940256099942544/1033173712";
        [SerializeField] private string adMobRewardedIdAndroid = "ca-app-pub-3940256099942544/5224354917";

        [Header("AppLovin MAX Configuration")]
        [SerializeField] private string appLovinSdkKey = "TEST_APPLOVIN_SDK_KEY_DEMO_SIXTEEN_STUDIO";
        [SerializeField] private string appLovinBannerId = "demo_max_banner_android";
        [SerializeField] private string appLovinInterstitialId = "demo_max_interstitial_android";
        [SerializeField] private string appLovinRewardedId = "demo_max_rewarded_android";
        [SerializeField] private bool appLovinTestMode = true;

        // Firebase Properties
        public bool EnableAnalytics => enableAnalytics;
        public bool EnableCrashlytics => enableCrashlytics;

        // IAP Properties
        public IReadOnlyList<ProductDefinition> Products => products;

        // AdMob Properties
        public string AdMobAppId => adMobAppIdAndroid;
        public string AdMobBannerId => adMobBannerIdAndroid;
        public string AdMobInterstitialId => adMobInterstitialIdAndroid;
        public string AdMobRewardedId => adMobRewardedIdAndroid;

        // AppLovin Properties
        public string AppLovinSdkKey => appLovinSdkKey;
        public string AppLovinBannerId => appLovinBannerId;
        public string AppLovinInterstitialId => appLovinInterstitialId;
        public string AppLovinRewardedId => appLovinRewardedId;
        public bool AppLovinTestMode => appLovinTestMode;
    }
}
