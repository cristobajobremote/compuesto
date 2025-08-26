using UnityEngine;
using Compuesto.Systems;

namespace Compuesto.Systems
{
    /// <summary>
    /// Instalador de servicios del juego. Se ejecuta en Awake para registrar dependencias.
    /// </summary>
    public sealed class GameInstaller : MonoBehaviour
    {
        [SerializeField] private bool registerSaveService = true;
        [SerializeField] private bool registerEnergyService = true;
        [SerializeField] private float initialEnergy = 100f;
        [SerializeField] private float maxEnergy = 100f;

        private void Awake()
        {
            if (registerSaveService)
            {
                ServiceLocator.Register<ISaveService>(new SaveService());
            }

            if (registerEnergyService)
            {
                ServiceLocator.Register<IEnergyService>(new EnergyService(maxEnergy, initialEnergy));
            }
        }
    }
}
