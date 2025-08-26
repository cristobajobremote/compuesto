using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Compuesto.Weapons;
using Compuesto.Core;

namespace Compuesto.Tests.PlayMode
{
    public class TestWeaponSystem
    {
        /*
         * Escena mínima para este test:
         * - GameObject "Weapon" con Weapon.cs + ObjectPool (projectilePool)
         * - GameObject "ProjectilePool" con ObjectPool.cs + prefab Projectile
         * - GameObject "ProjectilePrefab" con PooledObject + Projectile.cs
         * - GameObject "FirePoint" como hijo de Weapon (opcional)
         * - GameObject "Ground" con Collider para detección de hits
         */
        [UnityTest]
        public IEnumerator Weapon_Fires_Projectiles()
        {
            // Crear escena mínima en runtime
            var weaponGO = new GameObject("Weapon");
            var weapon = weaponGO.AddComponent<Weapon>();
            
            var poolGO = new GameObject("ProjectilePool");
            var pool = poolGO.AddComponent<ObjectPool>();
            
            var prefabGO = new GameObject("ProjectilePrefab");
            prefabGO.SetActive(false);
            prefabGO.AddComponent<PooledObject>();
            prefabGO.AddComponent<Projectile>();
            
            // Configurar pool
            typeof(ObjectPool).GetField("prefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(pool, prefabGO.GetComponent<PooledObject>());
            typeof(ObjectPool).GetField("initialSize", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(pool, 2);
            
            // Configurar weapon
            typeof(Weapon).GetField("projectilePool", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(weapon, pool);
            
            pool.SendMessage("Awake");
            weapon.SendMessage("Awake");
            
            // Test
            weapon.TryFire();
            yield return new WaitForSeconds(0.1f);
            
            // Verificar que se creó un proyectil
            var projectiles = Object.FindObjectsOfType<Projectile>();
            Assert.Greater(projectiles.Length, 0);
            
            // Limpiar
            Object.DestroyImmediate(weaponGO);
            Object.DestroyImmediate(poolGO);
            Object.DestroyImmediate(prefabGO);
            yield return null;
        }
    }
} 