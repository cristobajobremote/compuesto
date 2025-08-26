using System;
using Compuesto.Core;

namespace Compuesto.Systems
{
    /// <summary>
    /// Implementación simple de <see cref="IEnergyService"/> sin dependencias de UnityEngine.
    /// </summary>
    public sealed class EnergyService : IEnergyService
    {
        public float CurrentEnergy { get; private set; }
        public float MaxEnergy { get; private set; }

        public EnergyService(float maxEnergy, float initialEnergy)
        {
            if (maxEnergy <= 0f) throw new ArgumentOutOfRangeException(nameof(maxEnergy));
            MaxEnergy = maxEnergy;
            CurrentEnergy = initialEnergy < 0f ? 0f : (initialEnergy > maxEnergy ? maxEnergy : initialEnergy);
        }

        public bool Consume(float amount)
        {
            if (amount <= 0f) return true;
            if (CurrentEnergy + 1e-6f < amount) return false;
            CurrentEnergy -= amount;
            return true;
        }

        public void Recharge(float amount)
        {
            if (amount <= 0f) return;
            CurrentEnergy += amount;
            if (CurrentEnergy > MaxEnergy) CurrentEnergy = MaxEnergy;
        }

        public void SetMax(float maxEnergy, bool keepRatio)
        {
            if (maxEnergy <= 0f) throw new ArgumentOutOfRangeException(nameof(maxEnergy));
            if (keepRatio && MaxEnergy > 0f)
            {
                float ratio = CurrentEnergy / MaxEnergy;
                MaxEnergy = maxEnergy;
                CurrentEnergy = ratio * MaxEnergy;
            }
            else
            {
                MaxEnergy = maxEnergy;
                if (CurrentEnergy > MaxEnergy) CurrentEnergy = MaxEnergy;
            }
        }
    }
}

