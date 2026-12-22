using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Lab02
{
    public class SettingPopup : MonoBehaviour
    {
        [SerializeField] private RectTransform _panel;
        [SerializeField] private TMP_Text _musicTxt;

        private void Start()
        {
            _panel.gameObject.SetActive(false);
        }

        public void Open()
        {
            RefreshMusicTxt();
            _panel.gameObject.SetActive(true);
            _panel.localScale = Vector3.zero;
            _panel.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public void OnPressCloseBtn()
        {
            _panel.DOScale(0f, 0.2f).SetEase(Ease.InBack).SetUpdate(true)
                  .OnComplete(() => _panel.gameObject.SetActive(false));
        }

        public void OnPressThemeBtn(int index)
        {
            ThemeManager.Instance.SetTheme(index);
        }

        public void OnPressMusicBtn()
        {
            AudioManager.Instance.SetMusicOn(!AudioManager.Instance.IsMusicOn);
            RefreshMusicTxt();
        }

        private void RefreshMusicTxt()
        {
            if (_musicTxt != null && AudioManager.Instance != null)
                _musicTxt.text = "MUSIC: " + (AudioManager.Instance.IsMusicOn ? "ON" : "OFF");
        }
    }
}