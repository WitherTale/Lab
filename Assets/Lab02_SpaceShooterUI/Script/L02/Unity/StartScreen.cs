using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace Lab02
{
    public class StartScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text _highScoreTxt;
        [SerializeField] private SettingPopup _settingPopup;

        private void Start()
        {
            RefreshHighScore();
        }

        public void RefreshHighScore()
        {
            int best = PlayerPrefs.GetInt(PlayerPrefsKeys.HighScore, 0);
            _highScoreTxt.text = "HIGH SCORE: " + best.ToString("D6");
        }

        public void OnPressPlayBtn()
        {
            SceneManager.LoadScene("Lab02_Loading");
        }

        public void OnPressSettingBtn()
        {
            if (_settingPopup != null) _settingPopup.Open();
        }
    }
}