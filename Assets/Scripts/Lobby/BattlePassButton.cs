using UnityEngine;

public class BattlePassButton : MonoBehaviour
{
    public static void NotifyCanClaimReward() { }
    private void Awake()
    {
        // BattlePass event removed as requested
        gameObject.SetActive(false);
    }
}
