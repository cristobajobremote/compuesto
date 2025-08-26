using UnityEngine;

namespace Compuesto.Player
{
    /// <summary>
    /// Estadísticas del jugador como ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "Compuesto/Player/Player Stats")]
    public sealed class PlayerStats : ScriptableObject
    {
        public float moveSpeed = 6f;
        public float acceleration = 20f;
        public float maxEnergy = 100f;
    }
}

