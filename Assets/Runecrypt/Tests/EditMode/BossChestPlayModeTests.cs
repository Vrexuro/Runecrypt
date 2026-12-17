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
            chest.ConfigureCutscenes(null, null, null); // tes di bawah menguji pembukaan langsung
            return (room, chest);
        }

        // --- M5c-2: peti dibuka lewat cutscene ---

        static CutsceneDefinition Scene(float before)
        {
            var d = ScriptableObject.CreateInstance<CutsceneDefinition>();
            d.id = "chest_test";
            d.tapToSkip = true;
            d.steps = new System.Collections.Generic.List<CutsceneStep>
            {
                new LightTweenStep { light = "player", intensity = 0.1f, color = Color.red, seconds = 0f },
                new WaitStep { seconds = before },
                new InvokeStep { key = "open" },
                new InvokeStep { key = "result" },
            };
            return d;
        }

        static int Results(ChestOutcome o) => o switch
        {
            ChestOutcome.Mimic => Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length,
            ChestOutcome.Curse => CurseState.Active != null ? 1 : 0,
            _ => Object.FindObjectsByType<RelicPickup>(FindObjectsSortMode.None).Length,
        };

        // skip: sekali tekan setelah jeda pengaman. pause: buka dan tutup jeda di tengahnya.
        static IEnumerator OpenWithCutscene(ChestOutcome outcome, bool skip, bool pause)
        {
            yield return new EnterPlayMode();
            CurseState.ResetStatics();
            int curses = 0;
            CurseState.Changed += () => curses++;
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 3f, 0f));
            var menu = new GameObject("PauseMenu").AddComponent<PauseMenu>();
            var lamp = player.GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>();
            float lit = lamp != null ? lamp.intensity : 0f;
            var (_, chest) = ChestInRoom(outcome);
            var def = Scene(skip ? 10f : 0.8f);
            chest.ConfigureCutscenes(def, def, def);
            yield return null;
            CutscenePlayer.SkipHeldOverride = false;
            CutscenePlayer.TapOverride = false;
            chest.Interact(player);
            chest.Interact(player);
            yield return null;
            bool playing = CutscenePlayer.IsPlaying;
            int early = Results(outcome);
            if (pause)
            {
                menu.Open();
                yield return Realtime(1f);
                early += Results(outcome);
                menu.Close();
            }
            if (skip)
            {
                yield return Realtime(CutscenePlayer.SkipGuard + 0.1f);
                CutscenePlayer.TapOverride = true;
                yield return null;
                yield return null;
                CutscenePlayer.TapOverride = false;
            }
            float end = Time.realtimeSinceStartup + 3f;
            while (CutscenePlayer.IsPlaying && Time.realtimeSinceStartup < end) yield return null;
            bool done = !CutscenePlayer.IsPlaying;
            yield return null;
            yield return null;
            int results = Results(outcome);
            float after = lamp != null ? lamp.intensity : 0f;
            bool chestThere = Object.FindObjectsByType<BossChest>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length == 1;
            yield return new ExitPlayMode();
            Assert.IsTrue(playing);
            Assert.AreEqual(0, early, "isi tidak keluar sebelum cutscene selesai");
            Assert.IsTrue(done);
            Assert.AreEqual(1, results);
            if (outcome == ChestOutcome.Curse) Assert.AreEqual(1, curses, "kutukan berlaku sekali");
            Assert.AreEqual(outcome != ChestOutcome.Mimic, chestThere);
            Assert.AreEqual(lit, after, 1e-3f, "cahaya pemain kembali");
        }

        [UnityTest] public IEnumerator Chest_Cutscene_GivesResultOnce_Watched_Reward() => OpenWithCutscene(ChestOutcome.Reward, false, false);
        [UnityTest] public IEnumerator Chest_Cutscene_GivesResultOnce_Watched_Mimic() => OpenWithCutscene(ChestOutcome.Mimic, false, false);
        [UnityTest] public IEnumerator Chest_Cutscene_GivesResultOnce_Watched_Curse() => OpenWithCutscene(ChestOutcome.Curse, false, false);
        [UnityTest] public IEnumerator Chest_Cutscene_GivesResultOnce_Skipped_Reward() => OpenWithCutscene(ChestOutcome.Reward, true, false);
        [UnityTest] public IEnumerator Chest_Cutscene_GivesResultOnce_Skipped_Mimic() => OpenWithCutscene(ChestOutcome.Mimic, true, false);
        [UnityTest] public IEnumerator Chest_Cutscene_GivesResultOnce_Skipped_Curse() => OpenWithCutscene(ChestOutcome.Curse, true, false);
        [UnityTest] public IEnumerator Chest_Cutscene_PauseThenResume_GivesResultOnce() => OpenWithCutscene(ChestOutcome.Reward, false, true);

        // Aset sebenarnya, dilewati di tengah: radius mengecil karena kutukan, terangnya kembali.
        [UnityTest]
        public IEnumerator CurseCutscene_Skipped_RestoresPlayerLight()
        {
            yield return new EnterPlayMode();
            CurseState.ResetStatics();
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Player.prefab");
            var player = Object.Instantiate(playerPrefab, new Vector2(X + 3f, 0f), Quaternion.identity).GetComponent<PlayerController>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/BossChest.prefab");
            var chest = Object.Instantiate(prefab, new Vector2(X, 0f), Quaternion.identity).GetComponent<BossChest>();
            chest.Init(ChestOutcome.Curse);
            yield return null;
            yield return null;
            var lamp = player.Lamp;
            float lit = lamp.intensity, radius = lamp.pointLightOuterRadius;
            CutscenePlayer.SkipHeldOverride = false;
            CutscenePlayer.TapOverride = false;
            chest.Interact(player);
            yield return Realtime(1.6f);
            float during = lamp.intensity;
            bool playing = CutscenePlayer.IsPlaying;
            CutscenePlayer.TapOverride = true;
            yield return null;
            yield return null;
            CutscenePlayer.TapOverride = false;
            yield return null;
            yield return null;
            float after = lamp.intensity, small = lamp.pointLightOuterRadius;
            yield return new ExitPlayMode();
            Assert.IsTrue(playing);
            Assert.Less(during, lit * 0.8f, "cahaya pemain sempat tersedot");
            Assert.AreEqual(lit, after, 1e-3f);
            Assert.AreEqual(radius * 0.8f, small, 1e-2f);
        }

        [UnityTest]
        public IEnumerator Chest_WithoutCutscene_OpensImmediately()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 3f, 0f));
            var (_, chest) = ChestInRoom(ChestOutcome.Curse);
            CurseState.ResetStatics();
            yield return null;
            chest.Interact(player);
            bool cursed = CurseState.Active != null, playing = CutscenePlayer.IsPlaying;
            yield return new ExitPlayMode();
            Assert.IsTrue(cursed);
            Assert.IsFalse(playing);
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
