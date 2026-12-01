using System;
using System.Collections.Generic;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.Data
{
    /// <summary>
    /// Root user data container containing all persisted player state.
    /// Serialized directly to JSON in persistentDataPath with atomic backup.
    /// </summary>
    [Serializable]
    public sealed class UserData
    {
        public int schemaVersion = UserDataService.CurrentSchemaVersion;
        public LevelUserData level = new LevelUserData();
        public EconomyUserData economy = new EconomyUserData();
        public LobbyUserData lobby = new LobbyUserData();
        public LocalNotificationState notifications = new LocalNotificationState();
        public List<IntUserDataEntry> intValues = new List<IntUserDataEntry>();
        public List<StringUserDataEntry> stringValues = new List<StringUserDataEntry>();
    }

    [Serializable]
    public sealed class LevelUserData
    {
        public int selectedLevel = 1;
        public int unlockedLevel = 1;
        public int totalWins;
    }

    [Serializable]
    public sealed class EconomyUserData
    {
        public int coin;
        public int heart = 5;
        public int blockAds;
        public int totalWatchAds;
        public int watchAdsFromPackToday;
        public int watchAdsFromHeartToday;
        public string lastWatchAdsFromPackDate = string.Empty;
        public string lastWatchAdsFromHeartDate = string.Empty;
        public int continueCountWhenLose;
        public int boosterFreeze;
        public int boosterHammer;
        public int boosterCleaner;
        public int boosterMoveBlock;
        public List<BoosterInventoryEntry> boosters = new List<BoosterInventoryEntry>();
    }

    [Serializable]
    public sealed class BoosterInventoryEntry
    {
        public string id = string.Empty;
        public int quantity;
    }

    [Serializable]
    public sealed class LobbyUserData
    {
        public bool starterPopupShown;
        public bool noAdsPopupShown;
        public bool starterPackPurchased;
        public bool noAdsPurchased;
        public int isShowFirstPopupStarter;
        public int isShowFirstPopupNoAds;
        public List<PopupUserData> popups = new List<PopupUserData>();
    }

    [Serializable]
    public sealed class PopupUserData
    {
        public string id = string.Empty;
        public bool hasShown;
        public bool completed;
        public int openCount;
        public long lastShownUtcTicks;
    }

    [Serializable]
    public sealed class IntUserDataEntry
    {
        public string key = string.Empty;
        public int value;
    }

    [Serializable]
    public sealed class StringUserDataEntry
    {
        public string key = string.Empty;
        public string value = string.Empty;
    }
}
