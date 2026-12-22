using UnityEngine;

namespace Lab02
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioSource _bgmSource;

        public bool IsMusicOn { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            IsMusicOn = PlayerPrefs.GetInt(PlayerPrefsKeys.MusicOn, 1) == 1;
            ApplyMusic();
        }

        public void SetMusicOn(bool on)
        {
            IsMusicOn = on;
            PlayerPrefs.SetInt(PlayerPrefsKeys.MusicOn, on ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMusic();
        }

        private void ApplyMusic()
        {
            if (IsMusicOn)
            {
                if (!_bgmSource.isPlaying) _bgmSource.Play();
            }
            else
            {
                _bgmSource.Pause();
            }
        }
    }
}