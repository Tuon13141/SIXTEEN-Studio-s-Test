using UnityEngine;

public class ETFXPitchRandomizer : MonoBehaviour
{
    public float randomPercent = 0.1f;

    private void Awake()
    {
        AudioSource src = GetComponent<AudioSource>();
        if (src != null)
        {
            src.pitch *= 1f + Random.Range(-randomPercent, randomPercent);
        }
    }
}
