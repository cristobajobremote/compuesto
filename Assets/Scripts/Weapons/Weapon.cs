using UnityEngine;
using Compuesto.Core;

namespace Compuesto.Weapons
{
    /// <summary>
    /// Arma que dispara proyectiles usando un ObjectPool para evitar asignaciones.
    /// </summary>
    public sealed class Weapon : MonoBehaviour
    {
        [SerializeField] private ObjectPool projectilePool;
        [SerializeField] private float fireRate = 8f; // tiros por segundo
        [SerializeField] private Transform firePoint;

        private float lastShotTime;

        private void Awake()
        {
            if (firePoint == null) firePoint = transform;
        }

        /// <summary> Intenta disparar un proyectil si el cooldown lo permite. </summary>
        public void TryFire()
        {
            float time = Time.time;
            float minInterval = 1f / (fireRate <= 0f ? 0.0001f : fireRate);
            if (time - lastShotTime < minInterval) return;
            lastShotTime = time;

            if (projectilePool == null) return;
            var pooled = projectilePool.Get();
            Transform t = pooled.transform;
            t.position = firePoint.position;
            t.rotation = firePoint.rotation;
        }
    }
}

