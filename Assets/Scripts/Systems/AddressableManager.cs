using UnityEngine;
using Compuesto.Core;
#if ADDRESSABLES_ENABLED
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
#endif

namespace Compuesto.Systems
{
    /// <summary>
    /// Gestor de Addressables para carga dinámica de assets.
    /// Requiere Addressables package instalado.
    /// </summary>
    public sealed class AddressableManager : MonoBehaviour
    {
#if ADDRESSABLES_ENABLED
        /// <summary>
        /// Carga un asset de forma asíncrona.
        /// </summary>
        public static AsyncOperationHandle<T> LoadAssetAsync<T>(string key) where T : Object
        {
            return Addressables.LoadAssetAsync<T>(key);
        }
        
        /// <summary>
        /// Carga un asset de forma asíncrona y lo instancia.
        /// </summary>
        public static AsyncOperationHandle<GameObject> InstantiateAsync(string key, Transform parent = null)
        {
            return Addressables.InstantiateAsync(key, parent);
        }
        
        /// <summary>
        /// Libera un asset cargado.
        /// </summary>
        public static void Release<T>(AsyncOperationHandle<T> handle) where T : Object
        {
            Addressables.Release(handle);
        }
        
        /// <summary>
        /// Libera una instancia.
        /// </summary>
        public static void ReleaseInstance(GameObject instance)
        {
            Addressables.ReleaseInstance(instance);
        }
#else
        [System.Obsolete("Addressables package no está instalado")]
        public static void LoadAssetAsync<T>(string key) where T : Object
        {
            Debug.LogWarning("Addressables package no está instalado");
        }
        
        [System.Obsolete("Addressables package no está instalado")]
        public static void InstantiateAsync(string key, Transform parent = null)
        {
            Debug.LogWarning("Addressables package no está instalado");
        }
        
        [System.Obsolete("Addressables package no está instalado")]
        public static void Release<T>(object handle) where T : Object
        {
            Debug.LogWarning("Addressables package no está instalado");
        }
        
        [System.Obsolete("Addressables package no está instalado")]
        public static void ReleaseInstance(GameObject instance)
        {
            Debug.LogWarning("Addressables package no está instalado");
        }
#endif
    }
} 