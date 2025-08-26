using Compuesto.Core;
using UnityEngine;

namespace Compuesto.Systems
{
    /// <summary>
    /// Servicio de guardado basado en PlayerPrefs con JSON. Adecuado para datos ligeros.
    /// </summary>
    public sealed class SaveService : ISaveService
    {
        public void Save<T>(string key, T data)
        {
            if (string.IsNullOrEmpty(key)) return;
            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
        }

        public bool TryLoad<T>(string key, out T data)
        {
            data = default(T);
            if (string.IsNullOrEmpty(key)) return false;
            if (!PlayerPrefs.HasKey(key)) return false;
            string json = PlayerPrefs.GetString(key);
            data = JsonUtility.FromJson<T>(json);
            return true;
        }

        public void Delete(string key)
        {
            if (string.IsNullOrEmpty(key)) return;
            PlayerPrefs.DeleteKey(key);
        }
    }
}

