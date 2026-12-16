using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Runecrypt.Tests
{
    // M5c-1 Task 8: serangan musuh berbunyi saat fasenya berpindah, sekali per fase. Memakai prefab asli.
    public class EnemySfxPlayModeTests
    {
        const float X = 100f;

        // Mencatat nama profil yang diputar, hanya yang berawalan nama musuh.
        sealed class Log : IDisposable
        {
            readonly List<string> names = new List<string>();
            readonly string prefix;
            public Log(string prefix) { this.prefix = prefix; FeedbackPlayer.Played += Add; }
            void Add(FeedbackProfile p) { if (p.name.StartsWith(prefix)) names.Add(p.name); }
            public void Dispose() => FeedbackPlayer.Played -= Add;
            public override string ToString() => string.Join(",", names);
        }

        static T Spawn<T>(string prefab, float distance) where T : Component
        {
            CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/" + prefab + ".prefab"),
                new Vector2(X + distance, 0f), Quaternion.identity);
            go.SetActive(true);
            return go.GetComponent<T>();
        }

        static IEnumerator Until(Func<bool> done, float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        static IEnumerator Game(float seconds)
        {
            float target = Time.time + seconds;
            yield return Until(() => Time.time >= target, seconds * 3f + 2f);
        }

        [UnityTest] public IEnumerator Swoop_PlaysWindupThenDive_OncePerCycle()
        {
            yield return new EnterPlayMode();
            var log = new Log("Pelita");
            Spawn<SwoopBrain>("PelitaSesat", 7f);
            yield return Game(2.7f); // satu siklus 2,8 dtk
            string s = log.ToString();
            log.Dispose();
            yield return new ExitPlayMode();
            Assert.AreEqual("PelitaWindup,PelitaDive", s);
        }

        [UnityTest] public IEnumerator StunnedDuringWindup_PlaysNoDive()
        {
            yield return new EnterPlayMode();
            var log = new Log("Pelita");
            var b = Spawn<SwoopBrain>("PelitaSesat", 7f);
            yield return Until(() => b.Phase == SwoopPhase.Windup && log.ToString() != "", 5f);
            b.GetComponent<Enemy>().Stun(Time.time + 2f);
            yield return Game(1f);
            string s = log.ToString();
            log.Dispose();
            yield return new ExitPlayMode();
            Assert.AreEqual("PelitaWindup", s);
        }

        [UnityTest] public IEnumerator Blink_PlaysBlinkTelegraphStrike_InOrder()
        {
            yield return new EnterPlayMode();
            var log = new Log("Jubah");
            Spawn<BlinkBrain>("JubahGuntur", 7f);
            yield return Game(2.6f);
            string s = log.ToString();
            log.Dispose();
            yield return new ExitPlayMode();
            Assert.AreEqual("JubahBlink,JubahTelegraph,JubahBolt", s);
        }

        [UnityTest] public IEnumerator Hop_PlaysMarkAndLand()
        {
            yield return new EnterPlayMode();
            var log = new Log("Mimik");
            Spawn<HopBrain>("Mimik", 8f);
            yield return Game(0.95f); // tanda 0,4 + lompat 0,35, lalu tanda kedua
            string s = log.ToString();
            log.Dispose();
            yield return new ExitPlayMode();
            Assert.AreEqual("MimikMark,MimikLand,MimikMark", s);
        }

        [UnityTest] public IEnumerator StunnedDuringJump_PlaysNoLand()
        {
            yield return new EnterPlayMode();
            var log = new Log("Mimik");
            var b = Spawn<HopBrain>("Mimik", 8f);
            yield return Until(() => b.Phase == HopPhase.Jump, 5f);
            yield return null;
            b.GetComponent<Enemy>().Stun(Time.time + 2f);
            yield return Game(0.6f);
            string s = log.ToString();
            log.Dispose();
            yield return new ExitPlayMode();
            Assert.AreEqual("MimikMark", s);
        }

        [UnityTest] public IEnumerator Ranged_PlaysOnce_PerVolley()
        {
            yield return new EnterPlayMode();
            var log = new Log("Biarawan");
            Spawn<RangedBrain>("BiarawanBeku", 5f);
            yield return Game(2.8f); // tembakan pertama pada 2,2 dtk, 3 serpih
            string s = log.ToString();
            int shards = Object.FindObjectsByType<EnemyShot>(FindObjectsSortMode.None).Length;
            log.Dispose();
            yield return new ExitPlayMode();
            Assert.AreEqual("BiarawanCast", s);
            Assert.Greater(shards, 1);
        }

        [UnityTest] public IEnumerator Charge_WarnsBeforeEveryRoll()
        {
            yield return new EnterPlayMode();
            var log = new Log("OssuariumChargeUp");
            var charge = Spawn<ChargeAttack>("Ossuarium", 8f);
            charge.GetComponent<OssuariumBrain>().enabled = false;
            charge.Chain = 2;
            charge.Begin(Time.time);
            string first = log.ToString();
            yield return Until(() => charge.Dazed, 12f);
            bool dazed = charge.Dazed;
            string all = log.ToString();
            log.Dispose();
            yield return new ExitPlayMode();
            Assert.AreEqual("OssuariumChargeUp", first);
            Assert.IsTrue(dazed);
            Assert.AreEqual("OssuariumChargeUp,OssuariumChargeUp", all);
        }

        [UnityTest] public IEnumerator Boss_PlaysIntro()
        {
            yield return new EnterPlayMode();
            var log = new Log("Ossuarium");
            var b = Spawn<MiniBoss>("Ossuarium", 8f);
            b.BeginIntro(Time.time);
            string s = log.ToString();
            log.Dispose();
            yield return new ExitPlayMode();
            Assert.AreEqual("OssuariumIntro", s);
        }
    }
}
