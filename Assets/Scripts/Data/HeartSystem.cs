using System;
using SixteenStudio.SDKIntegration.Data;
using UnityEngine;

public static class HeartSystem
{
    private const string KeyMaxHeart = "heart.max";
    private const string KeyLastTime = "heart.lastRecoverUtcTicks";
    private const string KeyInfinityEnd = "heart.infinityEndUtcTicks";
    private const int DefaultMaxHeart = 5;
    private const int RefillHeartSeconds = 1800;

    public static int MaxHeart
    {
        get => Mathf.Max(1, UserDataService.GetInt(KeyMaxHeart, DefaultMaxHeart));
        set => UserDataService.SetInt(KeyMaxHeart, Mathf.Max(1, value));
    }

    private static DateTime UtcNow => DateTime.UtcNow;

    private static long GetTicks(string key)
    {
        long.TryParse(UserDataService.GetString(key, "0"), out long ticks);
        return ticks;
    }

    private static void SetTicks(string key, long ticks) => UserDataService.SetString(key, ticks.ToString());

    public static bool IsInfinity() => GetTicks(KeyInfinityEnd) > UtcNow.Ticks;

    public static int GetInfinityRemain()
    {
        long ticks = GetTicks(KeyInfinityEnd) - UtcNow.Ticks;
        return ticks > 0 ? Mathf.CeilToInt((float)TimeSpan.FromTicks(ticks).TotalSeconds) : 0;
    }

    public static void AddInfinityTime(long durationMinutes)
    {
        if (durationMinutes <= 0) return;
        DateTime start = IsInfinity() ? new DateTime(GetTicks(KeyInfinityEnd), DateTimeKind.Utc) : UtcNow;
        SetTicks(KeyInfinityEnd, start.AddMinutes(durationMinutes).Ticks);
        GameManager.On_UpdateHeart?.Invoke();
    }

    public static void RecoverHeart()
    {
        if (IsInfinity()) return;
        int current = GameData.HeartBalance;
        if (current >= MaxHeart)
        {
            if (GetTicks(KeyLastTime) != 0) SetTicks(KeyLastTime, 0);
            return;
        }

        long lastTicks = GetTicks(KeyLastTime);
        DateTime now = UtcNow;
        if (lastTicks <= 0 || lastTicks > now.Ticks)
        {
            SetTicks(KeyLastTime, now.Ticks);
            return;
        }
        long elapsedSeconds = (long)(now - new DateTime(lastTicks, DateTimeKind.Utc)).TotalSeconds;
        int recovered = (int)(elapsedSeconds / RefillHeartSeconds);
        if (recovered <= 0) return;
        GameData.SetHeartBalance(Mathf.Min(MaxHeart, current + recovered));
        if (GameData.HeartBalance >= MaxHeart) SetTicks(KeyLastTime, 0);
        else SetTicks(KeyLastTime, new DateTime(lastTicks, DateTimeKind.Utc).AddSeconds(recovered * RefillHeartSeconds).Ticks);
    }

    public static long GetNextRecoverTime()
    {
        RecoverHeart();
        if (GameData.HeartBalance >= MaxHeart || IsInfinity()) return 0;
        long lastTicks = GetTicks(KeyLastTime);
        if (lastTicks <= 0)
        {
            SetTicks(KeyLastTime, UtcNow.Ticks);
            return RefillHeartSeconds;
        }
        double elapsed = (UtcNow - new DateTime(lastTicks, DateTimeKind.Utc)).TotalSeconds;
        return Math.Max(0L, (long)Math.Ceiling(RefillHeartSeconds - elapsed));
    }

    public static void UseHeart(int amount = 1)
    {
        if (amount <= 0 || IsInfinity()) return;
        RecoverHeart();
        int before = GameData.HeartBalance;
        GameData.SetHeartBalance(Mathf.Max(0, before - amount));
        if (before >= MaxHeart && GameData.HeartBalance < MaxHeart) SetTicks(KeyLastTime, UtcNow.Ticks);
    }
}
