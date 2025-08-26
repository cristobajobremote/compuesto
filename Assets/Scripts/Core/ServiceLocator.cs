using System;
using System.Collections.Generic;

namespace Compuesto.Core
{
    /// <summary>
    /// Localizador de servicios muy simple para registrar y resolver dependencias en runtime.
    /// Úsalo con moderación; preferible inyección explícita donde sea posible.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> services = new Dictionary<Type, object>(32);

        /// <summary>
        /// Registra una implementación para una interfaz dada.
        /// </summary>
        public static void Register<TInterface>(TInterface instance) where TInterface : class
        {
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            var key = typeof(TInterface);
            services[key] = instance;
        }

        /// <summary>
        /// Resuelve una implementación previamente registrada o lanza excepción si no existe.
        /// </summary>
        public static TInterface Resolve<TInterface>() where TInterface : class
        {
            object obj;
            if (services.TryGetValue(typeof(TInterface), out obj))
            {
                return (TInterface)obj;
            }
            throw new InvalidOperationException("Servicio no registrado: " + typeof(TInterface).FullName);
        }

        /// <summary>
        /// Intenta resolver una implementación previamente registrada.
        /// </summary>
        public static bool TryResolve<TInterface>(out TInterface instance) where TInterface : class
        {
            object obj;
            if (services.TryGetValue(typeof(TInterface), out obj))
            {
                instance = (TInterface)obj;
                return true;
            }
            instance = null;
            return false;
        }

        /// <summary>
        /// Elimina todos los servicios registrados.
        /// </summary>
        public static void Clear()
        {
            services.Clear();
        }
    }
}

