using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Lab01;

namespace Lab02
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private TMP_Text _scoreTxt;
        [SerializeField] private Image _healthFill;

        private void Start()
        {
            if (_gameManager == null)
                _gameManager = GameManager.Instance;

            if (_gameManager == null)
            {
                Debug.LogError("HUD không tìm thấy GameManager trong scene", this);
                return;
            }

            _gameManager.onScoreChanged += OnScoreChangedEvent;
            _gameManager.onLivesChanged += OnLivesChangedEvent;

            // Hiện giá trị ban đầu
            OnScoreChangedEvent(_gameManager.Score);
            OnLivesChangedEvent(_gameManager.Lives);
        }

        private void OnDisable()
        {
            if (_gameManager == null) return;
            _gameManager.onScoreChanged -= OnScoreChangedEvent;
            _gameManager.onLivesChanged -= OnLivesChangedEvent;
        }

        private void OnScoreChangedEvent(int score)
        {
            if (_scoreTxt != null)
                _scoreTxt.text = score.ToString("D6");
        }

        private void OnLivesChangedEvent(int lives)
        {
            if (_healthFill != null)
                _healthFill.fillAmount = (float)lives / _gameManager.Lives;
        }
    }
}