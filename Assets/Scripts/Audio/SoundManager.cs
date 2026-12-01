using System.Collections;
using System.Collections.Generic;
using SixteenStudio.SDKIntegration.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Data")]
    public SoundData SoundData;

    [Header("SFX (SimplePool)")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private Transform sfxPoolRoot;
    [SerializeField] private int initialSfxPoolSize = 4;

    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip audioClipMusicLobby;
    [SerializeField] private AudioClip audioClipMusicGameplay;
    [SerializeField] private string lobbySceneName = "Lobby";

    private readonly HashSet<AudioSource> activeSfxSources = new HashSet<AudioSource>();
    private bool isPausedForAd;
    private const string SoundMuteKey = "settings.soundMuted";
    private const string MusicMuteKey = "settings.musicMuted";
    private const string VibrateMuteKey = "settings.vibrateMuted";

    public bool IsMuteSound
    {
        get => UserDataService.GetInt(SoundMuteKey, 0) == 1;
        set
        {
            UserDataService.SetInt(SoundMuteKey, value ? 1 : 0, true);
            ApplyMuteState();
        }
    }

    public bool IsMuteMusic
    {
        get => UserDataService.GetInt(MusicMuteKey, 0) == 1;
        set
        {
            UserDataService.SetInt(MusicMuteKey, value ? 1 : 0, true);
            ApplyMuteState();
        }
    }

    public bool IsMuteVibrate
    {
        get => UserDataService.GetInt(VibrateMuteKey, 0) == 1;
        set
        {
            UserDataService.SetInt(VibrateMuteKey, value ? 1 : 0, true);
            HapticDispatcher.SetEnabled(!value);
            if (value) Vibration.Cancel();
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (transform.parent == null)
        {
            DontDestroyOnLoad(gameObject);
        }

        InitSfxPool();
        ApplyMuteState();
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void Start()
    {
        if (Instance == this) PlayMusicByScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Vibration.Release();
            Instance = null;
        }
    }

    public void PlaySound(TypeSound type, float volume = 1f, float pitch = 1f)
    {
        if (SoundData == null || !SoundData.TryGetClip(type, out AudioClip clip)) return;
        PlaySound(clip, volume, pitch);
    }

    public bool HasSound(TypeSound type)
    {
        return SoundData != null && SoundData.TryGetClip(type, out _);
    }

    public void PlaySound(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null || IsMuteSound) return;
        AudioSource source = CreateSfxSource();
        source.loop = false;
        source.clip = clip;
        source.volume = Mathf.Clamp01(volume);
        source.pitch = Mathf.Clamp(pitch, -3f, 3f);
        source.mute = false;
        source.Play();
        StartCoroutine(CoDespawnSfx(source.gameObject, source, clip.length / Mathf.Max(0.01f, Mathf.Abs(source.pitch)) + 0.1f));
    }

    public AudioSource PlaySoundLoop(TypeSound type, float volume = 1f)
    {
        if (IsMuteSound || SoundData == null || !SoundData.TryGetClip(type, out AudioClip clip)) return null;
        AudioSource source = CreateSfxSource();
        source.clip = clip;
        source.loop = true;
        source.volume = Mathf.Clamp01(volume);
        source.Play();
        return source;
    }

    public void StopLoopSound(AudioSource source)
    {
        if (source == null) return;
        source.Stop();
        activeSfxSources.Remove(source);
        if (source != sfxSource) Destroy(source.gameObject);
    }

    public void PlayLobbyMusic(bool forceRestart = false) => PlayMusic(audioClipMusicLobby, forceRestart);
    public void PlayGameplayMusic(bool forceRestart = false) => PlayMusic(audioClipMusicGameplay, forceRestart);

    public void PlayMusicByScene(string sceneName, bool forceRestart = false)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        if (sceneName.IndexOf("Splash", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            sceneName.IndexOf("Transition", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return;
        }

        if (sceneName.IndexOf(lobbySceneName, System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            PlayLobbyMusic(forceRestart);
        }
        else
        {
            PlayGameplayMusic(forceRestart);
        }
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    /// <summary>
    /// Temporarily pauses or resumes Lobby/Gameplay BGM while fullscreen ads are presented.
    /// </summary>
    public void SetMusicPausedForAd(bool paused)
    {
        isPausedForAd = paused;
        ApplyMuteState();
    }

    private void InitSfxPool()
    {
        if (sfxPoolRoot == null) sfxPoolRoot = transform;
        if (sfxSource == null)
        {
            GameObject go = new GameObject("SFX Source");
            go.transform.SetParent(sfxPoolRoot, false);
            sfxSource = go.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (musicSource == null)
        {
            GameObject go = new GameObject("Music Source");
            go.transform.SetParent(transform, false);
            musicSource = go.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = 0.25f;
        }
    }

    private AudioSource CreateSfxSource()
    {
        GameObject go = new GameObject("SFX");
        go.transform.SetParent(sfxPoolRoot != null ? sfxPoolRoot : transform, false);
        AudioSource source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        activeSfxSources.Add(source);
        return source;
    }

    private IEnumerator CoDespawnSfx(GameObject sourceGo, AudioSource source, float delay)
    {
        yield return new WaitForSecondsRealtime(Mathf.Max(0.01f, delay));
        activeSfxSources.Remove(source);
        if (sourceGo != null) Destroy(sourceGo);
    }

    public void PlayMusic(AudioClip clip, bool forceRestart = false)
    {
        if (musicSource == null || clip == null) return;
        if (!forceRestart && musicSource.clip == clip && musicSource.isPlaying)
        {
            ApplyMuteState();
            return;
        }

        musicSource.clip = clip;
        musicSource.loop = true;
        bool shouldMute = IsMuteMusic || isPausedForAd;
        musicSource.mute = shouldMute;
        if (!shouldMute) musicSource.Play();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => PlayMusicByScene(scene.name);

    public void ApplyMuteState()
    {
        if (sfxSource != null)
        {
            sfxSource.mute = IsMuteSound;
            if (IsMuteSound) sfxSource.Stop();
        }

        foreach (AudioSource source in activeSfxSources)
        {
            if (source != null)
            {
                source.mute = IsMuteSound;
                if (IsMuteSound) source.Stop();
            }
        }

        if (musicSource != null)
        {
            bool shouldMute = IsMuteMusic || isPausedForAd;
            musicSource.mute = shouldMute;
            if (shouldMute)
            {
                if (musicSource.isPlaying) musicSource.Pause();
            }
            else
            {
                if (musicSource.clip != null)
                {
                    musicSource.UnPause();
                    if (!musicSource.isPlaying) musicSource.Play();
                }
            }
        }
    }

    public void PlayVibrate(HapticPreset type)
    {
        if (!IsMuteVibrate) GameHaptics.PlayPreset(type);
    }
}
