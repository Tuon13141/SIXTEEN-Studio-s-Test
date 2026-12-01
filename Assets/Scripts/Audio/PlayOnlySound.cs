using System.Collections;
using SixteenStudio.SDKIntegration.Data;
using UnityEngine;

public class PlayOnlySound : MonoBehaviour
{
    [SerializeField] private AudioSource _aus;
    [SerializeField] private float _delayPlay;

    private Coroutine _playRoutine;

    private void Awake()
    {
        if (_aus == null) return;
        _aus.Stop();
        _aus.playOnAwake = false;
    }

    private void OnEnable()
    {
        if (_playRoutine != null) StopCoroutine(_playRoutine);
        _playRoutine = StartCoroutine(PlaySound());
    }

    private IEnumerator PlaySound()
    {
        if (_delayPlay > 0f) yield return new WaitForSecondsRealtime(_delayPlay);
        else yield return null;

        _playRoutine = null;
        if (!isActiveAndEnabled || _aus == null || _aus.clip == null) yield break;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(_aus.clip, _aus.volume, _aus.pitch);
            yield break;
        }

        if (UserDataService.GetInt("settings.soundMuted", 0) == 1) yield break;
        _aus.mute = false;
        _aus.Play();
    }

    private void OnDisable()
    {
        if (_playRoutine != null)
        {
            StopCoroutine(_playRoutine);
            _playRoutine = null;
        }
    }
}
