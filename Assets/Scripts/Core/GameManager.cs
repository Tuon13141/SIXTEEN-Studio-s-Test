using System;
using UnityEngine;

/// <summary>
/// Root coordination events and game singleton references.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Ins { get; private set; }

    public static Action On_UpdateCoin;
    public static Action On_UpdateHeart;

    public SoundManager SoundManager => SoundManager.Instance;

    private void Awake()
    {
        if (Ins != null && Ins != this)
        {
            Destroy(gameObject);
            return;
        }
        Ins = this;
    }

    private void OnDestroy()
    {
        if (Ins == this) Ins = null;
    }
}
