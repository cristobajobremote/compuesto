using System;

namespace Compuesto.Core
{
    /// <summary>
    /// Servicio que gestiona la energía del jugador u otras entidades.
    /// </summary>
    public interface IEnergyService
    {
        /// <summary> Energía actual. </summary>
        float CurrentEnergy { get; }

        /// <summary> Energía máxima. </summary>
        float MaxEnergy { get; }

        /// <summary>
        /// Consume una cantidad de energía si hay suficiente.
        /// </summary>
        /// <returns>true si se pudo consumir, false en caso contrario.</returns>
        bool Consume(float amount);

        /// <summary>
        /// Recarga una cantidad de energía hasta el máximo.
        /// </summary>
        void Recharge(float amount);

        /// <summary>
        /// Fija un nuevo máximo de energía. Si keepRatio es true, conserva el ratio actual.
        /// </summary>
        void SetMax(float maxEnergy, bool keepRatio);
    }
}

