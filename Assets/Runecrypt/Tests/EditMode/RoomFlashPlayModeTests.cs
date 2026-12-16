using System.Collections;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M3b Task 1 (Docs/plans/2026-12-01-m3b-sisi-petir.md): kilat ruangan Ledakan Cahaya.
    // Yang terlihat terang dan yang dihitung terang harus selalu sama (GDD §5.5).
    public class RoomFlashPlayModeTests
    {
        const float BaseIntensity = 0.1f, FlashIntensity = 0.9f, Fade = 0.4f;
        static readonly Color BaseColor = new Color(0.2f, 0.16f, 0.32f), FlashColor = new Color(0.85f, 0.82f, 1f);
        static readonly Vector2 DarkPoint = new Vector2(100f, 50f);

        internal static Light2D MakeFlash()
        {
            var lightGo = new GameObject("Global Light 2D");
            var light = lightGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = BaseIntensity;
            light.color = BaseColor;
            var go = new GameObject("RoomFlash");
            go.SetActive(false);
            var flash = go.AddComponent<RoomFlash>();
            var so = new SerializedObject(flash);
            so.FindProperty("globalLight").objectReferenceValue = light;
            so.FindProperty("flashIntensity").floatValue = FlashIntensity;
            so.FindProperty("fadeSeconds").floatValue = Fade;
            so.FindProperty("flashColor").colorValue = FlashColor;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(true);
            return light;
        }

        static IEnumerator WaitGameSeconds(float seconds)
        {
            float target = Time.time + seconds;
            float giveUp = Time.realtimeSinceStartup + seconds * 3f + 2f;
            while (Time.time < target && Time.realtimeSinceStartup < giveUp) yield return null;
        }

        static bool Lit() => LightFieldHost.Field.IsLit(DarkPoint);

        [UnityTest]
        public IEnumerator RoomFlash_LitDuringFlash_DarkAfter()
        {
            yield return new EnterPlayMode();
            var light = MakeFlash();
            yield return null;
            bool litBefore = Lit();
            RoomFlash.Trigger(1.5f);
            yield return null;
            bool litDuring = Lit();
            float during = light.intensity;
            Color duringColor = light.color;
            yield return WaitGameSeconds(1.6f);
            bool litAfter = Lit();
            float after = light.intensity;
            Color afterColor = light.color;
            yield return new ExitPlayMode();
            Assert.IsFalse(litBefore, "titik jauh gelap sebelum kilat");
            Assert.IsTrue(litDuring, "seluruh ruangan terang selama kilat");
            Assert.AreEqual(FlashIntensity, during, 1e-3f);
            Assert.IsFalse(litAfter, "gelap lagi setelah 1,5 dtk");
            Assert.AreEqual(BaseIntensity, after, 1e-4f, "Global Light kembali tepat ke nilai awal");
            Assert.AreEqual(FlashColor, duringColor, "warna terang, bukan ungu gelap Global Light (Build All)");
            Assert.AreEqual(BaseColor, afterColor, "warna kembali ke awal");
        }

        // Cutscene penutup menaikkan Global Light; tanpa kilat, komponen ini tidak boleh menariknya kembali.
        [UnityTest]
        public IEnumerator RoomFlash_Idle_LeavesGlobalLightAlone()
        {
            yield return new EnterPlayMode();
            var light = MakeFlash();
            yield return null;
            light.intensity = 1.1f;
            light.color = Color.yellow;
            yield return null;
            yield return null;
            float after = light.intensity;
            Color color = light.color;
            yield return new ExitPlayMode();
            Assert.AreEqual(1.1f, after, 1e-4f);
            Assert.AreEqual(Color.yellow, color);
        }

        [UnityTest]
        public IEnumerator RoomFlash_FadesDuringLastSeconds()
        {
            yield return new EnterPlayMode();
            var light = MakeFlash();
            yield return null;
            RoomFlash.Trigger(1.5f);
            yield return WaitGameSeconds(1.5f - Fade / 2f);
            float mid = light.intensity;
            bool litMid = Lit();
            yield return new ExitPlayMode();
            Assert.Greater(mid, BaseIntensity + 0.01f, "masih lebih terang dari awal");
            Assert.Less(mid, FlashIntensity - 0.01f, "sedang memudar");
            Assert.IsTrue(litMid, "selama pudar masih dihitung terang");
        }

        [UnityTest]
        public IEnumerator RoomFlash_OverlappingTriggers_TakeLongest_NoStacking()
        {
            yield return new EnterPlayMode();
            var light = MakeFlash();
            yield return null;
            RoomFlash.Trigger(1.5f);
            float max = 0f;
            float t0 = Time.time;
            bool second = false;
            float giveUp = Time.realtimeSinceStartup + 6f;
            while (Time.time < t0 + 1.4f && Time.realtimeSinceStartup < giveUp)
            {
                if (!second && Time.time >= t0 + 0.2f) { RoomFlash.Trigger(0.5f); second = true; }
                max = Mathf.Max(max, light.intensity);
                yield return null;
            }
            bool litAt14 = Lit();
            yield return WaitGameSeconds(0.25f);
            bool litAfter = Lit();
            yield return new ExitPlayMode();
            Assert.IsTrue(second);
            Assert.LessOrEqual(max, FlashIntensity + 1e-4f, "kecerahan tidak menumpuk");
            Assert.IsTrue(litAt14, "kilat pendek tidak memotong kilat panjang");
            Assert.IsFalse(litAfter, "berakhir di 1,5 dtk, bukan diperpanjang");
        }
    }
}
