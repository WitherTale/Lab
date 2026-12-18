
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Lab01
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private int _maxLives = 3;
        [SerializeField] private AudioSource _gameOverSound;
        public int Score { get; private set; }
        public int Lives { get; private set; }
        public GameState CurrentState { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            Lives = _maxLives;
            Score = 0;
            CurrentState = GameState.Playing;
        }

        private void Update()
        {
            if (CurrentState == GameState.GameOver &&
                Keyboard.current != null &&
                Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartGame();
            }
        }

        public void AddScore(int amount)
        {
            if (CurrentState != GameState.Playing)
                return;

            Score += amount;
            Debug.Log("Score: " + Score);
        }

        public void LoseLife()
        {
            if (CurrentState != GameState.Playing)
                return;

            Lives--;

            Debug.Log("Lives: " + Lives);

            if (Lives <= 0)
            {
                GameOver();
            }
        }

        private void GameOver()
        {
            _gameOverSound.Play();
            CurrentState = GameState.GameOver;
            Debug.Log("GAME OVER! Press R to Restart.");
        }

        private void RestartGame()
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
