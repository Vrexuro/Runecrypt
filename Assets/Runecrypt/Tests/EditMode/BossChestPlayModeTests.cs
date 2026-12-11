using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5b Task 4: peti boss dibuka dengan Interact; Hadiah, Mimik, atau Kutukan Redup (spec M5b §5).
    public class BossChestPlayModeTests
    {
        const float X = 600f;

        static IEnumerator Realtime(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        static CurseDefinition Curse()
        {
            var c = ScriptableObject.CreateInstance<CurseDefinition>();
            c.displayName = "DIMMING CURSE";
            c.lightFactor = 0.8f;
            return c;
        }

        static BossChest Chest(ChestOutcome outcome, GameObject reward = null, Enemy mimic = null, CurseDefinition curse = null)
        {
            var chest = new GameObject("BossChest").AddComponent<BossChest>();
            chest.transform.position = new Vector2(X, 0f);
            chest.Init(outcome, reward, mimic, curse ?? Curse());
            return chest;
        }

        [UnityTest]
        public IEnumerator Reward_SpawnsRewardPrefab()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1f, 0f));
            var reward = new GameObject("RewardMarker");
            reward.SetActive(false);
            var chest = Chest(ChestOutcome.Reward, reward);
            yield return null;
            chest.Interact(player);
            yield return null;
            int spawned = Count("RewardMarker(Clone)");
            yield return new ExitPlayMode();
            Assert.AreEqual(1, spawned);
        }

        [UnityTest]
        public IEnumerator Mimic_WakesOnlyOnInteract()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 0.5f, 0f));
            var mimic = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Mimik.prefab").GetComponent<Enemy>();
            var chest = Chest(ChestOutcome.Mimic, null, mimic);
            yield return Realtime(1f);
            int before = Count("Mimik(Clone)");
            chest.Interact(player);
            yield return null;
            int after = Count("Mimik(Clone)");
            bool chestGone = !chest.gameObject.activeSelf;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, before, "tidak bangun karena didekati");
            Assert.AreEqual(1, after);
            Assert.IsTrue(chestGone, "peti berubah menjadi Mimik");
        }

        [UnityTest]
        public IEnumerator Curse_DimsAndShowsIcon()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1f, 0f));
            var hud = new GameObject("Hud").AddComponent<HudView>();
            var chest = Chest(ChestOutcome.Curse);
            yield return null;
            chest.Interact(player);
            yield return null;
            float scale = player.LightRadiusScale;
            bool icon = hud.CurseShown;
            bool active = CurseState.Active != null;
            yield return new ExitPlayMode();
            Assert.AreEqual(0.8f, scale, 1e-4f);
            Assert.IsTrue(icon);
            Assert.IsTrue(active);
        }

        [UnityTest]
        public IEnumerator Interact_OnlyOnce()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1f, 0f));
            var reward = new GameObject("RewardOnce");
            reward.SetActive(false);
            var chest = Chest(ChestOutcome.Reward, reward);
            yield return null;
            bool before = chest.CanInteract;
            chest.Interact(player);
            chest.Interact(player);
            yield return null;
            bool after = chest.CanInteract;
            int spawned = Count("RewardOnce(Clone)");
            yield return new ExitPlayMode();
            Assert.IsTrue(before);
            Assert.IsFalse(after);
            Assert.AreEqual(1, spawned);
        }

        [UnityTest]
        public IEnumerator Card_IsSealedChest()
        {
            yield return new EnterPlayMode();
            var chest = Chest(ChestOutcome.Curse);
            yield return null;
            var card = chest.Card;
            yield return new ExitPlayMode();
            Assert.AreEqual("SEALED CHEST", card.Title);
            Assert.AreEqual("Reward or ruin.", card.Body);
        }

        static int Count(string name)
        {
            int n = 0;
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (t.name == name) n++;
            return n;
        }
    }
}
