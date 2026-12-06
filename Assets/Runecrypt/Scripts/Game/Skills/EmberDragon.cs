using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Naga Timur (spec Efek Skill §5.4): panggil 0,25 dtk, terbang 3,2 dtk (6,5 tile/dtk, belok 6,5 rad/dtk),
    // memburu musuh terang terdekat dalam 7 tile, kalau tidak ada mengejar musuh terdekat walaupun gelap
    // (keputusan user 27 Nov, pengecualian GDD §5.5 aturan 2). Gigitan 3 damage + Terbakar; musuh yang baru digigit
    // dilewati 0,55 dtk. Naga roh: menembus dinding dan prop, tidak punya cahaya aturan, tidak menggigit prop.
    // Angka keputusan Claude dari mockup.
    public class EmberDragon : SkillEffect
    {
        [SerializeField] float castDelay = 0.25f, life = 3.2f, speed = 6.5f, turnRate = 6.5f;
        [SerializeField] float litRange = 7f, biteRadius = 0.55f, damage = 3f, restSeconds = 0.55f;
        [SerializeField] float leash = 5f, segmentSpacing = 0.22f, endSeconds = 0.3f;
        [SerializeField] FeedbackProfile summonProfile, biteProfile, endProfile;
        [Header("Visual (anak prefab)")]
        [SerializeField] Transform head;
        [SerializeField] SpriteRenderer[] segments;
        [SerializeField] Transform[] legs;          // dipasang di ruas legSegments
        [SerializeField] int[] legSegments = { 3, 8 };
        [SerializeField] Transform tail;
        [SerializeField] LineRenderer[] whiskers;
        [SerializeField] GameObject rune, targetMark, segmentBurst;

        readonly List<Vector2> path = new List<Vector2>();
        readonly Dictionary<Enemy, float> restUntil = new Dictionary<Enemy, float>();
        readonly List<Vector2> points = new List<Vector2>();
        readonly List<bool> lit = new List<bool>(), resting = new List<bool>();
        SkillCast cast;
        Vector2 pos;
        float ang, startedAt, endAt = -1f;
        bool flying;
        int burstIndex;
        Enemy target;

        public override float CastDelay => castDelay;
        public Vector2 HeadPosition => pos;

        Vector2 Anchor => cast.Caster != null ? (Vector2)cast.Caster.transform.position : cast.Origin;

        public override void Begin(in SkillCast c)
        {
            cast = c;
            Vector2 aim = c.Aim.sqrMagnitude > 0f ? c.Aim.normalized : Vector2.right;
            ang = Mathf.Atan2(aim.y, aim.x);
            pos = c.Origin + aim * 0.4f;
            transform.position = c.Origin;
            startedAt = Time.time;
            SetBody(false);
            if (rune != null) rune.SetActive(true);
            var pose = PoseOf(c);
            if (pose != null) pose.SetHand(HandPose.Raised, 1f);
        }

        void SetBody(bool on)
        {
            if (head != null) head.gameObject.SetActive(on);
            if (tail != null) tail.gameObject.SetActive(on);
            if (segments != null) foreach (var s in segments) if (s != null) s.gameObject.SetActive(on);
            if (legs != null) foreach (var l in legs) if (l != null) l.gameObject.SetActive(on);
            if (whiskers != null) foreach (var w in whiskers) if (w != null) w.gameObject.SetActive(on);
        }

        void Update()
        {
            float now = Time.time, t = now - startedAt, dt = Time.deltaTime;
            if (!flying && endAt < 0f)
            {
                if (t < castDelay) return;
                flying = true;
                if (rune != null) rune.SetActive(false);
                var pose = PoseOf(cast);
                if (pose != null) pose.SetHand(HandPose.Hidden, 0f);
                path.Clear();
                path.Add(pos);
                SetBody(true);
                FeedbackPlayer.Play(summonProfile, pos);
            }
            if (flying)
            {
                Steer(now, dt);
                Bite(now);
                if (t >= castDelay + life) { flying = false; endAt = now; }
            }
            else if (endAt >= 0f && End(now - endAt)) return;
            Draw(now);
        }

        void Steer(float now, float dt)
        {
            target = PickTarget(now);
            float want = ang;
            if (target != null)
            {
                Vector2 to = (Vector2)target.transform.position - pos;
                want = Mathf.Atan2(to.y, to.x);
            }
            // Tali kekang: tetap dalam jangkauan pemain (tanpa sasaran: terbang lurus lalu berbelok kembali).
            Vector2 home = Anchor - pos;
            if (home.magnitude > leash - 1f) want = Mathf.Atan2(home.y, home.x);
            float da = Mathf.DeltaAngle(ang * Mathf.Rad2Deg, want * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            ang += Mathf.Clamp(da, -turnRate * dt, turnRate * dt);
            pos += new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * speed * dt;
            path.Insert(0, pos);
            float need = segmentSpacing * ((segments != null ? segments.Length : 0) + 2) + 1f, len = 0f;
            for (int i = 1; i < path.Count; i++)
            {
                len += Vector2.Distance(path[i - 1], path[i]);
                if (len > need) { path.RemoveRange(i + 1, path.Count - i - 1); break; }
            }
        }

        Enemy PickTarget(float now)
        {
            var enemies = Enemy.Active;
            points.Clear(); lit.Clear(); resting.Clear();
            // Tali kekang membelokkan naga pulang di leash - 1, jadi musuh lebih jauh dari ini tak pernah tergigit
            // (review akhir Important 1): anggap "resting" supaya naga tidak terkunci padanya.
            float reach = leash - 1f + biteRadius;
            Vector2 anchor = Anchor;
            for (int k = 0; k < enemies.Count; k++)
            {
                var e = enemies[k];
                Vector2 p = e.transform.position;
                points.Add(p);
                lit.Add(LightFieldHost.Field.IsLit(p)); // naga tanpa cahaya aturan, jadi tidak menyingkap sasarannya
                resting.Add((restUntil.TryGetValue(e, out float until) && now < until) || Vector2.Distance(p, anchor) > reach);
            }
            int i = DragonTargeting.Pick(pos, points, lit, resting, litRange);
            return i >= 0 ? enemies[i] : null;
        }

        void Bite(float now)
        {
            if (target == null || !target.isActiveAndEnabled) return;
            if (Vector2.Distance(target.transform.position, pos) > biteRadius) return;
            restUntil[target] = now + restSeconds;
            target.TakeHit(new HitInfo(damage, Element.Fire, true, pos, cast.BurnDuration, cast.BurnDamagePerTick));
            FeedbackPlayer.Play(biteProfile, pos);
        }

        // Ruas hancur dari ekor ke kepala, lalu kepala meledak. true bila objek sudah dihancurkan.
        bool End(float since)
        {
            int n = segments != null ? segments.Length : 0;
            int gone = Mathf.Min(n, Mathf.FloorToInt(since / (endSeconds / Mathf.Max(1, n)) ));
            while (burstIndex < gone)
            {
                var s = segments[n - 1 - burstIndex];
                if (s != null)
                {
                    if (segmentBurst != null) Destroy(Instantiate(segmentBurst, s.transform.position, Quaternion.identity), 1f);
                    s.gameObject.SetActive(false);
                }
                if (burstIndex == 0 && tail != null) tail.gameObject.SetActive(false);
                burstIndex++;
            }
            if (since < endSeconds) return false;
            FeedbackPlayer.Play(endProfile, pos);
            Destroy(gameObject);
            return true;
        }

        Vector2 Along(float dist)
        {
            if (path.Count == 0) return pos;
            float need = dist;
            Vector2 prev = path[0];
            for (int i = 1; i < path.Count && need > 0f; i++)
            {
                float d = Vector2.Distance(prev, path[i]);
                if (d >= need) return Vector2.Lerp(prev, path[i], need / d);
                need -= d;
                prev = path[i];
            }
            return prev;
        }

        void Draw(float now)
        {
            Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            if (head != null)
            {
                head.position = pos;
                head.right = dir;
                head.localScale = new Vector3(1f, dir.x < 0f ? -1f : 1f, 1f); // jangan terbalik saat ke kiri
            }
            int n = segments != null ? segments.Length : 0;
            for (int i = 0; i < n; i++)
            {
                if (segments[i] == null) continue;
                Vector2 a = Along(segmentSpacing * (i + 1)), b = Along(segmentSpacing * (i + 2));
                Vector2 d = (a - b).sqrMagnitude > 1e-6f ? (a - b).normalized : dir;
                Vector2 normal = new Vector2(-d.y, d.x);
                a += normal * Mathf.Sin(now * 12f - i * 0.9f) * 0.08f; // tubuh berombak
                segments[i].transform.position = a;
                segments[i].transform.right = d;
            }
            if (legs != null)
                for (int k = 0; k < legs.Length && k < legSegments.Length * 2; k++)
                {
                    int seg = Mathf.Clamp(legSegments[k / 2], 0, Mathf.Max(0, n - 1));
                    if (legs[k] == null || n == 0) continue;
                    var s = segments[seg].transform;
                    float side = k % 2 == 0 ? 1f : -1f;
                    legs[k].position = s.position + s.up * side * 0.22f;
                    legs[k].rotation = s.rotation * Quaternion.Euler(0f, 0f, side * (75f + Mathf.Sin(now * 16f + k) * 20f));
                }
            if (tail != null && n > 0)
            {
                tail.position = segments[n - 1].transform.position;
                tail.right = segments[n - 1].transform.right;
            }
            if (whiskers != null)
                for (int w = 0; w < whiskers.Length; w++)
                {
                    if (whiskers[w] == null) continue;
                    float side = w == 0 ? 1f : -1f;
                    Vector2 nrm = new Vector2(-dir.y, dir.x) * side;
                    int count = whiskers[w].positionCount;
                    for (int j = 0; j < count; j++)
                    {
                        float k = j / (float)Mathf.Max(1, count - 1);
                        Vector2 p = pos + dir * (0.3f - k * 0.5f) + nrm * (0.12f + k * 0.25f + Mathf.Sin(now * 10f + j + side) * 0.05f);
                        whiskers[w].SetPosition(j, p);
                    }
                }
            if (targetMark != null)
            {
                bool show = flying && target != null;
                targetMark.SetActive(show);
                if (show) targetMark.transform.position = target.transform.position;
            }
        }
    }
}
