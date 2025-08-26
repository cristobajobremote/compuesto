using UnityEngine;
using UnityEngine.UI;
using Compuesto.Core;
using Compuesto.Systems;

namespace Compuesto.UI
{
    /// <summary>
    /// UI mobile con botones de acción, pausa y gestión de estado del juego.
    /// </summary>
    public sealed class MobileUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button fireButton;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gamePanel;
        
        [Header("Virtual Input")]
        [SerializeField] private VirtualJoystick moveJoystick;
        [SerializeField] private InputManager inputManager;
        
        private void Start()
        {
            SetupButtons();
            UpdateUIState(GameManager.Instance.CurrentState);
        }
        
        private void Update()
        {
            // Manejar input de pausa desde teclado/Input System
            if (inputManager != null && inputManager.PausePressed)
            {
                TogglePause();
            }
        }
        
        private void SetupButtons()
        {
            if (pauseButton != null)
                pauseButton.onClick.AddListener(PauseGame);
                
            if (resumeButton != null)
                resumeButton.onClick.AddListener(ResumeGame);
                
            if (fireButton != null)
                fireButton.onClick.AddListener(OnFireButtonPressed);
        }
        
        private void PauseGame()
        {
            GameManager.Instance.PauseGame();
            UpdateUIState(GameManager.Instance.CurrentState);
        }
        
        private void ResumeGame()
        {
            GameManager.Instance.ResumeGame();
            UpdateUIState(GameManager.Instance.CurrentState);
        }
        
        private void OnFireButtonPressed()
        {
            // El InputManager detectará esto como input virtual
            if (inputManager != null)
            {
                inputManager.SetPreferVirtualInput(true);
            }
        }
        
        private void TogglePause()
        {
            if (GameManager.Instance.CurrentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (GameManager.Instance.CurrentState == GameState.Paused)
            {
                ResumeGame();
            }
        }
        
        private void UpdateUIState(GameManager.GameState state)
        {
            bool isPaused = state == GameState.Paused;
            
            if (pausePanel != null)
                pausePanel.SetActive(isPaused);
                
            if (gamePanel != null)
                gamePanel.SetActive(!isPaused);
                
            if (pauseButton != null)
                pauseButton.gameObject.SetActive(!isPaused);
                
            if (resumeButton != null)
                resumeButton.gameObject.SetActive(isPaused);
        }
    }
} 