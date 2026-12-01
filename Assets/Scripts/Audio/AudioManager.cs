using UnityEngine;

namespace CoinPush
{
    public enum BGType { Default }
    public enum SFXType
    {
        None, ButtonClick, CoinBoxClick, CoinBoxClickWrong, LockOpen,
        CoinCollected, ToyDroped, ToyCollected, CoinDropAll, CoinDrop,
        Win, Lose, PigCompleted, PigSelected, PigSelectFailed, PigJump,
        IceBreak, ToyCollision, CoinPushOut, CoinTick_1, CoinTick_2,
        CoinTick_3, CoinTick_4, CoinTick_5, PusherPush, CoinCollision,
        FireWork, AnimPop, CoinTownerDrop, MergeStart, MergeEnd
    }

    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void PlayBG(BGType bgType)
        {
            SoundManager.Instance?.PlayLobbyMusic();
        }

        public void PlaySFX(SFXType sfxType, float volume = 1f)
        {
            SoundManager.Instance?.PlaySound(TypeSound.ClickButton, volume);
        }

        public void PlayOneShotSFX(SFXType sfxType, float cooldown = 0.05f, float volume = 1f)
        {
            SoundManager.Instance?.PlaySound(TypeSound.ClickButton, volume);
        }

        public void PlayClip(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            SoundManager.Instance?.PlaySound(clip, volume, pitch);
        }

        public void ApplyMuteState()
        {
            SoundManager.Instance?.ApplyMuteState();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
