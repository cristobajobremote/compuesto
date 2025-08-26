using UnityEngine;

namespace Compuesto.UI
{
    /// <summary>
    /// Joystick virtual minimalista. Integra con UI externa mediante SetValue desde eventos de pointer.
    /// </summary>
    public sealed class VirtualJoystick : MonoBehaviour
    {
        [SerializeField] private float deadZone = 0.1f;

        private Vector2 rawValue;

        /// <summary> Valor actual normalizado (-1..1). </summary>
        public Vector2 Value
        {
            get
            {
                float mag = rawValue.magnitude;
                if (mag < deadZone) return Vector2.zero;
                return mag > 1f ? rawValue / mag : rawValue;
            }
        }

        /// <summary>
        /// Establece el valor desde UI (por ejemplo, arrastre de un knob).
        /// </summary>
        public void SetValue(Vector2 normalized)
        {
            rawValue = normalized;
        }

        /// <summary>
        /// Limpia el valor (cuando suelta el dedo).
        /// </summary>
        public void ResetValue()
        {
            rawValue = Vector2.zero;
        }
    }
}

