using UnityEngine;

namespace Compuesto.Player
{
    /// <summary>
    /// Encargado de mover el transform del jugador con suavizado básico.
    /// Evita asignaciones por frame; cachea referencias.
    /// </summary>
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerStats stats;

        private Transform cacheTransform;
        private Vector3 velocity;

        private void Awake()
        {
            cacheTransform = transform;
        }

        /// <summary>
        /// Mueve al jugador usando entrada en plano XZ.
        /// </summary>
        public void Move(Vector2 moveInput, float deltaTime)
        {
            float targetSpeed = stats != null ? stats.moveSpeed : 6f;
            float accel = stats != null ? stats.acceleration : 20f;

            Vector3 desired = new Vector3(moveInput.x, 0f, moveInput.y) * targetSpeed;
            velocity = Vector3.MoveTowards(velocity, desired, accel * deltaTime);
            cacheTransform.position += velocity * deltaTime;
            if (velocity.sqrMagnitude > 0.0001f)
            {
                cacheTransform.forward = new Vector3(velocity.x, 0f, velocity.z);
            }
        }
    }
}

