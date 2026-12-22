using DG.Tweening;
using Lab01;
using UnityEngine;

namespace Lab02
{
    public class PausePopup : MonoBehaviour
    {
        [SerializeField] private RectTransform _panel;

        private void Start()
        {
            _panel.gameObject.SetActive(false);
        }

        public void Open()
        {
            GameManager.Instance.Pause();
            _panel.gameObject.SetActive(true);
            _panel.localScale = Vector3.zero;
            _panel.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public void OnPressResumeBtn()
        {
            _panel.DOScale(0f, 0.2f).SetEase(Ease.InBack).SetUpdate(true)
                  .OnComplete(() =>
                  {
                      _panel.gameObject.SetActive(false);
                      GameManager.Instance.Resume();
                  });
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