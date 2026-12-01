using SixteenStudio.SDKIntegration.Core;
using SixteenStudio.SDKIntegration.Firebase;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SixteenStudio.SDKIntegration.Lobby
{
    /// <summary>
    /// Controls the Firebase tab (UIHome layout), wiring Win Level, Lose Level,
    /// User Profile logging, and compact SDK status feedback.
    /// </summary>
    public class LobbyFirebasePanel : MonoBehaviour
    {
        [Header("Firebase Actions")]
        [SerializeField] private Button _winLevelButton;
        [SerializeField] private Button _loseLevelButton;
        [SerializeField] private Button _setUserPropsButton;

        [Header("Status UI")]
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private TMP_Text _levelBadgeText;

        private FirebaseManager subscribedFirebase;

        private void Start()
        {
            BindButton(_winLevelButton, OnClickWinLevel);
            BindButton(_loseLevelButton, OnClickLoseLevel);
            BindButton(_setUserPropsButton, OnClickSetUserProps);
            SubscribeEvents();
            RefreshUI();
        }

        private void OnEnable()
        {
            SubscribeEvents();
            RefreshUI();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        private void OnClickWinLevel()
        {
            if (LobbySDKCoordinator.Instance != null)
            {
                LobbySDKCoordinator.Instance.LogLevelResult(true);
            }
            RefreshUI();
        }

        private void OnClickLoseLevel()
        {
            if (LobbySDKCoordinator.Instance != null)
            {
                LobbySDKCoordinator.Instance.LogLevelResult(false);
            }
            RefreshUI();
        }

        private void OnClickSetUserProps()
        {
            if (LobbySDKCoordinator.Instance != null)
            {
                LobbySDKCoordinator.Instance.ApplySampleUserProfile();
            }
        }

        private void SubscribeEvents()
        {
            GameData.LevelChanged -= RefreshUI;
            GameData.LevelChanged += RefreshUI;

            LobbySDKCoordinator coordinator = LobbySDKCoordinator.Instance;
            FirebaseManager fb = coordinator != null ? coordinator.FirebaseManager : null;
            if (fb != null && subscribedFirebase != fb)
            {
                UnsubscribeFirebase();
                subscribedFirebase = fb;
                subscribedFirebase.OnStatusChanged += OnFirebaseStatusChanged;
            }
        }

        private void UnsubscribeEvents()
        {
            GameData.LevelChanged -= RefreshUI;
            UnsubscribeFirebase();
        }

        private void UnsubscribeFirebase()
        {
            if (subscribedFirebase != null)
            {
                subscribedFirebase.OnStatusChanged -= OnFirebaseStatusChanged;
                subscribedFirebase = null;
            }
        }

        private void OnFirebaseStatusChanged(SDKType _, SDKStatus __)
        {
            RefreshUI();
        }

        private void RefreshUI()
        {
            if (_levelBadgeText != null)
            {
                _levelBadgeText.text = $"LEVEL {GameData.SelectedLevel}";
            }

            if (_statusText != null)
            {
                LobbySDKCoordinator coordinator = LobbySDKCoordinator.Instance;
                FirebaseManager fb = coordinator != null ? coordinator.FirebaseManager : null;
                SDKStatus status = fb != null ? fb.Status : SDKStatus.NotInitialized;
                _statusText.text = $"Firebase SDK: {status}";
            }
        }

        private static void BindButton(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveListener(action);
            btn.onClick.AddListener(action);
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }
    }
}
