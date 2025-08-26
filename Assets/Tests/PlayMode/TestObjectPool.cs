using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Compuesto.Core;

namespace Compuesto.Tests.PlayMode
{
    public class TestObjectPool
    {
        [UnityTest]
        public IEnumerator Pool_Reuses_Instances()
        {
            var root = new GameObject("PoolRoot");
            var pool = root.AddComponent<ObjectPool>();

            // Crear prefab en runtime
            var prefabGO = new GameObject("PooledPrefab");
            prefabGO.SetActive(false);
            var pooledPrefab = prefabGO.AddComponent<PooledObject>();

            // Asignar por reflexión campos privados serializados (en tests podemos hacerlo así)
            typeof(ObjectPool).GetField("prefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(pool, pooledPrefab);
            typeof(ObjectPool).GetField("initialSize", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(pool, 1);

            pool.SendMessage("Awake");

            var a = pool.Get();
            a.ReturnToPool();
            var b = pool.Get();

            Assert.AreSame(a, b);

            Object.DestroyImmediate(root);
            Object.DestroyImmediate(prefabGO);
            yield return null;
        }
    }
}

