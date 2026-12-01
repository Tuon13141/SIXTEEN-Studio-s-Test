using SixteenStudio.SDKIntegration.UI.Toast;
using UnityEngine;
using UnityEngine.UI;

public class CoinBonusPack : MonoBehaviour
{
    [SerializeField] private Button _claimButton;

    private void Start()
    {
        if (_claimButton != null) _claimButton.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (_claimButton != null && _claimButton.GetComponent<CommandButton>() == null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(TypeSound.ClickButton);
        }
        GameData.AddCoin(100);
        if (UICoin.Ins != null) UICoin.Ins.PlayCoinGainFeedback(100);
        if (UIToastManager.Ins != null) UIToastManager.Ins.ShowToast("Bonus Claimed: +100 Coins!");
        Debug.Log("[Shop] Coin bonus claimed: +100 Coins.");
    }
}
