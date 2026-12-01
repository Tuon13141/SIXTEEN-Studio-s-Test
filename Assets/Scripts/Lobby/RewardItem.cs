using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum RewardType
{
    Coin = 0,
    Heart = 1,
    InfinityHeart = 2,
    NoAds = 3
}

[Serializable]
public class GiftRewardInfo
{
    public RewardType rewardType;
    public int quantity;
    public Sprite icon;
}

public class RewardItem : MonoBehaviour
{
    [SerializeField] public Image IconReward;
    [SerializeField] public TextMeshProUGUI QuantityReward;
    public float TargetScale = 1f;

    public void SetData(Sprite icon, int quantity)
    {
        if (IconReward != null && icon != null) IconReward.sprite = icon;
        if (QuantityReward != null) QuantityReward.text = quantity.ToString();
    }
}
