using DG.Tweening;
using TMPro;
using UnityEngine;
using Lab01;

namespace Lab02
{
    public class ResultPopup : MonoBehaviour
    {
        [SerializeField] private RectTransform _panel;
        [SerializeField] private TMP_Text _scoreTxt;
        [SerializeField] private TMP_Text _bestTxt;
        [SerializeField] private GameObject _newRecordTxt;

        private void Start()
        {
            GameManager.Instance.onGameOver += OnGameOver;
        }

        private void OnGameOver(int score)
        {
            int best = PlayerPrefs.GetInt(PlayerPrefsKeys.HighScore, 0);
            bool isNewRecord = score > best;

            if (isNewRecord)
            {
                PlayerPrefs.SetInt(PlayerPrefsKeys.HighScore, score);
                PlayerPrefs.Save();
            }

            _scoreTxt.text = "SCORE: " + score.ToString("D6");
            _bestTxt.text = "BEST: " + Mathf.Max(best, score).ToString("D6");
            _newRecordTxt.SetActive(isNewRecord);

            _panel.gameObject.SetActive(true);
            _panel.localScale = Vector3.zero;
            _panel.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public void OnPressReplayBtn()
        {
            GameManager.Instance.LoadScene("Lab02_Game");
        }

        public void OnPressHomeBtn()
        {
            GameManager.Instance.LoadScene("Lab02_Start");
        }
    }
}