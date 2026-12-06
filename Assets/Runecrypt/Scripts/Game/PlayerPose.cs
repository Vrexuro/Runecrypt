using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    public enum HandPose { Hidden, Front, Raised }

    // Pose casting pemain tanpa frame sprite baru (spec Efek Skill §5.3): geser dan mampatkan child Body,
    // plus titik tangan menyala. Semuanya kembali ke netral sendiri.
    public class PlayerPose : MonoBehaviour
    {
        const float PixelsPerUnit = 16f, SquashPerUnit = 0.12f;
        static readonly Vector2 FrontPos = new Vector2(0.35f, -0.1f), RaisedPos = new Vector2(0.2f, 0.7f);

        [SerializeField] Transform body;
        [SerializeField] SpriteRenderer hand;
        [SerializeField] Light2D handLight;

        Vector2 offset;
        float squash, kickAt, kickFor;

        internal void Wire(Transform b, SpriteRenderer h, Light2D l) { body = b; hand = h; handLight = l; }

        // Menghadap kiri bila sprite tubuh dibalik; "maju" dan "mundur" mengikuti hadapan.
        float Facing
        {
            get
            {
                var sr = body != null ? body.GetComponent<SpriteRenderer>() : null;
                return sr != null && sr.flipX ? -1f : 1f;
            }
        }

        public void Kick(Vector2 offsetPx, float squashAmount, float returnSeconds)
        {
            offset = offsetPx / PixelsPerUnit;
            squash = squashAmount;
            kickAt = Time.time;
            kickFor = Mathf.Max(1e-4f, returnSeconds);
            Apply(1f);
        }

        public void SetHand(HandPose pose, float glow)
        {
            if (hand == null) return;
            hand.gameObject.SetActive(pose != HandPose.Hidden);
            if (pose == HandPose.Hidden) return;
            Vector2 p = pose == HandPose.Raised ? RaisedPos : FrontPos;
            hand.transform.localPosition = new Vector3(p.x * Facing, p.y, 0f);
            var c = hand.color;
            hand.color = new Color(c.r, c.g, c.b, Mathf.Clamp01(glow));
            if (handLight != null)
            {
                handLight.intensity = glow;
                handLight.pointLightOuterRadius = 0.3f + 0.6f * glow;
            }
        }

        void LateUpdate()
        {
            if (kickFor <= 0f) return;
            float k = 1f - (Time.time - kickAt) / kickFor;
            if (k <= 0f) { k = 0f; kickFor = 0f; }
            Apply(k);
        }

        void Apply(float k)
        {
            if (body == null) return;
            body.localPosition = new Vector3(offset.x * Facing * k, offset.y * k, 0f);
            float s = squash * SquashPerUnit * k;
            body.localScale = new Vector3(1f + s, 1f - s, 1f);
        }
    }
}
