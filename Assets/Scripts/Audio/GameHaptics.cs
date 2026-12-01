using SixteenStudio.SDKIntegration.Data;
using UnityEngine;

public enum HapticPreset
{
	Selection,
	Success,
	Warning,
	Failure,
	LightImpact,
	MediumImpact,
	HeavyImpact,
	RigidImpact,
	SoftImpact,
	DoubleMedium,
	DoubleHeavy,
	LevelClear,
	PieceLand,
	BoxClose,
	CoinImpact,
	None,
	ButtonClick
}

public static class GameHaptics
{
    public static void PlayPreset(HapticPreset preset)
    {
        if (UserDataService.GetInt("settings.vibrateMuted", 0) == 1) return;
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}

public static class HapticDispatcher
{
    private static bool _enabled = true;
    public static void SetEnabled(bool enabled) => _enabled = enabled;
}

public static class Vibration
{
    public static void Cancel() { }
    public static void Release() { }
}
