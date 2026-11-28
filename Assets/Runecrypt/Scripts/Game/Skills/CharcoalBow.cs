using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Busur Arang (spec §5.3): ditahan maks. 1 dtk (gerak 50%), dilepas menembakkan anak panah yang menembus
    // semua musuh: damage 4 sampai 12, kecepatan 14, jarak 12. Anak panah memakai Fireball (cahaya 1,5 di prefab),
    // yang sudah memadamkan cahayanya sendiri sebelum mengenai sasaran. Angka keputusan Claude.
    // M3s2 (spec Efek Skill §5.4): busur bara mengikuti bidikan selama ditahan, 3 titik muatan di atas kepala,
    // kilat saat penuh, dan Tembakan Sempurna (x1,5) bila dilepas dalam 0,15 dtk setelah penuh.
    public class CharcoalBow : SkillEffect
    {
        [SerializeField] Fireball arrowPrefab;
        [SerializeField] float fullCharge = 1f, minDamage = 4f, maxDamage = 12f;
        [SerializeField] float perfectWindow = 0.15f, perfectMultiplier = 1.5f;
        [SerializeField] float speed = 14f, range = 12f, moveWhileCharging = 0.5f;
        [SerializeField] FeedbackProfile releaseProfile, fullProfile, drawProfile;
        [Header("Visual (anak prefab)")]
        [SerializeField] Transform bow;
        [SerializeField] SpriteRenderer bowSprite, pips;
        [SerializeField] Sprite[] bowStages, pipFrames;
        [SerializeField] GameObject fullFlash;
        [SerializeField] Color perfectTint = Color.white;

        bool fullShown;
        PlayerPose heldPose;

        public override bool IsHeld => true;
        public override float MoveMultiplier => moveWhileCharging;

        public override void Begin(in SkillCast c)
        {
            transform.position = c.Origin;
            if (fullFlash != null) fullFlash.SetActive(false);
            FeedbackPlayer.Play(drawProfile, c.Origin);
            Hold(c);
            heldPose = PoseOf(c);
            if (heldPose != null) heldPose.SetHand(HandPose.Front, 0.5f);
        }

        public override void Hold(in SkillCast c)
        {
            transform.position = c.Origin;
            Vector2 aim = c.Aim.sqrMagnitude > 0f ? c.Aim.normalized : Vector2.right;
            if (bow != null) bow.right = aim;
            float k = fullCharge > 0f ? c.HeldSeconds / fullCharge : 1f;
            int stage = k < 1f / 3f ? 0 : k < 2f / 3f ? 1 : 2;
            if (bowSprite != null && bowStages != null && stage < bowStages.Length) bowSprite.sprite = bowStages[stage];
            if (pips != null && pipFrames != null && pipFrames.Length >= 5)
            {
                bool perfect = ChargeShot.IsPerfect(c.HeldSeconds, fullCharge, perfectWindow);
                bool blink = perfect && ((int)(Time.time * 30f)) % 2 == 0;
                pips.sprite = blink ? pipFrames[4] : pipFrames[Mathf.Min(3, stage + 1)];
            }
            if (!fullShown && c.HeldSeconds >= fullCharge)
            {
                fullShown = true;
                if (fullFlash != null) fullFlash.SetActive(true);
                FeedbackPlayer.Play(fullProfile, c.Origin + aim * 0.7f);
            }
        }

        public override void Release(in SkillCast c)
        {
            if (arrowPrefab != null)
            {
                Vector2 dir = c.Aim.sqrMagnitude > 0f ? c.Aim.normalized : Vector2.right;
                var arrow = Instantiate(arrowPrefab, c.Origin + dir * 0.5f, Quaternion.FromToRotation(Vector3.right, dir));
                arrow.gameObject.SetActive(true);
                if (ChargeShot.IsPerfect(c.HeldSeconds, fullCharge, perfectWindow))
                    foreach (var sr in arrow.GetComponentsInChildren<SpriteRenderer>()) sr.color = perfectTint;
                arrow.Launch(dir, new ShotStats
                {
                    Damage = ChargeShot.Damage(c.HeldSeconds, minDamage, maxDamage, fullCharge, perfectWindow, perfectMultiplier),
                    Speed = speed, Range = range, Size = 1f, LightScale = 1f, Count = 1, Pierce = 999,
                    BurnDuration = c.BurnDuration, BurnDamagePerTick = c.BurnDamagePerTick,
                });
                FeedbackPlayer.Play(releaseProfile, c.Origin + dir * 0.5f);
            }
            var pose = PoseOf(c);
            if (pose != null)
            {
                pose.Kick(new Vector2(-3f, 0f), 0f, 0.12f);
                pose.SetHand(HandPose.Hidden, 0f);
            }
            Destroy(gameObject);
        }

        public override void Cancel()
        {
            if (heldPose != null) heldPose.SetHand(HandPose.Hidden, 0f);
            base.Cancel();
        }
    }
}
