using UnityEngine;

namespace Compuesto.Core
{
    /// <summary>
    /// Componente para trabajar con <see cref="ObjectPool"/>. Permite retorno al pool sin buscar referencias.
    /// </summary>
    public sealed class PooledObject : MonoBehaviour
    {
        private ObjectPool ownerPool;

        /// <summary> Asignado por el pool cuando se instancia el objeto. </summary>
        public void SetOwnerPool(ObjectPool pool)
        {
            ownerPool = pool;
        }

        /// <summary> Retorna el objeto a su pool propietario. </summary>
        public void ReturnToPool()
        {
            if (ownerPool != null)
            {
                ownerPool.Return(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Llamado cuando el objeto es entregado desde el pool.
        /// </summary>
        public void OnTakenFromPool() { }

        /// <summary>
        /// Llamado cuando el objeto es devuelto al pool.
        /// </summary>
        public void OnReturnedToPool() { }
    }
}

