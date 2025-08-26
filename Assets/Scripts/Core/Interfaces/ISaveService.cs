namespace Compuesto.Core
{
    /// <summary>
    /// Servicio de guardado/carga simple basado en clave.
    /// </summary>
    public interface ISaveService
    {
        /// <summary>
        /// Guarda datos serializados en una clave.
        /// </summary>
        void Save<T>(string key, T data);

        /// <summary>
        /// Intenta cargar datos de una clave.
        /// </summary>
        bool TryLoad<T>(string key, out T data);

        /// <summary>
        /// Elimina la clave indicada.
        /// </summary>
        void Delete(string key);
    }
}

