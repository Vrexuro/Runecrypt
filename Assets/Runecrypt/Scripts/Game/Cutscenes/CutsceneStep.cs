using System;
using System.Collections;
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
            if (sr != null && sprite != null) sr.sprite = sprite;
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

    // Efek dari satu titik ke titik lain (serap atau pancar); dihapus di akhir langkah.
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
            for (float t = 0f; t < seconds && live != null; t += Time.unscaledDeltaTime)
            {
                live.transform.position = Vector3.Lerp(a, b, t / seconds);
                yield return null;
            }
            Complete(c);
        }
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
        public float holdSeconds = 2f;
        public override IEnumerator Play(CutsceneContext c)
        {
            float shown = 0f;
            yield return null;
            while (shown < text.Length)
            {
                if (c.Player.TapThisFrame) shown = text.Length;
                else shown += Time.unscaledDeltaTime * CharsPerSecond;
                c.Player.ShowLine(speaker, text.Substring(0, Mathf.Min(text.Length, (int)shown)));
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
            if (clip != null) AudioSource.PlayClipAtPoint(clip, c.Camera != null ? c.Camera.transform.position : Vector3.zero, volume);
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
