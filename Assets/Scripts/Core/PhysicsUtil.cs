using UnityEngine;

namespace Compuesto.Core
{
    /// <summary>
    /// Utilidades de física evitando asignaciones en runtime.
    /// </summary>
    public static class PhysicsUtil
    {
        private static readonly RaycastHit[] sharedHits = new RaycastHit[8];

        /// <summary>
        /// Raycast sin asignaciones que devuelve solo el primer impacto si existe.
        /// </summary>
        public static bool RaycastFirstNonAlloc(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, out RaycastHit hit)
        {
            int count = Physics.RaycastNonAlloc(origin, direction, sharedHits, maxDistance, layerMask, QueryTriggerInteraction.Ignore);
            if (count > 0)
            {
                hit = sharedHits[0];
                return true;
            }
            hit = default(RaycastHit);
            return false;
        }
    }
}

