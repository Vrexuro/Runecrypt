using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.Game
{
    // Satu langkah cutscene. Play berjalan dengan waktu nyata dan menjumlah unscaledDeltaTime per frame
    // (frame saat jeda tidak dihitung). Complete langsung menerapkan keadaan akhir, dipakai saat skip.
    [Serializable]
    public abstract class CutsceneStep
    {
        public abstract IEnumerator Play(CutsceneContext c);
        public abstract void Complete(CutsceneContext c);

        protected static IEnumerator Tween(float seconds, Action<float> apply)
        {
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                apply(seconds > 0f ? t / seconds : 1f);
                yield return null;
            }
            apply(1f);
        }
    }

    [Serializable] public class WaitStep : CutsceneStep
    {
        public float seconds = 1f;
        public override IEnumerator Play(CutsceneContext c) => Tween(seconds, _ => { });
        public override void Complete(CutsceneContext c) { }
    }

    // Beberapa langkah berjalan bersamaan (kamera bergerak sambil lampu naik); selesai saat yang terlama selesai.
    [Serializable] public class ParallelStep : CutsceneStep
    {
        [SerializeReference] public List<CutsceneStep> steps = new List<CutsceneStep>();
        public ParallelStep() { }
        public ParallelStep(params CutsceneStep[] together) { steps.AddRange(together); }
        public override IEnumerator Play(CutsceneContext c)
        {
            var running = steps.ConvertAll(s => s.Play(c));
            while (true)
            {
                running.RemoveAll(r => !r.MoveNext());
                if (running.Count == 0) yield break;
                yield return null;
            }
        }
        public override void Complete(CutsceneContext c) { foreach (var s in steps) s.Complete(c); }
    }

    [Serializable] public class LetterboxStep : CutsceneStep
    {
        public bool show = true;
        public float seconds = 0.4f;
        public override IEnumerator Play(CutsceneContext c)
        {
            float from = c.Player.Letterbox;
            return Tween(seconds, k => c.Player.Letterbox = Mathf.Lerp(from, show ? 1f : 0f, k));
        }
        public override void Complete(CutsceneContext c) => c.Player.Letterbox = show ? 1f : 0f;
    }

    [Serializable] public class FadeStep : CutsceneStep
    {
        public float toAlpha = 1f;
        public float seconds = 1f;
        public override IEnumerator Play(CutsceneContext c)
        {
            float from = c.Player.Fade;
            return Tween(seconds, k => c.Player.Fade = Mathf.Lerp(from, toAlpha, k));
        }
        public override void Complete(CutsceneContext c) => c.Player.Fade = toAlpha;
    }

    [Serializable] public class FlashStep : CutsceneStep
    {
        public float seconds = 0.15f;
        public override IEnumerator Play(CutsceneContext c) => Tween(seconds, k => c.Player.Flash = 1f - k);
        public override void Complete(CutsceneContext c) => c.Player.Flash = 0f;
    }

    [Serializable] public class ShakeStep : CutsceneStep
    {
        public float trauma = 0.6f;
        public override IEnumerator Play(CutsceneContext c) { c.Shake?.Add(trauma); yield break; }
        public override void Complete(CutsceneContext c) { }
    }

    // Kamera menuju titik dan tetap di sana sampai CameraReturnStep atau akhir cutscene.
    [Serializable] public class CameraPanStep : CutsceneStep
    {
        public string anchor;
        public float seconds = 1.5f;
        public override IEnumerator Play(CutsceneContext c)
        {
            if (c.Camera != null) c.Camera.FocusOn(c.Point(anchor), seconds);
            return Tween(seconds, _ => { });
        }
        public override void Complete(CutsceneContext c) { if (c.Camera != null) c.Camera.FocusOn(c.Point(anchor), 0f); }
    }

    [Serializable] public class CameraReturnStep : CutsceneStep
    {
        public float seconds = 0.8f;
        public override IEnumerator Play(CutsceneContext c)
        {
            if (c.Camera != null) c.Camera.ReleaseFocus(seconds);
            return Tween(seconds, _ => { });
        }
        public override void Complete(CutsceneContext c) { if (c.Camera != null) c.Camera.ReleaseFocus(0f); }
    }

    [Serializable] public class MoveActorStep : CutsceneStep
    {
        public string actor, anchor;
        public float seconds = 1f;
        public override IEnumerator Play(CutsceneContext c)
        {
            if (!c.Actors.TryGetValue(actor, out var go) || go == null) yield break;
            Vector3 from = go.transform.position, to = c.Point(anchor);
            yield return null; // posisi tujuan dibaca setelah frame pertama (aktor baru bisa saja baru dipindah)
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                Place(go, Vector3.Lerp(from, to, t / seconds));
                yield return null;
            }
            Place(go, to);
        }
        public override void Complete(CutsceneContext c)
        {
            if (c.Actors.TryGetValue(actor, out var go) && go != null) Place(go, c.Point(anchor));
        }
        static void Place(GameObject go, Vector3 p)
        {
            var body = go.GetComponent<Rigidbody2D>();
            if (body != null) body.position = p;
            go.transform.position = new Vector3(p.x, p.y, go.transform.position.z);
        }
    }

    [Serializable] public class SpriteSwapStep : CutsceneStep
    {
        public string actor;
        public Sprite sprite;
        public override IEnumerator Play(CutsceneContext c) { Complete(c); yield break; }
        public override void Complete(CutsceneContext c)
        {
            if (!c.Actors.TryGetValue(actor, out var go) || go == null) return;
            var sr = go.GetComponentInChildren<SpriteRenderer>();
            if (sr == null || sprite == null) return;
            if (sr.TryGetComponent<SpriteFlipbook>(out var book)) book.enabled = false; // kalau tidak, frame lamanya menimpa lagi
            sr.sprite = sprite;
        }
    }

    // Aktor muncul perlahan atau larut.
    [Serializable] public class ActorFadeStep : CutsceneStep
    {
        public string actor;
        public float alpha = 1f;
        public float seconds = 0.5f;
        public override IEnumerator Play(CutsceneContext c)
        {
            float from = c.Actors.TryGetValue(actor, out var go) && go != null && go.TryGetComponent<SpriteRenderer>(out var sr) ? sr.color.a : alpha;
            return Tween(seconds, k => Set(c, Mathf.Lerp(from, alpha, k)));
        }
        public override void Complete(CutsceneContext c) => Set(c, alpha);
        void Set(CutsceneContext c, float a)
        {
            if (!c.Actors.TryGetValue(actor, out var go) || go == null || !go.TryGetComponent<SpriteRenderer>(out var sr)) return;
            var color = sr.color;
            color.a = a;
            sr.color = color;
        }
    }

    // Aktor bergetar makin cepat dan makin lebar, lalu tegak lagi.
    [Serializable] public class ActorShakeStep : CutsceneStep
    {
        public string actor;
        public float seconds = 1f, degrees = 6f;
        public override IEnumerator Play(CutsceneContext c) =>
            Tween(seconds, k => Tilt(c, k < 1f ? Mathf.Sin(k * k * seconds * 60f) * degrees * Mathf.Lerp(0.25f, 1f, k) : 0f));
        public override void Complete(CutsceneContext c) => Tilt(c, 0f);
        void Tilt(CutsceneContext c, float z)
        {
            if (c.Actors.TryGetValue(actor, out var go) && go != null) go.transform.localRotation = Quaternion.Euler(0f, 0f, z);
        }
    }

    [Serializable] public class ActorActiveStep : CutsceneStep
    {
        public string actor;
        public bool active = true;
        public override IEnumerator Play(CutsceneContext c) { Complete(c); yield break; }
        public override void Complete(CutsceneContext c)
        {
            if (c.Actors.TryGetValue(actor, out var go) && go != null) go.SetActive(active);
        }
    }

    [Serializable] public class LightTweenStep : CutsceneStep
    {
        public string light;
        public float intensity = 1f;
        public Color color = Color.white;
        public float seconds = 1f;
        public override IEnumerator Play(CutsceneContext c)
        {
            if (!c.Lights.TryGetValue(light, out var l) || l == null) yield break;
            float fromI = l.intensity;
            Color fromC = l.color;
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                l.intensity = Mathf.Lerp(fromI, intensity, t / seconds);
                l.color = Color.Lerp(fromC, color, t / seconds);
                yield return null;
            }
            Complete(c);
        }
        public override void Complete(CutsceneContext c)
        {
            if (!c.Lights.TryGetValue(light, out var l) || l == null) return;
            l.intensity = intensity;
            l.color = color;
        }
    }

    // Aliran potongan dari satu titik ke titik lain: berangkat satu per satu, melengkung, lalu mengecil masuk ke tujuan.
    // Tanpa tujuan: semua memancar keluar dari titik asal. Dihapus di akhir langkah.
    [Serializable] public class ParticlesStep : CutsceneStep
    {
        public string prefab, from, to;
        public float seconds = 2f;
        [NonSerialized] GameObject live;
        public override IEnumerator Play(CutsceneContext c)
        {
            if (!c.Prefabs.TryGetValue(prefab, out var p) || p == null) yield break;
            Vector3 a = c.Point(from), b = string.IsNullOrEmpty(to) ? a : c.Point(to);
            live = UnityEngine.Object.Instantiate(p, a, Quaternion.identity);
            int n = live.transform.childCount;
            var offsets = new Vector3[n];
            for (int i = 0; i < n; i++) offsets[i] = live.transform.GetChild(i).localPosition;
            for (float t = 0f; t < seconds && live != null; t += Time.unscaledDeltaTime)
            {
                for (int i = 0; i < n; i++)
                {
                    var part = live.transform.GetChild(i);
                    if (a == b) // pancaran: tiap gumpalan punya kecepatan sendiri, terangkat, lalu menipis
                    {
                        float u = t / seconds, reach = 1f + (1f + i * 7 % 5) * u;
                        part.localPosition = offsets[i] * reach + Vector3.up * u * u * 1.5f;
                        part.localScale = Vector3.one * Mathf.Lerp(1.6f, 0f, u * u);
                        continue;
                    }
                    float k = Mathf.Clamp01((t / seconds - Spread * i / n) / (1f - Spread));
                    Vector3 path = Vector3.Lerp(a + offsets[i], b, k * k);
                    Vector3 side = Vector3.Cross((b - a).normalized, Vector3.forward) * (i % 2 == 0 ? Arc : -Arc);
                    part.position = path + side * Mathf.Sin(k * Mathf.PI);
                    part.Rotate(0f, 0f, Spin * Time.unscaledDeltaTime);
                    part.localScale = Vector3.one * (k < 1f ? 1f - 0.5f * k : 0f);
                }
                yield return null;
            }
            Complete(c);
        }
        const float Spread = 0.5f, Arc = 0.9f, Spin = 200f; // bagian waktu untuk jeda berangkat; lengkung (petak); putaran (derajat/dtk)
        public override void Complete(CutsceneContext c)
        {
            if (live != null) UnityEngine.Object.Destroy(live);
            live = null;
        }
    }

    // Satu baris dialog: huruf muncul 35/dtk; tekan sekali menampilkan seluruh baris; lalu ditahan holdSeconds.
    [Serializable] public class ShowLineStep : CutsceneStep
    {
        public const float CharsPerSecond = 35f;
        public string speaker;
        [TextArea] public string text;
        public Sprite portrait;
        public float holdSeconds = 2f;
        public override IEnumerator Play(CutsceneContext c)
        {
            float shown = 0f;
            yield return null;
            while (shown < text.Length)
            {
                if (c.Player.TapThisFrame) shown = text.Length;
                else shown += Time.unscaledDeltaTime * CharsPerSecond;
                c.Player.ShowLine(speaker, text.Substring(0, Mathf.Min(text.Length, (int)shown)), portrait);
                yield return null;
            }
            for (float t = 0f; t < holdSeconds && !c.Player.TapThisFrame; t += Time.unscaledDeltaTime) yield return null;
            c.Player.HideLine();
        }
        public override void Complete(CutsceneContext c) => c.Player.HideLine();
    }

    [Serializable] public class ShowTitleStep : CutsceneStep
    {
        public string title;
        public float seconds = 2f;
        public override IEnumerator Play(CutsceneContext c)
        {
            c.Player.ShowTitle(title);
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime) yield return null;
            c.Player.ShowTitle(null);
        }
        public override void Complete(CutsceneContext c) => c.Player.ShowTitle(null);
    }

    [Serializable] public class SfxStep : CutsceneStep
    {
        public AudioClip clip;
        public float volume = 1f;
        public override IEnumerator Play(CutsceneContext c)
        {
            FeedbackPlayer.PlayClip(clip, volume);
            yield break;
        }
        public override void Complete(CutsceneContext c) { }
    }

    // Event bernama untuk FinaleDirector (munculkan boss, bebaskan guru, nyalakan tungku). Tetap dipanggil saat skip.
    [Serializable] public class InvokeStep : CutsceneStep
    {
        public string key;
        public override IEnumerator Play(CutsceneContext c) { c.Invoke(key); yield break; }
        public override void Complete(CutsceneContext c) => c.Invoke(key);
    }
}
