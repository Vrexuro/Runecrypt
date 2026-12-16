using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Bunyi menu, satu per scene (spec M5c-1 §8). Semua pemanggil aman tanpa instance (test, scene uji lama).
    public class MenuSfx : MonoBehaviour
    {
        [SerializeField] FeedbackProfile move, confirm, back;

        static MenuSfx instance;

        void Awake() => instance = this;
        void OnDestroy() { if (instance == this) instance = null; }

        public static void Move() { if (instance != null) FeedbackPlayer.Play(instance.move, Vector2.zero); }
        public static void Confirm() { if (instance != null) FeedbackPlayer.Play(instance.confirm, Vector2.zero); }
        public static void Back() { if (instance != null) FeedbackPlayer.Play(instance.back, Vector2.zero); }

        // Pilihan yang memuat scene lain: FeedbackPlayer ikut hancur, jadi bunyinya dititipkan ke objek yang bertahan.
        public static void Leave()
        {
            var p = instance != null ? instance.confirm : null;
            if (p == null || p.clips == null || p.clips.Length == 0 || p.clips[0] == null) return;
            var src = new GameObject("MenuLeaveSfx").AddComponent<AudioSource>();
            DontDestroyOnLoad(src.gameObject);
            src.spatialBlend = 0f;
            src.PlayOneShot(p.clips[0], p.volume * GameAudio.SfxGain);
            Destroy(src.gameObject, p.clips[0].length + 1f);
        }
    }
}
