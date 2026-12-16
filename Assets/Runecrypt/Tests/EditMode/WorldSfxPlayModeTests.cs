using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5c-1 Task 9: bunyi pemain, dunia, dan menu.
    public class WorldSfxPlayModeTests
    {
        static readonly List<string> Heard = new List<string>();

        static void Listen()
        {
            Heard.Clear();
            FeedbackPlayer.Played += p => Heard.Add(p.name); // dikosongkan saat sesi Play berikutnya dimulai
        }

        static string Sounds(string prefix = "T_") => string.Join(",", Heard.Where(n => n.StartsWith(prefix)));

        // Isi field profil dengan profil uji bernama "T_" + nama field.
        static T Wire<T>(T c, params string[] fields) where T : Component
        {
            var so = new SerializedObject(c);
            foreach (var f in fields)
            {
                var p = ScriptableObject.CreateInstance<FeedbackProfile>();
                p.name = "T_" + f;
                so.FindProperty(f).objectReferenceValue = p;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return c;
        }

        static IEnumerator Realtime(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest] public IEnumerator Gates_CloseOnce_OpenOnce_PerRoom()
        {
            yield return new EnterPlayMode();
            Listen();
            var d = FloorDirectorPlayModeTests.Make(configure: x => Wire(x, "gateCloseProfile", "gateOpenProfile"));
            yield return null;
            string start = Sounds();
            yield return FloorDirectorPlayModeTests.EnterAndClear(d, FloorDirectorPlayModeTests.FirstOf(d, RoomKind.Enemy));
            yield return null;
            string after = Sounds();
            yield return new ExitPlayMode();
            Assert.AreEqual("", start, "ruang awal tidak mengunci");
            Assert.AreEqual("T_gateCloseProfile,T_gateOpenProfile", after);
        }

        [UnityTest] public IEnumerator LowHp_BeatsOnlyAtTwoOrLess()
        {
            yield return new EnterPlayMode();
            Listen();
            var player = CryptKitPlayModeTests.MakePlayer(Vector2.zero);
            var pulse = Wire(player.gameObject.AddComponent<LowHpPulse>(), "profile");
            var so = new SerializedObject(pulse);
            so.FindProperty("interval").floatValue = 0.1f;
            so.ApplyModifiedPropertiesWithoutUndo();
            player.Health.TakeDamage(player.Health.Current - 3f);
            yield return Realtime(0.4f);
            int three = Heard.Count;
            player.Health.TakeDamage(1f);
            yield return Realtime(0.4f);
            int two = Heard.Count;
            var playing = typeof(CutscenePlayer).GetProperty("IsPlaying");
            playing.SetValue(null, true);
            yield return Realtime(0.4f);
            int cutscene = Heard.Count;
            playing.SetValue(null, false);
            Time.timeScale = 0f;
            yield return Realtime(0.4f);
            int paused = Heard.Count;
            Time.timeScale = 1f;
            player.Health.TakeDamage(5f);
            yield return Realtime(0.4f);
            int dead = Heard.Count;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, three, "HP 3 diam");
            Assert.Greater(two, 1, "HP 2 berdetak");
            Assert.AreEqual(two, cutscene, "cutscene diam");
            Assert.AreEqual(two, paused, "jeda diam");
            Assert.AreEqual(two, dead, "HP 0 berhenti");
        }

        [UnityTest] public IEnumerator Dash_And_Death_PlayOnce()
        {
            yield return new EnterPlayMode();
            Listen();
            var player = Wire(CryptKitPlayModeTests.MakePlayer(Vector2.zero), "dashProfile", "deathProfile");
            player.StartDash(Vector2.right);
            yield return Realtime(0.3f);
            string dash = Sounds();
            player.Health.TakeDamage(999f);
            player.Health.TakeDamage(999f);
            string death = Sounds();
            yield return new ExitPlayMode();
            Assert.AreEqual("T_dashProfile", dash);
            Assert.AreEqual("T_dashProfile,T_deathProfile", death);
        }

        [UnityTest] public IEnumerator Chest_Curse_PlaysBoth()
        {
            yield return new EnterPlayMode();
            Listen();
            var player = CryptKitPlayModeTests.MakePlayer(Vector2.right);
            var chest = Wire(new GameObject("Chest").AddComponent<BossChest>(), "openProfile", "curseProfile");
            chest.Init(ChestOutcome.Curse, null, null, ScriptableObject.CreateInstance<CurseDefinition>());
            chest.Interact(player);
            chest.Interact(player);
            string curse = Sounds();
            Heard.Clear();
            var reward = Wire(new GameObject("Chest2").AddComponent<BossChest>(), "openProfile", "curseProfile");
            reward.Init(ChestOutcome.Reward);
            reward.Interact(player);
            string plain = Sounds();
            yield return new ExitPlayMode();
            Assert.AreEqual("T_openProfile,T_curseProfile", curse);
            Assert.AreEqual("T_openProfile", plain);
        }

        [UnityTest] public IEnumerator SealedGate_PlaysAppearAndEnter()
        {
            yield return new EnterPlayMode();
            Listen();
            var gate = Wire(new GameObject("Gate").AddComponent<SealedGate>(), "appearProfile", "enterProfile");
            yield return null;
            gate.Interact(null);
            gate.Interact(null);
            string s = Sounds();
            yield return new ExitPlayMode();
            Assert.AreEqual("T_appearProfile,T_enterProfile", s);
        }

        [UnityTest] public IEnumerator Furnace_InstantLight_IsSilent()
        {
            yield return new EnterPlayMode();
            Listen();
            Wire(new GameObject("A").AddComponent<Furnace>(), "igniteProfile").Light(true);
            string instant = Sounds();
            Wire(new GameObject("B").AddComponent<Furnace>(), "igniteProfile").Light(false);
            string slow = Sounds();
            yield return new ExitPlayMode();
            Assert.AreEqual("", instant);
            Assert.AreEqual("T_igniteProfile", slow);
        }

        static void MakeMenuSfx() => Wire(new GameObject("MenuSfx").AddComponent<MenuSfx>(), "move", "confirm", "back");

        [UnityTest] public IEnumerator Menu_MoveSoundOnlyWhenSelectionChanges()
        {
            yield return new EnterPlayMode();
            Listen();
            MakeMenuSfx();
            var m = new GameObject("Title").AddComponent<TitleMenu>();
            m.LeaderboardPath = "tidak-ada.json";
            for (int i = 0; i < 5; i++) yield return null;
            string idle = Sounds();
            m.Move(1);
            for (int i = 0; i < 5; i++) yield return null;
            string moved = Sounds();
            m.Choose(2);
            string chosen = Sounds();
            yield return new ExitPlayMode();
            Assert.AreEqual("", idle);
            Assert.AreEqual("T_move", moved);
            Assert.AreEqual("T_move,T_confirm", chosen);
        }

        [UnityTest] public IEnumerator Settings_SoundRow_PlaysSample()
        {
            int saved = PlayerPrefs.GetInt("volume.sfx", -1);
            SessionState.SetInt("test.sfx", saved);
            yield return new EnterPlayMode();
            Listen();
            MakeMenuSfx();
            GameAudio.SfxLevel = 5;
            var root = new GameObject("Root");
            MenuKit.Canvas(root, 10);
            var p = root.AddComponent<SettingsPanel>();
            p.Build(root.transform);
            p.Show();
            p.Move(1);
            Heard.Clear();
            p.Adjust(1);
            string one = Sounds();
            GameAudio.SfxLevel = 10;
            p.Adjust(1);
            string full = Sounds();
            yield return new ExitPlayMode();
            int old = SessionState.GetInt("test.sfx", -1);
            if (old < 0) PlayerPrefs.DeleteKey("volume.sfx"); else PlayerPrefs.SetInt("volume.sfx", old);
            GameAudio.Reload();
            Assert.AreEqual("T_move", one);
            Assert.AreEqual("T_move", full, "sudah penuh: tidak berbunyi");
        }

        [UnityTest] public IEnumerator MenuSfx_WithoutInstance_IsSafe()
        {
            yield return new EnterPlayMode();
            Listen();
            MenuSfx.Move();
            MenuSfx.Confirm();
            MenuSfx.Back();
            MenuSfx.Leave();
            string s = Sounds();
            yield return new ExitPlayMode();
            Assert.AreEqual("", s);
        }
    }
}
