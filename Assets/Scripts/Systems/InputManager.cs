using UnityEngine;
using Compuesto.Core;
using Compuesto.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Compuesto.Systems
{
    /// <summary>
    /// Gestor de entrada que unifica Input System y joystick virtual para mobile.
    /// </summary>
    public sealed class InputManager : MonoBehaviour
    {
        [Header("Input System")]
#if ENABLE_INPUT_SYSTEM
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference fireAction;
        [SerializeField] private InputActionReference pauseAction;
#endif
        
        [Header("Virtual Input")]
        [SerializeField] private VirtualJoystick virtualJoystick;
        [SerializeField] private bool preferVirtualInput = true;
        
        public Vector2 MoveInput { get; private set; }
        public bool FirePressed { get; private set; }
        public bool PausePressed { get; private set; }
        
        private void OnEnable()
        {
#if ENABLE_INPUT_SYSTEM
            if (moveAction?.action != null) moveAction.action.Enable();
            if (fireAction?.action != null) fireAction.action.Enable();
            if (pauseAction?.action != null) pauseAction.action.Enable();
#endif
        }
        
        private void OnDisable()
        {
#if ENABLE_INPUT_SYSTEM
            if (moveAction?.action != null) moveAction.action.Disable();
            if (fireAction?.action != null) fireAction.action.Disable();
            if (pauseAction?.action != null) pauseAction.action.Disable();
#endif
        }
        
        private void Update()
        {
            UpdateMoveInput();
            UpdateFireInput();
            UpdatePauseInput();
        }
        
        private void UpdateMoveInput()
        {
            if (preferVirtualInput && virtualJoystick != null)
            {
                MoveInput = virtualJoystick.Value;
                return;
            }
            
#if ENABLE_INPUT_SYSTEM
            if (moveAction?.action != null)
            {
                MoveInput = moveAction.action.ReadValue<Vector2>();
                return;
            }
#endif
            
            // Fallback a input legacy si no hay Input System
            MoveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        }
        
        private void UpdateFireInput()
        {
#if ENABLE_INPUT_SYSTEM
            if (fireAction?.action != null)
            {
                FirePressed = fireAction.action.WasPressedThisFrame();
                return;
            }
#endif
            
            FirePressed = Input.GetButtonDown("Fire1");
        }
        
        private void UpdatePauseInput()
        {
#if ENABLE_INPUT_SYSTEM
            if (pauseAction?.action != null)
            {
                PausePressed = pauseAction.action.WasPressedThisFrame();
                return;
            }
#endif
            
            PausePressed = Input.GetKeyDown(KeyCode.Escape);
        }
        
        public void SetPreferVirtualInput(bool prefer)
        {
            preferVirtualInput = prefer;
        }
    }
} 