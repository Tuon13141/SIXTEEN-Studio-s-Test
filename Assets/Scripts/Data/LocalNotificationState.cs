using System;
using System.Collections.Generic;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.Data
{
    [Serializable]
    public sealed class LocalNotificationEventReminder
    {
        public string campaignId = string.Empty;
        public long fireUtcTicks;
        public string title = string.Empty;
        public string message = string.Empty;
        public string destination = string.Empty;
    }

    [Serializable]
    public sealed class LocalNotificationState
    {
        [SerializeField] private bool notificationsEnabled;
        [SerializeField] private bool notificationPreferenceInitialized;
        [SerializeField] private bool systemPermissionInitialized;
        [SerializeField] private bool lastSystemPermissionGranted;
        [SerializeField] private int softPromptShownCount;
        [SerializeField] private long nextSoftPromptUtcTicks;
        [SerializeField] private int unansweredNotificationCount;
        [SerializeField] private long earliestScheduledUtcTicks;
        [SerializeField] private long lastSessionUtcTicks;
        [SerializeField] private int lastSessionLocalHour = -1;
        [SerializeField] private int lastProcessedNotificationId;
        [SerializeField] private string lastProcessedNotificationData = string.Empty;
        [SerializeField] private List<LocalNotificationEventReminder> eventReminders = new List<LocalNotificationEventReminder>();

        public bool NotificationsEnabled => notificationsEnabled;
        public int UnansweredNotificationCount => Mathf.Max(0, unansweredNotificationCount);
        public bool HasRecordedSchedule => earliestScheduledUtcTicks > 0L;
        public IReadOnlyList<LocalNotificationEventReminder> EventReminders => eventReminders;

        public void Initialize()
        {
            eventReminders ??= new List<LocalNotificationEventReminder>();
            eventReminders.RemoveAll(item => item == null || string.IsNullOrWhiteSpace(item.campaignId));
        }

        public bool CanShowSoftPrompt(DateTime utcNow)
        {
#if UNITY_EDITOR
            return nextSoftPromptUtcTicks <= 0L || utcNow.Ticks >= nextSoftPromptUtcTicks;
#else
            return !notificationsEnabled &&
                   (nextSoftPromptUtcTicks <= 0L || utcNow.Ticks >= nextSoftPromptUtcTicks);
#endif
        }

        public void RecordSoftPromptShown()
        {
            softPromptShownCount++;
            Save();
        }

        public void DeferSoftPrompt(DateTime utcNow, int cooldownDays)
        {
            nextSoftPromptUtcTicks = utcNow.AddDays(Math.Max(1, cooldownDays)).Ticks;
            Save();
        }

        public void SetNotificationsEnabled(bool enabled)
        {
            notificationPreferenceInitialized = true;
            notificationsEnabled = enabled;
            if (enabled)
            {
                nextSoftPromptUtcTicks = 0L;
                unansweredNotificationCount = 0;
            }
            Save();
        }

        public void SyncSystemPermission(bool granted, bool enableWhenGranted = false)
        {
            bool permissionBecameGranted = systemPermissionInitialized &&
                                           !lastSystemPermissionGranted &&
                                           granted;
            bool firstSyncWithPermission = !systemPermissionInitialized && granted;
            bool changed = !systemPermissionInitialized ||
                           lastSystemPermissionGranted != granted;

            systemPermissionInitialized = true;
            lastSystemPermissionGranted = granted;

            if (granted && (enableWhenGranted || firstSyncWithPermission ||
                            permissionBecameGranted || !notificationPreferenceInitialized))
            {
                notificationPreferenceInitialized = true;
                notificationsEnabled = true;
                nextSoftPromptUtcTicks = 0L;
                unansweredNotificationCount = 0;
                changed = true;
            }
            else if (notificationsEnabled && !granted)
            {
                notificationsEnabled = false;
                changed = true;
            }

            if (changed) Save();
        }

        public void RecordSchedule(DateTime earliestUtc)
        {
            earliestScheduledUtcTicks = earliestUtc.Ticks;
            Save();
        }

        public void ClearScheduleRecord()
        {
            earliestScheduledUtcTicks = 0L;
            Save();
        }

        public void RecordOrganicReturn(DateTime utcNow)
        {
            if (earliestScheduledUtcTicks > 0L && utcNow.Ticks >= earliestScheduledUtcTicks)
            {
                unansweredNotificationCount = Math.Min(100, unansweredNotificationCount + 1);
            }
            earliestScheduledUtcTicks = 0L;
            Save();
        }

        public bool TryRecordNotificationOpened(int identifier, string data)
        {
            data ??= string.Empty;
            if (identifier == lastProcessedNotificationId &&
                string.Equals(data, lastProcessedNotificationData, StringComparison.Ordinal))
            {
                return false;
            }

            lastProcessedNotificationId = identifier;
            lastProcessedNotificationData = data;
            unansweredNotificationCount = 0;
            earliestScheduledUtcTicks = 0L;
            Save();
            return true;
        }

        public void RecordSession(DateTime utcNow, int localHour)
        {
            lastSessionUtcTicks = utcNow.Ticks;
            lastSessionLocalHour = Mathf.Clamp(localHour, 0, 23);
            Save();
        }

        public void UpsertEvent(LocalNotificationEventReminder reminder)
        {
            if (reminder == null || string.IsNullOrWhiteSpace(reminder.campaignId)) return;
            int index = eventReminders.FindIndex(item =>
                string.Equals(item.campaignId, reminder.campaignId, StringComparison.Ordinal));
            if (index >= 0) eventReminders[index] = reminder;
            else eventReminders.Add(reminder);
            Save();
        }

        public void RemoveEvent(string campaignId)
        {
            if (string.IsNullOrWhiteSpace(campaignId)) return;
            eventReminders.RemoveAll(item =>
                string.Equals(item.campaignId, campaignId, StringComparison.Ordinal));
            Save();
        }

        public void RemoveExpiredEvents(DateTime utcNow)
        {
            int removed = eventReminders.RemoveAll(item => item.fireUtcTicks <= utcNow.Ticks);
            if (removed > 0) Save();
        }

        private static void Save()
        {
            UserDataService.Save();
        }
    }
}
