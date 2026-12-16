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

        void OnEnable() { GameAudio.Changed += Apply; Apply(); }
        void OnDisable() => GameAudio.Changed -= Apply;
        void Apply() => source.volume = baseVolume * GameAudio.SfxGain;
    }
}
