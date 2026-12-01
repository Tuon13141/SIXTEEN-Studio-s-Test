using SixteenStudio.SDKIntegration.UI.Popup;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupDebugCheat : PopupBase
{
    [Header("Coin")]
    [SerializeField] private TMP_Text coinValueText;
    [SerializeField] private TMP_InputField coinInput;
    [SerializeField] private Button addCoinButton;
    [SerializeField] private Button setCoinButton;

    [Header("Album Star")]
    [SerializeField] private TMP_Text starValueText;
    [SerializeField] private TMP_InputField starInput;
    [SerializeField] private Button addStarButton;
    [SerializeField] private Button setStarButton;

    [Header("Level")]
    [SerializeField] private TMP_Text levelValueText;
    [SerializeField] private TMP_InputField levelInput;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button goToLevelButton;

    [Header("Status")]
    [SerializeField] private TMP_Text statusText;

    protected override void OnInitialized()
    {
        if (addCoinButton != null) addCoinButton.onClick.AddListener(() => { GameData.AddCoin(1000); Refresh(); });
        if (nextLevelButton != null) nextLevelButton.onClick.AddListener(() => { GameData.SelectLevel(GameData.SelectedLevel + 1); Refresh(); });
    }

    protected override void OnOpen(object data)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (coinValueText != null) coinValueText.text = GameData.CoinBalance.ToString();
        if (levelValueText != null) levelValueText.text = GameData.SelectedLevel.ToString();
    }
}
