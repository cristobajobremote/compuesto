using UnityEngine;

namespace Compuesto.AI
{
    /// <summary>
    /// IA muy simple que persigue un objetivo a velocidad constante.
    /// </summary>
    public sealed class SimpleAIController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float moveSpeed = 3f;

        private Transform cacheTransform;

        private void Awake()
        {
            cacheTransform = transform;
        }

        private void Update()
        {
            if (target == null) return;
            Vector3 to = target.position - cacheTransform.position;
            to.y = 0f;
            float dist = to.magnitude;
            if (dist < 0.01f) return;
            Vector3 dir = to / dist;
            cacheTransform.position += dir * moveSpeed * Time.deltaTime;
            cacheTransform.forward = dir;
        }
    }
}

