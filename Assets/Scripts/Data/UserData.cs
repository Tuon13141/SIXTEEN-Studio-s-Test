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
        public BattlePassUserData battlePass = new BattlePassUserData();
        public DailyLoginUserData dailyLogin = new DailyLoginUserData();
        public CollectionUserData collection = new CollectionUserData();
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
        public string timeAutoShowDailyReward = string.Empty;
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
    public sealed class BattlePassUserData
    {
        public bool joined;
        public bool purchased;
        public int progress;
        public int progressCount;
        public int lastWinProgressGrantLevel = -1;
        public int lastReward;
        public long endTimeUtcTicks;
        public List<int> claimedNormalRewards = new List<int>();
        public List<int> claimedPremiumRewards = new List<int>();
    }

    [Serializable]
    public sealed class DailyLoginUserData
    {
        public string cycleStartDate = string.Empty;
        public string lastLoginDate = string.Empty;
        public int token;
        public bool[] claimed = new bool[7];
        public bool[] missed = new bool[7];
        public bool[] claimedProgress = new bool[4];
    }

    [Serializable]
    public sealed class CollectionUserData
    {
        public List<int> unlockedTabs = new List<int>();
        public bool hasSeenTabTutorial;
        public bool hasCompletedFirstBuildTutorial;
        public string activeChapterId = string.Empty;
        public List<string> unlockedChapterIds = new List<string>();
        public List<string> completedChapterIds = new List<string>();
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
