using SixteenStudio.SDKIntegration.UI.Popup;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopUpRefillHeart : PopupBase
{
    [SerializeField] private Button _buttonRefill;
    [SerializeField] private Button _buttonFree;
    [SerializeField] private Button _buttonFullHeart;
    [SerializeField] private TextMeshProUGUI _quantityCoin;
    [SerializeField] private TextMeshProUGUI _timeRefillHeart;
    [SerializeField] private TextMeshProUGUI _numberHeart;
    [SerializeField] private TextMeshProUGUI _adsRemainText;
    [SerializeField] private GameObject buttonRefill;
    [SerializeField] private GameObject buttonFree;
    [SerializeField] private GameObject buttonFullHeart;
    [SerializeField] private GameObject timeRefillHeart;
    [SerializeField] private GameObject fullHeart;
    [SerializeField] private GameObject iconHeart;
    [SerializeField] private GameObject iconHeartAdd;

    private const int RefillCoinCost = 900;

    protected override void OnInitialized()
    {
        if (_buttonRefill != null) _buttonRefill.onClick.AddListener(OnClickRefillCoin);
        if (_buttonFree != null) _buttonFree.onClick.AddListener(OnClickFreeHeart);
        if (_buttonFullHeart != null) _buttonFullHeart.onClick.AddListener(RequestClose);
    }

    protected override void OnOpen(object data)
    {
        RefreshUI();
    }

    private void RefreshUI()
    {
        int current = GameData.HeartBalance;
        int max = HeartSystem.MaxHeart;
        bool isFull = current >= max || HeartSystem.IsInfinity();

        if (_numberHeart != null) _numberHeart.text = HeartSystem.IsInfinity() ? "MAX" : current.ToString();
        if (_quantityCoin != null) _quantityCoin.text = RefillCoinCost.ToString();

        if (buttonRefill != null) buttonRefill.SetActive(!isFull);
        if (buttonFree != null) buttonFree.SetActive(!isFull);
        if (buttonFullHeart != null) buttonFullHeart.SetActive(isFull);
        if (fullHeart != null) fullHeart.SetActive(isFull);
        if (timeRefillHeart != null) timeRefillHeart.SetActive(!isFull);
    }

    private void OnClickRefillCoin()
    {
        if (GameData.CoinBalance >= RefillCoinCost)
        {
            GameData.AddCoin(-RefillCoinCost);
            GameData.SetHeartBalance(HeartSystem.MaxHeart);
            RefreshUI();
        }
    }

    private void OnClickFreeHeart()
    {
        GameData.SetHeartBalance(Mathf.Min(HeartSystem.MaxHeart, GameData.HeartBalance + 1));
        RefreshUI();
    }
}
