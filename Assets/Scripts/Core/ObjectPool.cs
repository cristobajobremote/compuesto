using System.Collections.Generic;
using UnityEngine;

namespace Compuesto.Core
{
    /// <summary>
    /// Pool de objetos simple para evitar instanciaciones/destrucciones en runtime.
    /// Usa <see cref="PooledObject"/> como componente en el prefab.
    /// </summary>
    public sealed class ObjectPool : MonoBehaviour
    {
        [SerializeField] private PooledObject prefab;
        [SerializeField] private int initialSize = 8;

        private readonly Queue<PooledObject> available = new Queue<PooledObject>(64);

        private Transform cacheTransform;

        private void Awake()
        {
            cacheTransform = transform;
            Prewarm(initialSize);
        }

        /// <summary> Pre-instancia una cantidad de objetos en el pool. </summary>
        public void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var obj = CreateInstance();
                Return(obj);
            }
        }

        /// <summary> Obtiene un objeto del pool y lo activa. </summary>
        public PooledObject Get()
        {
            PooledObject instance;
            if (available.Count > 0)
            {
                instance = available.Dequeue();
            }
            else
            {
                instance = CreateInstance();
            }

            instance.gameObject.SetActive(true);
            instance.OnTakenFromPool();
            return instance;
        }

        /// <summary> Devuelve un objeto al pool y lo desactiva. </summary>
        public void Return(PooledObject instance)
        {
            if (instance == null) return;
            instance.OnReturnedToPool();
            instance.gameObject.SetActive(false);
            instance.transform.SetParent(cacheTransform, false);
            available.Enqueue(instance);
        }

        private PooledObject CreateInstance()
        {
            var obj = Instantiate(prefab, cacheTransform);
            obj.SetOwnerPool(this);
            obj.gameObject.SetActive(false);
            return obj;
        }
    }
}

