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
    // M3s2 Task 2: infrastruktur efek skill (spec Efek Skill §5.3). Scene test kosong: objek di x >= 1500.
    public class SkillInfraPlayModeTests
    {
        const float X = 1500f;

        static SkillDefinition HeldTestSkill()
        {
            var template = new GameObject("SkillTemplate");
            template.SetActive(false);
            template.AddComponent<TestSkillEffect>().held = true;
            var def = ScriptableObject.CreateInstance<SkillDefinition>();
            def.displayName = "UjiTahan";
            def.cooldown = 1f;
            def.effectPrefab = template;
            return def;
        }

        [UnityTest]
        public IEnumerator Hold_CalledEachFrameWithGrowingHeldSeconds()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            player.Skills.TryAdd(HeldTestSkill());
            player.PressSkill(0, Time.time);
            yield return SkillPlayModeTests.WaitGameSeconds(0.3f);
            int holds = TestSkillEffect.HoldCount;
            float heldSeconds = TestSkillEffect.Last.HeldSeconds;
            yield return new ExitPlayMode();
            Assert.GreaterOrEqual(holds, 5, "Hold dipanggil tiap frame");
            Assert.Greater(heldSeconds, 0.2f, "HeldSeconds terbaru");
        }

        [UnityTest]
        public IEnumerator Cast_TargetDefaultsToAimTimes4_5()
        {
            yield return new EnterPlayMode();
            TestSkillEffect.ResetCounts();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            player.Skills.TryAdd(HeldTestSkill());
            player.PressSkill(0, Time.time);
            var c = TestSkillEffect.Last;
            yield return new ExitPlayMode();
            Assert.AreEqual(c.Origin + c.Aim * 4.5f, c.Target, "tanpa mouse: Origin + Aim * 4,5");
        }

        [UnityTest]
        public IEnumerator EmberPatch_LightsNearbyPointThenExpires()
        {
            yield return new EnterPlayMode();
            var prefab = AssetDatabase.LoadAssetAtPath<EmberPatch>("Assets/Runecrypt/Prefabs/EmberPatch.prefab");
            Assert.IsNotNull(prefab, "prefab EmberPatch");
            var patch = Object.Instantiate(prefab, new Vector3(X + 10f, 0f), Quaternion.identity);
            patch.Init(0.5f);
            yield return null;
            bool near = LightFieldHost.Field.IsLit(new Vector2(X + 11f, 0f));
            bool far = LightFieldHost.Field.IsLit(new Vector2(X + 12f, 0f));
            yield return SkillPlayModeTests.WaitGameSeconds(0.7f);
            bool gone = patch == null;
            bool after = LightFieldHost.Field.IsLit(new Vector2(X + 11f, 0f));
            yield return new ExitPlayMode();
            Assert.IsTrue(near, "1 tile: terang (radius 1,5)");
            Assert.IsFalse(far, "2 tile: gelap");
            Assert.IsTrue(gone, "hilang setelah umurnya");
            Assert.IsFalse(after, "padam");
        }

        static PlayerPose MakePose(out Transform body, out Transform hand)
        {
            var root = new GameObject("PoseRoot");
            root.transform.position = new Vector3(X + 20f, 0f);
            body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);
            body.gameObject.AddComponent<SpriteRenderer>();
            var h = new GameObject("Hand");
            h.transform.SetParent(body, false);
            var sr = h.AddComponent<SpriteRenderer>();
            var light = h.AddComponent<Light2D>();
            hand = h.transform;
            var pose = root.AddComponent<PlayerPose>();
            pose.Wire(body, sr, light);
            return pose;
        }

        [UnityTest]
        public IEnumerator PlayerPose_KickReturnsToNeutral()
        {
            yield return new EnterPlayMode();
            var pose = MakePose(out var body, out _);
            pose.Kick(new Vector2(2f, 0f), 1f, 0.1f);
            float x0 = body.localPosition.x, sx0 = body.localScale.x;
            yield return SkillPlayModeTests.WaitGameSeconds(0.2f);
            Vector3 p = body.localPosition, s = body.localScale;
            yield return new ExitPlayMode();
            Assert.AreEqual(2f / 16f, x0, 1e-4f, "geser 2 px");
            Assert.Greater(sx0, 1f, "memampat melebar");
            Assert.AreEqual(0f, p.x, 1e-4f, "kembali netral");
            Assert.AreEqual(1f, s.x, 1e-4f);
            Assert.AreEqual(1f, s.y, 1e-4f);
        }

        [UnityTest]
        public IEnumerator PlayerPose_RaisedHandAboveHead()
        {
            yield return new EnterPlayMode();
            var pose = MakePose(out _, out var hand);
            pose.SetHand(HandPose.Raised, 1f);
            bool raisedActive = hand.gameObject.activeSelf;
            float y = hand.localPosition.y;
            pose.SetHand(HandPose.Hidden, 0f);
            bool hiddenActive = hand.gameObject.activeSelf;
            yield return new ExitPlayMode();
            Assert.IsTrue(raisedActive);
            Assert.Greater(y, 0.5f, "di atas kepala");
            Assert.IsFalse(hiddenActive);
        }
    }
}
