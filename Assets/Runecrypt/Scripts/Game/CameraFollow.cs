using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Rig kamera (spec M2.6 §5.1): mengikuti pemain dengan halus, dibatasi tepi ruangan, dibulatkan ke piksel.
    // Kamera adalah anak rig, jadi CameraShake cukup menggeser localPosition kamera.
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Rect room;
        [SerializeField] Vector2 halfView = new Vector2(10f, 5.625f); // cadangan kalau tidak ada kamera ortografik anak
        [SerializeField] float smoothTime = 0.08f;

        const int Ppu = 16;
        Vector2 pos, velocity;
        Vector2? focus; // cutscene (spec M5b §9): kamera menuju titik ini, tetap dibatasi ruangan
        float focusSmooth = -1f;
        Camera cam;

        // Area tampil sebenarnya: Pixel Perfect Camera tanpa crop menulis orthographicSize sesuai layar,
        // jadi layar bukan 16:9 (mis. 1366x768) bisa melihat lebih dari 320x180.
        Vector2 HalfView() => cam != null && cam.orthographic
            ? new Vector2(cam.orthographicSize * cam.aspect, cam.orthographicSize)
            : halfView;

        void Start()
        {
            cam = GetComponentInChildren<Camera>();
            if (target == null && PlayerController.Instance != null) target = PlayerController.Instance.transform;
            pos = target != null ? CameraBounds.Clamp(target.position, room, HalfView()) : (Vector2)transform.position;
            Apply();
        }

        // M4a: batas kamera berganti saat pindah ruangan; snap = langsung pindah (di balik layar yang meredup).
        public void SetRoom(Rect newRoom, bool snap)
        {
            room = newRoom;
            if (!snap || target == null) return;
            pos = CameraBounds.Clamp(target.position, room, HalfView());
            velocity = Vector2.zero;
            Apply();
        }

        public void FocusOn(Vector2 point, float seconds) { focus = point; focusSmooth = seconds / 4f; if (seconds <= 0f) Snap(); }
        public void ReleaseFocus(float seconds) { focus = null; focusSmooth = seconds > 0f ? seconds / 4f : -1f; if (seconds <= 0f) Snap(); }

        void Snap()
        {
            Vector2 at = focus ?? (target != null ? (Vector2)target.position : pos);
            pos = CameraBounds.Clamp(at, room, HalfView());
            velocity = Vector2.zero;
            Apply();
        }

        void LateUpdate()
        {
            if (target == null)
            {
                if (PlayerController.Instance == null) return;
                target = PlayerController.Instance.transform;
            }
            Vector2 goal = CameraBounds.Clamp(focus ?? (Vector2)target.position, room, HalfView());
            float smooth = focusSmooth > 0f ? focusSmooth : smoothTime;
            if (focus == null && focusSmooth > 0f && (goal - pos).sqrMagnitude < 0.0001f) focusSmooth = -1f;
            pos = smooth > 0f ? Vector2.SmoothDamp(pos, goal, ref velocity, smooth, Mathf.Infinity, Time.unscaledDeltaTime) : goal;
            Apply();
        }

        void Apply()
        {
            Vector2 p = CameraBounds.SnapToPixel(pos, Ppu);
            transform.position = new Vector3(p.x, p.y, transform.position.z);
        }
    }
}
