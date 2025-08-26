using UnityEngine;
using Compuesto.Weapons;
using Compuesto.Systems;

namespace Compuesto.Player
{
    /// <summary>
    /// Controlador del jugador que usa InputManager para entrada unificada.
    /// </summary>
    [RequireComponent(typeof(PlayerMotor))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private Weapon weapon;
        
        private PlayerMotor motor;
        private InputManager inputManager;
        
        private void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            inputManager = FindObjectOfType<InputManager>();
        }
        
        private void Update()
        {
            if (inputManager != null)
            {
                motor.Move(inputManager.MoveInput, Time.deltaTime);
                
                if (inputManager.FirePressed && weapon != null)
                {
                    weapon.TryFire();
                }
            }
        }
    }
}

