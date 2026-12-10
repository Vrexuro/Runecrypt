using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Tengkorak Pijar (spec M4b-2a §5): mengorbit pemain, melukai musuh yang disentuh dengan jeda per musuh,
    // dan menjadi sumber cahaya kecil (LightSourceBehaviour di anaknya). Tanpa collider: sentuhan dicek dengan
    // jarak ke Enemy.Active, jadi tidak menahan atau "tertembak" tembakan musuh.
    public class OrbitSkull : MonoBehaviour
    {
        [SerializeField] float radius = 1.5f, period = 2f;
        [SerializeField] float damage = 3f, hitCooldown = 0.5f, touchRadius = 0.35f;
        [SerializeField] Transform skull; // kosong: objek ini sendiri yang bergerak

        // shortcut: musuh mati tidak dihapus dari kamus; dikosongkan tiap 64 entri, cukup untuk ±150 musuh per lantai.
        readonly Dictionary<Enemy, float> nextHit = new Dictionary<Enemy, float>();
        // Salinan Enemy.Active: pukulan yang membunuh (atau reaksinya) mengubah daftar aslinya.
        readonly List<Enemy> snapshot = new List<Enemy>();
        float startTime;

        void OnEnable() => startTime = Time.time;

        void Update()
        {
            var parent = transform.parent;
            Vector2 center = parent != null ? (Vector2)parent.position : (Vector2)transform.position;
            Vector2 pos = center + Orbit.Offset(Time.time - startTime, radius, period);
            if (skull != null) skull.position = pos;
            else transform.position = pos;

            float now = Time.time;
            if (nextHit.Count > 64) nextHit.Clear();
            snapshot.Clear();
            snapshot.AddRange(Enemy.Active);
            foreach (var e in snapshot)
            {
                if (e == null || e.CurrentHp <= 0f) continue;
                if (nextHit.TryGetValue(e, out float t) && now < t) continue;
                // Musuh dianggap berjari-jari 0,4 tile, sama dengan collider musuh MVP.
                if (((Vector2)e.transform.position - pos).sqrMagnitude > Sq(touchRadius + 0.4f)) continue;
                nextHit[e] = now + hitCooldown;
                e.TakeHit(new HitInfo(damage, Element.Fire, false, pos));
            }
        }

        static float Sq(float v) => v * v;
    }
}
