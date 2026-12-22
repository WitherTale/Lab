using System;
using UnityEngine;

namespace Lab02
{
    public class ThemeManager : MonoBehaviour
    {
        public static ThemeManager Instance { get; private set; }

        public event Action onThemeChanged;

        // 0 = Nebula, 1 = Ocean
        private static readonly Color[] _backgrounds = { new Color32(0x4A, 0x3C, 0xA8, 255), new Color32(0x12, 0x70, 0x8A, 255) };
        private static readonly Color[] _panels = { new Color32(0x2A, 0x24, 0x66, 255), new Color32(0x0B, 0x3B, 0x4A, 255) };
        private static readonly Color[] _primaries = { new Color32(0xFF, 0x6B, 0x4A, 255), new Color32(0x1E, 0x9E, 0x8F, 255) };

        public int ThemeIndex { get; private set; }
        public int ThemeCount => _backgrounds.Length;
        public Color Background => _backgrounds[ThemeIndex];
        public Color Panel => _panels[ThemeIndex];
        public Color Primary => _primaries[ThemeIndex];

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            ThemeIndex = PlayerPrefs.GetInt(PlayerPrefsKeys.Theme, 0);
        }

        public void SetTheme(int index)
        {
            ThemeIndex = Mathf.Clamp(index, 0, ThemeCount - 1);
            PlayerPrefs.SetInt(PlayerPrefsKeys.Theme, ThemeIndex);
            PlayerPrefs.Save();
            onThemeChanged?.Invoke();
        }
    }
}