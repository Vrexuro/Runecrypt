using System.Collections;
using System.Linq;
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
            Vector2 at = GameObject.Find("RewardMarker(Clone)").transform.position;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, spawned);
            Assert.Less(at.y, -0.9f, "hadiah jatuh di depan peti, tidak menumpuk di atasnya");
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
            bool chestGone = chest == null;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, before, "tidak bangun karena didekati");
            Assert.AreEqual(1, after);
            Assert.IsTrue(chestGone, "peti berubah menjadi Mimik");
        }

        // Spec M5b §5: peti Mimik bergetar pelan sebelum dibuka; peti lain diam.
        [UnityTest]
        public IEnumerator MimicChest_Shivers_OthersStill()
        {
            yield return new EnterPlayMode();
            var mimicChest = Chest(ChestOutcome.Mimic);
            var reward = Chest(ChestOutcome.Reward);
            float maxMimic = 0f, maxReward = 0f;
            float end = Time.realtimeSinceStartup + 1.5f;
            while (Time.realtimeSinceStartup < end)
            {
                maxMimic = Mathf.Max(maxMimic, Mathf.Abs(Mathf.DeltaAngle(0f, mimicChest.transform.eulerAngles.z)));
                maxReward = Mathf.Max(maxReward, Mathf.Abs(Mathf.DeltaAngle(0f, reward.transform.eulerAngles.z)));
                yield return null;
            }
            yield return new ExitPlayMode();
            Assert.Greater(maxMimic, 1f, "peti Mimik bergetar");
            Assert.AreEqual(0f, maxReward, 1e-4f, "peti hadiah diam");
        }

        // Peti mini boss (spec 2026-12-16): isi peti milik ruangannya, supaya ikut tidur lewat RoomInstance.SetLive.
        static (Transform room, BossChest chest) ChestInRoom(ChestOutcome outcome)
        {
            var room = new GameObject("Room").transform;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/BossChest.prefab");
            var chest = Object.Instantiate(prefab, new Vector2(X, 0f), Quaternion.identity, room).GetComponent<BossChest>();
            chest.Init(outcome);
            return (room, chest);
        }

        [UnityTest]
        public IEnumerator Reward_BecomesChildOfRoom()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 3f, 0f));
            var (room, chest) = ChestInRoom(ChestOutcome.Reward);
            yield return null;
            chest.Interact(player);
            yield return null;
            yield return null;
            var relic = Object.FindFirstObjectByType<RelicPickup>();
            bool child = relic != null && relic.transform.parent == room;
            yield return new ExitPlayMode();
            Assert.IsTrue(child);
        }

        [UnityTest]
        public IEnumerator Mimic_StaysInRoom_AndChestNeverReturns()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 3f, 0f));
            var (room, chest) = ChestInRoom(ChestOutcome.Mimic);
            yield return null;
            chest.Interact(player);
            yield return null;
            yield return null;
            var mimic = Object.FindFirstObjectByType<Enemy>();
            bool child = mimic != null && mimic.transform.parent == room;
            foreach (Transform t in room) t.gameObject.SetActive(false);
            yield return null;
            foreach (Transform t in room) t.gameObject.SetActive(true);
            yield return null;
            int chests = Object.FindObjectsByType<BossChest>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            int mimics = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
            Vector2 from = mimic.transform.position;
            float end = Time.realtimeSinceStartup + 4f, moved = 0f;
            while (Time.realtimeSinceStartup < end && moved < 0.3f)
            {
                moved = Mathf.Max(moved, Vector2.Distance(from, mimic.transform.position));
                yield return null;
            }
            yield return new ExitPlayMode();
            Assert.IsTrue(child, "Mimik milik ruangan");
            Assert.AreEqual(0, chests, "peti yang menjadi Mimik tidak hidup lagi");
            Assert.AreEqual(1, mimics);
            Assert.GreaterOrEqual(moved, 0.3f, "Mimik tetap menyerang setelah pemain kembali");
        }

        // Pemain kembali lewat pintu yang sama dan ditaruh tepat di atas Mimik, saat layar masih memudar.
        [UnityTest]
        public IEnumerator Mimic_AfterRoomSlept_GivesPlayerAMoment()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 3f, 0f));
            var (room, chest) = ChestInRoom(ChestOutcome.Mimic);
            yield return null;
            chest.Interact(player);
            yield return Realtime(0.6f); // sedang melompat
            var mimic = Object.FindFirstObjectByType<Enemy>();
            var hop = mimic.GetComponent<HopBrain>();
            mimic.gameObject.SetActive(false);
            yield return null;
            bool markerAsleep = hop.MarkerShown;
            player.transform.position = new Vector2(X + 30f, 0f);
            yield return Realtime(1.5f);
            player.Health.Heal(player.Health.Max);
            player.transform.position = mimic.transform.position + new Vector3(0.3f, 0f);
            Physics2D.SyncTransforms();
            float before = player.Health.Current;
            mimic.gameObject.SetActive(true);
            yield return new WaitForFixedUpdate();
            yield return null;
            var phase = hop.Phase;
            yield return Realtime(0.35f);
            float after = player.Health.Current;
            yield return new ExitPlayMode();
            Assert.IsFalse(markerAsleep, "tanda pendaratan tidak tertinggal di ruangan kosong");
            Assert.AreEqual(HopPhase.Mark, phase, "serangan mulai lagi dari tandanya");
            Assert.AreEqual(before, after, "tidak terluka saat layar masih gelap");
        }

        [UnityTest]
        public IEnumerator MimicDrop_BecomesChildOfRoom()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 4f, 0f));
            var (room, chest) = ChestInRoom(ChestOutcome.Mimic);
            yield return null;
            chest.Interact(player);
            yield return null;
            FloorDirectorPlayModeTests.Kill(Object.FindFirstObjectByType<Enemy>());
            yield return null;
            yield return null;
            var relic = Object.FindFirstObjectByType<RelicPickup>();
            bool child = relic != null && relic.transform.parent == room;
            yield return new ExitPlayMode();
            Assert.IsTrue(child);
        }

        // Peti lebih besar dari benda lain: menempel di sudutnya pun kartu harus muncul.
        [UnityTest]
        public IEnumerator TouchingTheCorner_ShowsTheCard()
        {
            yield return new EnterPlayMode();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/BossChest.prefab");
            var chest = Object.Instantiate(prefab, new Vector2(X, 0f), Quaternion.identity).GetComponent<BossChest>();
            CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1f, -1.15f));
            yield return Realtime(0.3f);
            bool focused = InteractionService.Instance != null && InteractionService.Instance.Focused == chest;
            var card = Object.FindFirstObjectByType<PickupCard>();
            string words = string.Join("|", card.GetComponentsInChildren<UnityEngine.UI.Text>().Select(t => t.text));
            float cardBottom = card.transform.position.y, lidTop = chest.GetComponent<SpriteRenderer>().bounds.max.y;
            yield return new ExitPlayMode();
            Assert.IsTrue(focused);
            StringAssert.Contains("OPEN", words, "peti dibuka, bukan diambil");
            Assert.GreaterOrEqual(cardBottom, lidTop - 0.35f, "kartu tidak menutupi tutup peti"); // 5 piksel teratas sprite kosong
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
