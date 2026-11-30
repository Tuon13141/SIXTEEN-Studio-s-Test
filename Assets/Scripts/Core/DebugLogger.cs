using System;
using System.Collections.Generic;
using UnityEngine;

namespace SixteenStudio.SDKIntegration.Core
{
    public static class DebugLogger
    {
        private const int MaxLogCapacity = 100;
        private static readonly List<LogEntry> logEntries = new List<LogEntry>(MaxLogCapacity);

        public static event Action<LogEntry> OnLogAdded;
        public static event Action OnLogsCleared;

        public static IReadOnlyList<LogEntry> Logs => logEntries;

        public static void Log(LogEntry entry)
        {
            if (logEntries.Count >= MaxLogCapacity)
            {
                logEntries.RemoveAt(0);
            }

            logEntries.Add(entry);

            // Forward to Unity Console
            string formatted = entry.ToString();
            switch (entry.Level)
            {
                case SDKLogLevel.Warning:
                    Debug.LogWarning(formatted);
                    break;
                case SDKLogLevel.Error:
                    Debug.LogError(formatted);
                    break;
                default:
                    Debug.Log(formatted);
                    break;
            }

            OnLogAdded?.Invoke(entry);
        }

        public static void Log(SDKType type, string message, SDKLogLevel level = SDKLogLevel.Info)
        {
            Log(new LogEntry(type, message, level));
        }

        public static void LogInfo(string message, SDKType type = SDKType.System)
        {
            Log(new LogEntry(type, message, SDKLogLevel.Info));
        }

        public static void LogSuccess(string message, SDKType type = SDKType.System)
        {
            Log(new LogEntry(type, message, SDKLogLevel.Success));
        }

        public static void LogWarning(string message, SDKType type = SDKType.System)
        {
            Log(new LogEntry(type, message, SDKLogLevel.Warning));
        }

        public static void LogError(string message, SDKType type = SDKType.System)
        {
            Log(new LogEntry(type, message, SDKLogLevel.Error));
        }

        public static void Clear()
        {
            logEntries.Clear();
            OnLogsCleared?.Invoke();
        }
    }
}
