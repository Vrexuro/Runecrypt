using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Efek ambil bertingkat (spec Pickup §5.5). Scene test kosong; objek di x ≥ 100.
    public class PickupFxPlayModeTests
    {
        const float X = 100f;

        static HudView Hud() => new GameObject("Hud").AddComponent<HudView>();

        static Sprite Icon()
        {
            var tex = new Texture2D(16, 16);
            return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        static RelicPickup Relic(Vector2 pos)
        {
            var r = InteractionPlayModeTests.Relic("Obsidian Fang", pos);
            r.Relic.icon = Icon();
            r.Relic.description = "Fire rate +20%";
            return r;
        }

        static IEnumerator Real(float seconds, System.Action each = null)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) { each?.Invoke(); yield return null; }
        }

        [UnityTest]
        public IEnumerator Heart_TakePulsesHudAndShowsPlusOne()
        {
            yield return new EnterPlayMode();
            var hud = Hud();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            p.Health.TakeDamage(2f); // 4/6: hati ke-3 (indeks 2) yang terisi
            var heart = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/HeartPickup.prefab"),
                new Vector2(X, 0f), Quaternion.identity).GetComponent<HeartPickup>();
            heart.Launch(new Vector2(X, 0f), Vector2.zero);
            float guard = Time.realtimeSinceStartup + 3f;
            while (p.Health.Current < 5f && Time.realtimeSinceStartup < guard) yield return null;
            float maxScale = 0f, maxPlus = 0f;
            yield return Real(0.25f, () => { maxScale = Mathf.Max(maxScale, hud.HeartScale(2)); maxPlus = Mathf.Max(maxPlus, hud.PlusOneAlpha); });
            yield return Real(0.4f);
            float settled = hud.HeartScale(2);
            yield return new ExitPlayMode();
            Assert.That(maxScale, Is.InRange(1.1f, 1.31f), "ikon hati HUD membesar ±1,3×");
            Assert.Greater(maxPlus, 0.5f, "teks +1 tampil");
            Assert.AreEqual(1f, settled, 1e-3f, "kembali ke ukuran semula");
        }

        [UnityTest]
        public IEnumerator Skill_TakeShowsBannerAndHitStop()
        {
            yield return new EnterPlayMode();
            var fx = new GameObject("Feedback");
            fx.AddComponent<HitStop>();
            fx.AddComponent<FeedbackPlayer>();
            var hud = Hud();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            var s = ScriptableObject.CreateInstance<SkillDefinition>();
            s.displayName = "Ember Disc";
            s.icon = Icon();
            var go = new GameObject("SkillPickup");
            go.transform.position = new Vector2(X + 0.5f, 0f);
            var pickup = go.AddComponent<SkillPickup>();
            pickup.Init(s);
            var take = ScriptableObject.CreateInstance<FeedbackProfile>();
            take.hitStop = 0.06f;
            var so = new SerializedObject(pickup);
            so.FindProperty("takeProfile").objectReferenceValue = take;
            so.ApplyModifiedPropertiesWithoutUndo();
            yield return null; yield return null;
            InteractionService.Instance.TryInteract();
            SlotChooser.Instance.Choose(0);
            float stopped = Time.timeScale;
            string banner = hud.ItemBannerText;
            int flying = hud.FlyingIcons;
            yield return Real(0.2f);
            float resumed = Time.timeScale;
            float bannerMid = hud.ItemBannerAlpha;
            yield return Real(1.8f);
            float bannerEnd = hud.ItemBannerAlpha;
            int flyingEnd = hud.FlyingIcons;
            GamePause.IsPaused = false; Time.timeScale = 1f;
            yield return new ExitPlayMode();
            Assert.AreEqual(0f, stopped, "hit-stop 60 ms setelah memilih");
            Assert.AreEqual(1f, resumed, "waktu jalan lagi");
            StringAssert.Contains("Ember Disc", banner);
            Assert.AreEqual(1f, bannerMid, 1e-3f, "banner tampil 1,2 dtk");
            Assert.AreEqual(0f, bannerEnd, 1e-3f, "banner hilang");
            Assert.AreEqual(1, flying, "ikon terbang ke slot");
            Assert.AreEqual(0, flyingEnd);
        }

        [UnityTest]
        public IEnumerator Relic_PoseBlocksInputThenReleases()
        {
            yield return new EnterPlayMode();
            var hud = Hud();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            Relic(new Vector2(X + 0.5f, 0f));
            yield return null; yield return null;
            InteractionService.Instance.TryInteract();
            bool posing = p.InPose;
            string banner = hud.ItemBannerText;
            yield return HeartPickupPlayModeTests.WaitScaled(0.8f);
            bool after = p.InPose;
            yield return new ExitPlayMode();
            Assert.IsTrue(posing, "pose mengangkat: input mati");
            StringAssert.Contains("Obsidian Fang", banner);
            StringAssert.Contains("Fire rate +20%", banner, "banner relic memuat efek");
            Assert.IsFalse(after, "input kembali setelah 0,7 dtk");
        }

        [UnityTest]
        public IEnumerator Relic_PoseSkippableAfter300ms()
        {
            yield return new EnterPlayMode();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            Relic(new Vector2(X + 0.5f, 0f));
            yield return null; yield return null;
            InteractionService.Instance.TryInteract();
            p.TrySkipPose();
            bool early = p.InPose;
            yield return HeartPickupPlayModeTests.WaitScaled(0.35f);
            p.TrySkipPose();
            bool skipped = !p.InPose;
            yield return new ExitPlayMode();
            Assert.IsTrue(early, "belum bisa dilewati sebelum 0,3 dtk");
            Assert.IsTrue(skipped, "bisa dilewati setelah 0,3 dtk");
        }

        [UnityTest]
        public IEnumerator Relic_LightWidenKeepsRuleRadius()
        {
            yield return new EnterPlayMode();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            var lightGo = new GameObject("Light");
            lightGo.transform.SetParent(p.transform, false);
            var light = lightGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            var source = lightGo.AddComponent<LightSourceBehaviour>();
            var so = new SerializedObject(p);
            so.FindProperty("lightSource").objectReferenceValue = source;
            so.ApplyModifiedPropertiesWithoutUndo();
            Relic(new Vector2(X + 0.5f, 0f));
            yield return null; yield return null;
            InteractionService.Instance.TryInteract();
            float rule = source.Radius, maxVisual = 0f, maxRule = 0f;
            yield return Real(0.4f, () => { maxVisual = Mathf.Max(maxVisual, light.pointLightOuterRadius); maxRule = Mathf.Max(maxRule, source.Radius); });
            yield return HeartPickupPlayModeTests.WaitScaled(0.8f);
            float visualAfter = light.pointLightOuterRadius;
            yield return new ExitPlayMode();
            Assert.Greater(maxVisual, rule * 1.2f, "cahaya pemain melebar sesaat");
            Assert.AreEqual(rule, maxRule, 1e-4f, "radius aturan cahaya tidak berubah");
            Assert.AreEqual(rule, visualAfter, 1e-3f, "kembali ke radius aturan");
        }

        // Review Focus 4: pindah ruangan saat pose/banner/ikon terbang aktif -> semuanya selesai.
        [UnityTest]
        public IEnumerator Fx_ClearedOnRoomChange()
        {
            yield return new EnterPlayMode();
            var d = FloorDirectorPlayModeTests.Make();
            var hud = Hud();
            yield return null;
            var treasure = FloorDirectorPlayModeTests.FirstOf(d, RoomKind.Treasure);
            d.EnterRoom(treasure, DoorSide.Up);
            yield return FloorDirectorPlayModeTests.Until(() => d.Current == treasure && !d.Transitioning);
            var relic = Object.FindFirstObjectByType<RelicPickup>();
            var p = PlayerController.Instance;
            p.transform.position = relic.transform.position;
            yield return null; yield return null;
            InteractionService.Instance.TryInteract();
            bool posing = p.InPose;
            float bannerBefore = hud.ItemBannerAlpha;
            d.EnterRoom(d.Layout.Start, DoorSide.Up);
            yield return FloorDirectorPlayModeTests.Until(() => d.Current == d.Layout.Start && !d.Transitioning);
            bool posingAfter = p.InPose;
            float bannerAfter = hud.ItemBannerAlpha;
            int flying = hud.FlyingIcons;
            yield return new ExitPlayMode();
            Assert.IsTrue(posing);
            Assert.AreEqual(1f, bannerBefore, 1e-3f);
            Assert.IsFalse(posingAfter, "pose berakhir saat pindah ruangan");
            Assert.AreEqual(0f, bannerAfter, 1e-3f, "banner hilang");
            Assert.AreEqual(0, flying, "ikon terbang dibersihkan");
        }
        // Minor review pickup: pose relic membatalkan skill yang ditahan (lepas tombol selama pose tidak tercatat).
        [UnityTest]
        public IEnumerator Relic_PoseCancelsHeldSkill()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            var template = new GameObject("HeldFx");
            template.SetActive(false);
            var fx = template.AddComponent<TestSkillEffect>();
            fx.held = true;
            fx.move = 0.5f;
            var s = ScriptableObject.CreateInstance<SkillDefinition>();
            s.effectPrefab = template;
            p.Skills.TryAdd(s);
            Relic(new Vector2(X + 0.5f, 0f));
            yield return null; yield return null;
            p.PressSkill(0, Time.time);
            InteractionService.Instance.TryInteract();
            int cancelled = TestSkillEffect.Cancelled;
            float move = p.MoveMultiplier;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, cancelled);
            Assert.AreEqual(1f, move, 1e-4f);
        }

        // Minor review pickup: melewati pose juga mengakhiri kebal dari pose.
        [UnityTest]
        public IEnumerator Relic_SkipEndsInvulnerability()
        {
            yield return new EnterPlayMode();
            var p = InteractionPlayModeTests.Player(new Vector2(X, 0f));
            Relic(new Vector2(X + 0.5f, 0f));
            yield return null; yield return null;
            InteractionService.Instance.TryInteract();
            yield return HeartPickupPlayModeTests.WaitScaled(0.35f);
            p.TrySkipPose();
            p.TakeHit(new HitInfo(1f, Element.None, false, p.transform.position));
            float hp = p.Health.Current;
            yield return new ExitPlayMode();
            Assert.AreEqual(5f, hp, 1e-4f, "setelah dilewati, pukulan kena lagi");
        }
    }
}
