using UnityEngine;
using UnityEngine.UI;

namespace SixteenStudio.SDKIntegration.Lobby
{
    /// <summary>
    /// Handles IAP utility actions inside UIShop (Restore Purchases & Reset Test Data).
    /// </summary>
    public class LobbyShopActionsBar : MonoBehaviour
    {
        [SerializeField] private Button _restorePurchasesButton;
        [SerializeField] private Button _resetTestDataButton;

        private void Start()
        {
            if (_restorePurchasesButton != null)
            {
                _restorePurchasesButton.onClick.RemoveListener(OnClickRestore);
                _restorePurchasesButton.onClick.AddListener(OnClickRestore);
            }

            if (_resetTestDataButton != null)
            {
                _resetTestDataButton.onClick.RemoveListener(OnClickResetTestData);
                _resetTestDataButton.onClick.AddListener(OnClickResetTestData);
            }
        }

        private void OnClickRestore()
        {
            if (LobbySDKCoordinator.Instance != null)
            {
                LobbySDKCoordinator.Instance.RestorePurchases();
            }
        }

        private void OnClickResetTestData()
        {
            if (LobbySDKCoordinator.Instance != null)
            {
                LobbySDKCoordinator.Instance.ResetTestData();
            }
        }

        private void OnDestroy()
        {
            if (_restorePurchasesButton != null) _restorePurchasesButton.onClick.RemoveListener(OnClickRestore);
            if (_resetTestDataButton != null) _resetTestDataButton.onClick.RemoveListener(OnClickResetTestData);
        }
    }
}
