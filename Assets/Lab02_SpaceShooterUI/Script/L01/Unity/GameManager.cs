using System;   // thêm
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

namespace Lab01
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        // Event cho HUD (thêm)
        public event Action<int> onScoreChanged;
        public event Action<int> onLivesChanged;

        [SerializeField] private int _maxLives = 3;
        [SerializeField] private AudioSource _gameOverSound;
        public int Score { get; private set; }
        public int Lives { get; private set; }
        public int MaxLives => _maxLives;
        public GameState CurrentState { get; private set; }
        public void Pause() => Time.timeScale = 0f;
        public void Resume() => Time.timeScale = 1f;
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
            onScoreChanged?.Invoke(Score);  
        }

        public void LoseLife()
        {
            if (CurrentState != GameState.Playing)
                return;

            Lives--;

            Debug.Log("Lives: " + Lives);
            onLivesChanged?.Invoke(Lives);
            

            if (Lives <= 0)
            {
                GameOver();
            }

        }
        public event Action<int> onGameOver;
        
        private void GameOver()
        {
            _gameOverSound.Play();
            CurrentState = GameState.GameOver;
            Debug.Log("GAME OVER! Press R to Restart.");
    onGameOver?.Invoke(Score);
}

        private void RestartGame()
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
    
        }
        public void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }

}