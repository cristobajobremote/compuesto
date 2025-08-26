using UnityEngine;
using Compuesto.Core;

namespace Compuesto.Core
{
    /// <summary>
    /// Gestor principal del juego. Coordina estados, servicios y flujo general.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private GameInstaller gameInstaller;
        [SerializeField] private bool autoStart = true;
        
        public enum GameState
        {
            Initializing,
            MainMenu,
            Playing,
            Paused,
            GameOver
        }
        
        public GameState CurrentState { get; private set; }
        public static GameManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                CurrentState = GameState.Initializing;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Start()
        {
            if (autoStart)
            {
                StartGame();
            }
        }
        
        public void StartGame()
        {
            CurrentState = GameState.Playing;
            Time.timeScale = 1f;
        }
        
        public void PauseGame()
        {
            if (CurrentState == GameState.Playing)
            {
                CurrentState = GameState.Paused;
                Time.timeScale = 0f;
            }
        }
        
        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                CurrentState = GameState.Playing;
                Time.timeScale = 1f;
            }
        }
        
        public void GameOver()
        {
            CurrentState = GameState.GameOver;
            Time.timeScale = 0f;
        }
    }
} 