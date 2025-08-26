using UnityEngine;

namespace Compuesto.Weapons
{
    /// <summary>
    /// Configuración de arma como ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponConfig", menuName = "Compuesto/Weapons/Weapon Config")]
    public sealed class WeaponConfig : ScriptableObject
    {
        public float fireRate = 8f;
        public float projectileSpeed = 20f;
        public float projectileLifetime = 3f;
    }
}

