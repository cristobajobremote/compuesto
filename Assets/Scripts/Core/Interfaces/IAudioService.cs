using UnityEngine;

namespace Compuesto.Core
{
    /// <summary>
    /// Servicio de audio para reproducir sonidos 2D/3D con control de volumen.
    /// </summary>
    public interface IAudioService
    {
        /// <summary>
        /// Reproduce un clip en el mundo (3D) en la posición indicada.
        /// </summary>
        void PlayOneShot3D(AudioClip clip, Vector3 position, float volume);

        /// <summary>
        /// Reproduce un clip en interfaz (2D).
        /// </summary>
        void PlayOneShotUI(AudioClip clip, float volume);
    }
}

