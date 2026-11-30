using System;
using System.IO;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.Data
{
    /// <summary>
    /// Core persistence service for player progress and local state.
    /// Provides atomic JSON disk persistence with temporary swap and backup,
    /// legacy PlayerPrefs migration, transaction commit helpers, and key-value store.
    /// </summary>
    public static class UserDataService
    {
        public const int CurrentSchemaVersion = 2;
        private const string FileName = "user_data.json";
        private const string BackupFileName = "user_data.backup.json";

        private static UserData _data;
        private static bool _isLoading;
        private static bool _wasCreatedOnCurrentLoad;

        public static event Action<bool> NoAdsPurchasedChanged;

        public static bool WasCreatedOnCurrentLoad
        {
            get
            {
                if (_data == null) Load();
                return _wasCreatedOnCurrentLoad;
            }
        }

        public static UserData Data
        {
            get
            {
                if (_data == null) Load();
                return _data;
            }
        }

        public static string SavePath => Path.Combine(Application.persistentDataPath, FileName);
        public static string BackupSavePath => Path.Combine(Application.persistentDataPath, BackupFileName);

        public static void DeleteAllData()
        {
            string[] saveFiles =
            {
                SavePath,
                BackupSavePath,
                SavePath + ".tmp"
            };

            foreach (string path in saveFiles)
            {
                if (File.Exists(path)) File.Delete(path);
            }

            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            _data = null;
            _isLoading = false;
            _wasCreatedOnCurrentLoad = false;
        }

        public static void SetNoAdsPurchased(bool purchased)
        {
            Data.lobby.noAdsPurchased = purchased;
            Save();
            if (NoAdsPurchasedChanged != null)
            {
                foreach (Action<bool> callback in NoAdsPurchasedChanged.GetInvocationList())
                {
                    try { callback(purchased); }
                    catch (Exception e) { Debug.LogException(e); }
                }
            }
        }

        public static void Load()
        {
            if (_isLoading) return;
            _isLoading = true;
            _wasCreatedOnCurrentLoad = false;
            try
            {
                bool hadSaveFile = File.Exists(SavePath) || File.Exists(BackupSavePath);
                _data = LoadFile(SavePath) ?? LoadFile(BackupSavePath);
                if (_data == null)
                {
                    bool hadLegacyData = HasLegacyPlayerPrefs();
                    _data = DefaultUserDataConfig.CreateUserData();
                    if (hadLegacyData) MigrateLegacyPlayerPrefs(_data);
                    _wasCreatedOnCurrentLoad = !hadSaveFile && !hadLegacyData;
                    Debug.Log("[UserDataService] Created first-time user data from DefaultUserData.");
                }
                else
                {
                    _wasCreatedOnCurrentLoad = false;
                }

                Normalize(_data);
                _isLoading = false;
                Save();
            }
            finally
            {
                _isLoading = false;
            }
        }

        public static void Save()
        {
            if (_data == null || _isLoading) return;
            try
            {
                WriteData(_data);
            }
            catch (Exception exception)
            {
                Debug.LogError("[UserDataService] Failed to save user data: " + exception.Message);
            }
        }

        /// <summary>
        /// Publish the new state only after mutation and transaction markers are written to disk.
        /// </summary>
        public static void CommitPurchase(Action<UserData> update)
        {
            UserData next = JsonUtility.FromJson<UserData>(JsonUtility.ToJson(Data));
            update(next);
            WriteData(next);
            _data = next;
        }

        private static void WriteData(UserData data)
        {
            Normalize(data);
            Directory.CreateDirectory(Application.persistentDataPath);
            string temporaryPath = SavePath + ".tmp";
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(data, true));

            if (File.Exists(SavePath))
            {
                File.Replace(temporaryPath, SavePath, BackupSavePath);
            }
            else
            {
                File.Move(temporaryPath, SavePath);
            }
        }

        public static PopupUserData GetPopup(string popupId)
        {
            if (string.IsNullOrEmpty(popupId)) return null;
            PopupUserData popup = Data.lobby.popups.Find(item => item != null && item.id == popupId);
            if (popup != null) return popup;

            popup = new PopupUserData { id = popupId };
            Data.lobby.popups.Add(popup);
            return popup;
        }

        public static void MarkPopupShown(string popupId)
        {
            PopupUserData popup = GetPopup(popupId);
            if (popup == null) return;
            popup.hasShown = true;
            popup.openCount++;
            popup.lastShownUtcTicks = DateTime.UtcNow.Ticks;
            Save();
        }

        public static bool IsPopupShown(string popupId)
        {
            PopupUserData popup = GetPopup(popupId);
            return popup != null && popup.hasShown;
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            IntUserDataEntry entry = Data.intValues.Find(item => item != null && item.key == key);
            return entry != null ? entry.value : defaultValue;
        }

        public static void SetInt(string key, int value, bool saveImmediately = false)
        {
            if (string.IsNullOrEmpty(key)) return;
            IntUserDataEntry entry = Data.intValues.Find(item => item != null && item.key == key);
            if (entry == null)
            {
                entry = new IntUserDataEntry { key = key };
                Data.intValues.Add(entry);
            }
            entry.value = value;
            if (saveImmediately) Save();
        }

        public static string GetString(string key, string defaultValue = "")
        {
            StringUserDataEntry entry = Data.stringValues.Find(item => item != null && item.key == key);
            return entry != null ? entry.value : defaultValue;
        }

        public static void SetString(string key, string value, bool saveImmediately = false)
        {
            if (string.IsNullOrEmpty(key)) return;
            StringUserDataEntry entry = Data.stringValues.Find(item => item != null && item.key == key);
            if (entry == null)
            {
                entry = new StringUserDataEntry { key = key };
                Data.stringValues.Add(entry);
            }
            entry.value = value ?? string.Empty;
            if (saveImmediately) Save();
        }

        public static bool HasKey(string key)
        {
            return Data.intValues.Exists(item => item != null && item.key == key) ||
                   Data.stringValues.Exists(item => item != null && item.key == key);
        }

        public static void ClearCustomValues()
        {
            Data.intValues.Clear();
            Data.stringValues.Clear();
            Save();
        }

        private static UserData LoadFile(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                string json = File.ReadAllText(path);
                return string.IsNullOrWhiteSpace(json) ? null : JsonUtility.FromJson<UserData>(json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[UserDataService] Cannot load '" + path + "': " + exception.Message);
                return null;
            }
        }

        private static void Normalize(UserData data)
        {
            data.schemaVersion = CurrentSchemaVersion;
            if (data.level == null) data.level = new LevelUserData();
            if (data.economy == null) data.economy = new EconomyUserData();
            if (data.economy.boosters == null) data.economy.boosters = new System.Collections.Generic.List<BoosterInventoryEntry>();
            if (data.lobby == null) data.lobby = new LobbyUserData();
            if (data.battlePass == null) data.battlePass = new BattlePassUserData();
            if (data.dailyLogin == null) data.dailyLogin = new DailyLoginUserData();
            if (data.collection == null) data.collection = new CollectionUserData();
            if (data.notifications == null) data.notifications = new LocalNotificationState();
            data.notifications.Initialize();
            if (data.intValues == null) data.intValues = new System.Collections.Generic.List<IntUserDataEntry>();
            if (data.stringValues == null) data.stringValues = new System.Collections.Generic.List<StringUserDataEntry>();
            if (data.lobby.popups == null) data.lobby.popups = new System.Collections.Generic.List<PopupUserData>();
            if (data.collection.unlockedTabs == null) data.collection.unlockedTabs = new System.Collections.Generic.List<int>();
            if (data.collection.unlockedChapterIds == null) data.collection.unlockedChapterIds = new System.Collections.Generic.List<string>();
            if (data.collection.completedChapterIds == null) data.collection.completedChapterIds = new System.Collections.Generic.List<string>();
            if (data.battlePass.claimedNormalRewards == null) data.battlePass.claimedNormalRewards = new System.Collections.Generic.List<int>();
            if (data.battlePass.claimedPremiumRewards == null) data.battlePass.claimedPremiumRewards = new System.Collections.Generic.List<int>();

            data.level.selectedLevel = Mathf.Max(1, data.level.selectedLevel);
            data.level.unlockedLevel = Mathf.Max(data.level.selectedLevel, data.level.unlockedLevel);
            data.economy.coin = Mathf.Max(0, data.economy.coin);
            data.economy.heart = Mathf.Max(0, data.economy.heart);

            EnsureBoolArray(ref data.dailyLogin.claimed, 7);
            EnsureBoolArray(ref data.dailyLogin.missed, 7);
            EnsureBoolArray(ref data.dailyLogin.claimedProgress, 4);
        }

        private static void EnsureBoolArray(ref bool[] values, int length)
        {
            if (values != null && values.Length == length) return;
            bool[] resized = new bool[length];
            if (values != null) Array.Copy(values, resized, Mathf.Min(values.Length, length));
            values = resized;
        }

        private static void MigrateLegacyPlayerPrefs(UserData data)
        {
            data.level.selectedLevel = Mathf.Max(1, PlayerPrefs.GetInt("CurrentLevel", PlayerPrefs.GetInt("LevelShow", 1)));
            data.level.unlockedLevel = Mathf.Max(data.level.selectedLevel, PlayerPrefs.GetInt("LevelShow", data.level.selectedLevel));
            data.economy.coin = Mathf.Max(0, PlayerPrefs.GetInt("Coin", 0));
            data.economy.heart = Mathf.Max(0, PlayerPrefs.GetInt("Heart", 5));
            data.economy.blockAds = PlayerPrefs.GetInt("BlockAds", 0);
            data.economy.totalWatchAds = PlayerPrefs.GetInt("TotalWatchAds", 0);
            data.economy.watchAdsFromPackToday = PlayerPrefs.GetInt("WatchAdsFromPackToday", 0);
            data.economy.watchAdsFromHeartToday = PlayerPrefs.GetInt("WatchAdsFromHeartToday", 0);
            data.economy.lastWatchAdsFromPackDate = PlayerPrefs.GetString("LastWatchAdsFromPackDate", string.Empty);
            data.economy.lastWatchAdsFromHeartDate = PlayerPrefs.GetString("LastWatchAdsFromHeartDate", string.Empty);
            data.economy.continueCountWhenLose = PlayerPrefs.GetInt("ContinueCountWhenLose", 0);
            data.economy.boosterFreeze = GetFirstLegacyInt("QuantityBoosterFreeze", "QuantityBoosterFroze", "BoosterFreeze", "Freeze");
            data.economy.boosterHammer = GetFirstLegacyInt("QuantityBoosterHammer", "BoosterHammer", "Hammer");
            data.economy.boosterCleaner = GetFirstLegacyInt("QuantityBoosterCleaner", "BoosterCleaner", "Cleaner");
            data.economy.boosterMoveBlock = GetFirstLegacyInt("QuantityBoosterMoveBlock", "QuantityBoosterMove", "BoosterMoveBlock", "MoveBlock");
            data.lobby.starterPopupShown = PlayerPrefs.GetInt("LobbyPopup.StarterShown", 0) == 1;
            data.lobby.noAdsPopupShown = PlayerPrefs.GetInt("LobbyPopup.NoAdsShown", 0) == 1;
            data.lobby.starterPackPurchased = PlayerPrefs.GetInt("StarterPackPurchased", 0) == 1;
            data.lobby.noAdsPurchased = PlayerPrefs.GetInt("NoAdsPurchased", 0) == 1;
            data.lobby.isShowFirstPopupStarter = PlayerPrefs.GetInt("IsShowFirstPopupStarter", 0);
            data.lobby.isShowFirstPopupNoAds = PlayerPrefs.GetInt("IsShowFirstPopupNoads", 0);
            data.lobby.timeAutoShowDailyReward = PlayerPrefs.GetString("TimeAutoShowDailyReward", string.Empty);
            data.battlePass.joined = PlayerPrefs.GetInt("BattlePassFristTime", 0) == 1;
            data.battlePass.purchased = PlayerPrefs.GetInt("IsBuyBattlePass", 0) == 1;
            data.battlePass.progress = PlayerPrefs.GetInt("BattlePassProgress", 0);
            data.battlePass.progressCount = PlayerPrefs.GetInt("BattlePassProgressCount", 0);
            data.battlePass.lastReward = PlayerPrefs.GetInt("BattlePassLastReward", 0);
            data.battlePass.endTimeUtcTicks = ParseLegacyDateTicks(PlayerPrefs.GetString("TimeEndBattlePass", string.Empty));
            data.dailyLogin.cycleStartDate = PlayerPrefs.GetString("daily_reward_cycleStart", string.Empty);
            data.dailyLogin.lastLoginDate = PlayerPrefs.GetString("daily_reward_lastLogin", string.Empty);
            data.dailyLogin.token = PlayerPrefs.GetInt("daily_reward_token", 0);

            for (int i = 0; i < 7; i++)
            {
                data.dailyLogin.claimed[i] = PlayerPrefs.GetInt("daily_reward_claimed_" + i, 0) == 1;
                data.dailyLogin.missed[i] = PlayerPrefs.GetInt("daily_reward_missed_" + i, 0) == 1;
            }
            for (int i = 0; i < 4; i++)
            {
                data.dailyLogin.claimedProgress[i] = PlayerPrefs.GetInt("daily_reward_claimed_progress_" + i, 0) == 1;
            }
            for (int tabIndex = 2; tabIndex <= 3; tabIndex++)
            {
                if (PlayerPrefs.GetInt("LobbyTab.Unlocked." + tabIndex, 0) == 1)
                {
                    data.collection.unlockedTabs.Add(tabIndex);
                }
            }
        }

        private static bool HasLegacyPlayerPrefs()
        {
            string[] keys =
            {
                "CurrentLevel", "LevelShow", "Coin", "Heart", "BlockAds", "TotalWatchAds",
                "QuantityBoosterFreeze", "QuantityBoosterFroze", "QuantityBoosterHammer",
                "QuantityBoosterCleaner", "QuantityBoosterMoveBlock", "StarterPackPurchased",
                "NoAdsPurchased", "BattlePassFristTime", "IsBuyBattlePass", "daily_reward_cycleStart",
                "daily_reward_lastLogin", "daily_reward_token"
            };

            foreach (string key in keys)
            {
                if (PlayerPrefs.HasKey(key)) return true;
            }

            for (int i = 0; i < 7; i++)
            {
                if (PlayerPrefs.HasKey("daily_reward_claimed_" + i) || PlayerPrefs.HasKey("daily_reward_missed_" + i))
                {
                    return true;
                }
            }
            return false;
        }

        private static int GetFirstLegacyInt(params string[] keys)
        {
            foreach (string key in keys)
            {
                if (PlayerPrefs.HasKey(key)) return Mathf.Max(0, PlayerPrefs.GetInt(key, 0));
            }
            return 0;
        }

        private static long ParseLegacyDateTicks(string value)
        {
            return DateTime.TryParse(value, out DateTime date) ? date.ToUniversalTime().Ticks : 0L;
        }
    }
}
