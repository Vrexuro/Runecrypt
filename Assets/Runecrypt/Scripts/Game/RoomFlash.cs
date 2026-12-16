using Runecrypt.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Kilat seluruh ruangan dari Ledakan Cahaya (GDD §5.1, rencana M3b Task 1). Satu per scene.
    // Aturan dan visual dipegang di satu tempat: selama kilat ada sumber cahaya tak terhingga di LightField
    // dan Global Light dinaikkan. Pudar terjadi di ujung durasi selagi aturan masih terang, dan keduanya
    // berakhir pada frame yang sama, jadi tidak pernah "terlihat terang tapi dihitung gelap" (GDD §5.5).
    public class RoomFlash : MonoBehaviour
    {
        [SerializeField] Light2D globalLight;
        [Tooltip("Intensitas Global Light saat kilat penuh. Keputusan Claude, disetel saat playtest.")]
        [SerializeField] float flashIntensity = 0.9f;
        [Tooltip("Warna Global Light saat kilat. Global Light arena ungu gelap, jadi intensitas saja tidak membuatnya terang.")]
        [SerializeField] Color flashColor = new Color(0.85f, 0.82f, 1f);
        [Tooltip("Lama pudar di ujung kilat (keputusan user 1 Des 2026: memudar, tapi tidak lama).")]
        [SerializeField] float fadeSeconds = 0.4f;

        static RoomFlash instance;
        readonly RoomLight roomLight = new RoomLight();
        float baseIntensity;
        Color baseColor;
        bool flashing;

        public static bool IsActive => instance != null && instance.roomLight.IsOn;

        // Memperpanjang kilat yang sedang berjalan ke yang paling lama; kecerahan tidak menumpuk.
        public static void Trigger(float seconds)
        {
            if (instance == null || seconds <= 0f) return;
            var l = instance.roomLight;
            l.EndTime = Mathf.Max(l.IsOn ? l.EndTime : 0f, Time.time + seconds);
        }

        void Awake()
        {
            if (globalLight == null) return;
            baseIntensity = globalLight.intensity;
            baseColor = globalLight.color;
        }

        void OnEnable()
        {
            instance = this;
            roomLight.EndTime = 0f;
            LightFieldHost.Field.Register(roomLight);
        }

        void OnDisable()
        {
            LightFieldHost.Field.Unregister(roomLight);
            if (instance == this) instance = null;
            if (globalLight == null) return;
            globalLight.intensity = baseIntensity;
            globalLight.color = baseColor;
        }

        void Update()
        {
            if (globalLight == null) return;
            float remaining = roomLight.EndTime - Time.time;
            // Tanpa kilat, Global Light bukan miliknya: cutscene penutup menaikkannya dan harus tetap terang.
            if (remaining <= 0f && !flashing) return;
            flashing = remaining > 0f; // satu frame setelah kilat habis masih ditulis: kembali tepat ke nilai awal
            float k = 0f;
            if (remaining > 0f) k = Mathf.SmoothStep(0f, 1f, fadeSeconds > 0f ? Mathf.Clamp01(remaining / fadeSeconds) : 1f);
            float intensity = Mathf.Lerp(baseIntensity, flashIntensity, k);
            if (!Mathf.Approximately(globalLight.intensity, intensity)) globalLight.intensity = intensity;
            var color = k <= 0f ? baseColor : Color.Lerp(baseColor, flashColor, k);
            // Equals (persis), bukan != yang mendekati: warna hasil pudar yang nyaris sama tidak boleh tertinggal.
            if (!globalLight.color.Equals(color)) globalLight.color = color;
        }

        class RoomLight : ILightSource
        {
            public float EndTime;
            public Vector2 Position => Vector2.zero;
            public float Radius => float.PositiveInfinity;
            public bool IsOn => Time.time < EndTime;
        }
    }
}
