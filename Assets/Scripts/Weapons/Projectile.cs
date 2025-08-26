using UnityEngine;
using Compuesto.Core;

namespace Compuesto.Weapons
{
    /// <summary>
    /// Proyectil simple movido por transform y con detección por Raycast no-aloc.
    /// </summary>
    [RequireComponent(typeof(PooledObject))]
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 20f;
        [SerializeField] private float maxLifetime = 3f;
        [SerializeField] private float radius = 0.05f;
        [SerializeField] private LayerMask hitMask = ~0;

        private float lifeTimer;
        private Vector3 previousPosition;
        private Transform cacheTransform;
        private PooledObject pooled;

        private void Awake()
        {
            cacheTransform = transform;
            pooled = GetComponent<PooledObject>();
        }

        private void OnEnable()
        {
            lifeTimer = 0f;
            previousPosition = cacheTransform.position;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            lifeTimer += dt;
            if (lifeTimer >= maxLifetime)
            {
                pooled.ReturnToPool();
                return;
            }

            Vector3 dir = cacheTransform.forward;
            float distance = speed * dt;

            RaycastHit hit;
            if (PhysicsUtil.RaycastFirstNonAlloc(previousPosition, dir, distance + radius, hitMask.value, out hit))
            {
                cacheTransform.position = hit.point;
                OnHit(hit);
                pooled.ReturnToPool();
                return;
            }

            cacheTransform.position = previousPosition + dir * distance;
            previousPosition = cacheTransform.position;
        }

        private void OnHit(RaycastHit hit)
        {
            // Lugar para FX/daño (usar pooling para FX aparte)
        }
    }
}

