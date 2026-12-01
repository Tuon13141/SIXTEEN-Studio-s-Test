using System;
using SixteenStudio.SDKIntegration.Data;
using UnityEngine;

/// <summary>
/// Lightweight reactive wrapper around UserDataService for UI data binding.
/// </summary>
public static class GameData
{
    public sealed class ObservableValue<T>
    {
        private T _val;
        public event Action<T> OnChanged;

        public T Value
        {
            get => _val;
            set
            {
                _val = value;
                OnChanged?.Invoke(_val);
            }
        }

        public ObservableValue(T initial)
        {
            _val = initial;
        }

        public IDisposable Subscribe(Action<T> onNext)
        {
            onNext?.Invoke(_val);
            OnChanged += onNext;
            return new Unsubscriber(() => OnChanged -= onNext);
        }

        private sealed class Unsubscriber : IDisposable
        {
            private Action _action;
            public Unsubscriber(Action action) => _action = action;
            public void Dispose()
            {
                _action?.Invoke();
                _action = null;
            }
        }
    }

    public static ObservableValue<int> Coin { get; private set; }
    public static ObservableValue<int> Heart { get; private set; }
    public static ObservableValue<int> CurrentLevel { get; private set; }
    public static ObservableValue<int> LevelShow { get; private set; }

    public static event Action LevelChanged;

    public static int SelectedLevel => Mathf.Max(1, UserDataService.Data.level.selectedLevel);
    public static int UnlockedLevel => Mathf.Max(SelectedLevel, UserDataService.Data.level.unlockedLevel);
    public static int CoinBalance => Mathf.Max(0, UserDataService.Data.economy.coin);
    public static int HeartBalance => Mathf.Max(0, UserDataService.Data.economy.heart);

    static GameData()
    {
        UserData data = UserDataService.Data;
        Coin = new ObservableValue<int>(data.economy.coin);
        Heart = new ObservableValue<int>(data.economy.heart);
        CurrentLevel = new ObservableValue<int>(data.level.selectedLevel);
        LevelShow = new ObservableValue<int>(data.level.unlockedLevel);
    }

    public static void SetCoinBalance(int amount)
    {
        UserDataService.Data.economy.coin = Mathf.Max(0, amount);
        UserDataService.Save();
        Coin.Value = UserDataService.Data.economy.coin;
    }

    public static void AddCoin(int amount)
    {
        SetCoinBalance(CoinBalance + amount);
    }

    public static void SetHeartBalance(int amount)
    {
        UserDataService.Data.economy.heart = Mathf.Max(0, amount);
        UserDataService.Save();
        Heart.Value = UserDataService.Data.economy.heart;
    }

    public static void SelectLevel(int level)
    {
        UserDataService.Data.level.selectedLevel = Mathf.Max(1, level);
        UserDataService.Save();
        CurrentLevel.Value = UserDataService.Data.level.selectedLevel;
        LevelChanged?.Invoke();
    }
}
