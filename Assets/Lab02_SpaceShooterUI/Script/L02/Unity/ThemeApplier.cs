using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class ThemeApplier : MonoBehaviour
    {
        [SerializeField] private Image _background;
        [SerializeField] private Image[] _panels;
        [SerializeField] private Image[] _primaryImages;

        private void Start()
        {
            if (ThemeManager.Instance == null) return;
            ThemeManager.Instance.onThemeChanged += Apply;
            Apply();
        }

        private void OnDestroy()
        {
            if (ThemeManager.Instance != null)
                ThemeManager.Instance.onThemeChanged -= Apply;
        }

        private void Apply()
        {
            var tm = ThemeManager.Instance;
            if (_background != null) _background.color = tm.Background;
            foreach (Image p in _panels) if (p != null) p.color = tm.Panel;
            foreach (Image p in _primaryImages) if (p != null) p.color = tm.Primary;
        }
    }
}