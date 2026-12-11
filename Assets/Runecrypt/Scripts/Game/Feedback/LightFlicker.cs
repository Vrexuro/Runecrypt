using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Light2D berkedip pelan seperti nyala obor (layar judul). Waktu nyata, jadi tetap hidup saat game dijeda.
    [RequireComponent(typeof(Light2D))]
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField] float amount = 0.25f, speed = 3f;

        Light2D light2D;
        float baseIntensity, seed;

        void Awake()
        {
            light2D = GetComponent<Light2D>();
            baseIntensity = light2D.intensity;
            seed = Random.value * 100f;
        }

        void Update() =>
            light2D.intensity = baseIntensity * (1f - amount + amount * 2f * Mathf.PerlinNoise(seed, Time.unscaledTime * speed));
    }
}
