using Compuesto.Core;
using UnityEngine;

namespace Compuesto.Systems
{
    /// <summary>
    /// Servicio de audio basado en un par de AudioSources. Registrar en escena con <see cref="ServiceLocator"/>.
    /// </summary>
    public sealed class AudioService : MonoBehaviour, IAudioService
    {
        [SerializeField] private AudioSource worldSource;
        [SerializeField] private AudioSource uiSource;

        private void Awake()
        {
            if (worldSource == null)
            {
                var go = new GameObject("WorldAudioSource");
                go.transform.SetParent(transform, false);
                worldSource = go.AddComponent<AudioSource>();
                worldSource.spatialBlend = 1f;
            }
            if (uiSource == null)
            {
                var go = new GameObject("UIAudioSource");
                go.transform.SetParent(transform, false);
                uiSource = go.AddComponent<AudioSource>();
                uiSource.spatialBlend = 0f;
            }

            ServiceLocator.Register<IAudioService>(this);
        }

        public void PlayOneShot3D(AudioClip clip, Vector3 position, float volume)
        {
            if (clip == null) return;
            worldSource.transform.position = position;
            worldSource.PlayOneShot(clip, volume);
        }

        public void PlayOneShotUI(AudioClip clip, float volume)
        {
            if (clip == null) return;
            uiSource.PlayOneShot(clip, volume);
        }
    }
}

