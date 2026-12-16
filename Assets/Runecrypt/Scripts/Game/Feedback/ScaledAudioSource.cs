using UnityEngine;

namespace Runecrypt.Game
{
    // AudioSource yang diputar langsung (ambien, dentum prefab) ikut volume SFX.
    [RequireComponent(typeof(AudioSource))]
    public class ScaledAudioSource : MonoBehaviour
    {
        AudioSource source;
        float baseVolume;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            baseVolume = source.volume;
        }

        void OnEnable()
        {
            GameAudio.Changed += Apply;
            AudioSettings.OnAudioConfigurationChanged += Resume;
            Apply();
        }

        void OnDisable()
        {
            GameAudio.Changed -= Apply;
            AudioSettings.OnAudioConfigurationChanged -= Resume;
        }

        // Perangkat audio berganti (headphone dicabut) menghentikan semua sumber; ambien dinyalakan lagi.
        void Resume(bool deviceChanged) { if (source.loop) source.Play(); }
        void Apply() => source.volume = baseVolume * GameAudio.SfxGain;
    }
}
