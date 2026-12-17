using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M5b Task 7: isi cutscene penyatuan dan penutup (spec M5b §10).
    public class CutsceneContentTests
    {
        internal static CutsceneDefinition Load(string name) =>
            AssetDatabase.LoadAssetAtPath<CutsceneDefinition>("Assets/Runecrypt/Data/Cutscenes/" + name + ".asset");

        // Durasi tanpa skip: teks 35 huruf/dtk + tahan.
        static float Duration(IEnumerable<CutsceneStep> steps) => steps.Sum(s => s switch
        {
            WaitStep w => w.seconds,
            ParallelStep p => p.steps.Max(x => Duration(new[] { x })),
            ActorFadeStep f => f.seconds,
            ActorShakeStep f => f.seconds,
            LetterboxStep l => l.seconds,
            FadeStep f => f.seconds,
            FlashStep f => f.seconds,
            CameraPanStep p => p.seconds,
            CameraReturnStep r => r.seconds,
            MoveActorStep m => m.seconds,
            LightTweenStep l => l.seconds,
            ParticlesStep p => p.seconds,
            ShowLineStep l => l.text.Length / ShowLineStep.CharsPerSecond + l.holdSeconds,
            ShowTitleStep t => t.seconds,
            _ => 0f,
        });

        static bool Has(IEnumerable<CutsceneStep> steps, string key) => steps.OfType<InvokeStep>().Any(i => i.key == key);

        [Test]
        public void Fusion_HasSpawnGuruAndShortVersion()
        {
            var d = Load("Penyatuan");
            Assert.IsNotNull(d);
            Assert.AreEqual("fusion", d.id);
            Assert.IsTrue(Has(d.steps, "spawn_guru"));
            Assert.IsTrue(Has(d.shortSteps, "spawn_guru"));
            Assert.IsTrue(d.steps.OfType<ShowTitleStep>().Any(t => t.title == "THE FALLEN KEEPER"));
        }

        [Test]
        public void Ending_LightsFurnaceAndGlobal()
        {
            var d = Load("Penutup");
            Assert.IsNotNull(d);
            Assert.IsTrue(Has(d.steps, "free_guru"));
            Assert.IsTrue(Has(d.steps, "light_furnace"));
            Assert.IsTrue(Flat(d.steps).OfType<LightTweenStep>().Any(l => l.light == "global" && l.intensity > 1f));
        }

        [Test]
        public void Durations_WithinBudget()
        {
            Assert.That(Duration(Load("Penyatuan").steps), Is.InRange(20f, 30f));
            Assert.That(Duration(Load("Penyatuan").shortSteps), Is.LessThanOrEqualTo(6f));
            Assert.That(Duration(Load("Penutup").steps), Is.InRange(25f, 40f));
        }

        // --- M5c-2: cutscene peti ---
        static readonly string[] Chests = { "PetiHadiah", "PetiMimik", "PetiKutukan" };

        [Test]
        public void ChestCutscenes_AtMost2_5Seconds()
        {
            foreach (var n in Chests) Assert.That(Duration(Load(n).steps), Is.InRange(1.5f, 2.5f), n);
        }

        [Test]
        public void ChestCutscenes_TapToSkip()
        {
            foreach (var n in Chests) Assert.IsTrue(Load(n).tapToSkip, n);
            Assert.IsFalse(Load("Penyatuan").tapToSkip);
            Assert.IsFalse(Load("Penutup").tapToSkip);
        }

        [Test]
        public void ChestCutscenes_HaveOneResult()
        {
            foreach (var n in Chests)
            {
                var steps = Load(n).steps;
                Assert.AreEqual(1, Flat(steps).OfType<InvokeStep>().Count(i => i.key == "result"), n);
                Assert.IsTrue(steps.Last() is InvokeStep { key: "result" }, n + ": isi keluar paling akhir");
            }
        }

        // Pembuka 1 detik tidak boleh membocorkan isi: datanya sama persis di ketiga aset.
        [Test]
        public void ChestCutscenes_ShareTheOpening()
        {
            string Opening(string n)
            {
                float t = 0f;
                var part = new List<string>();
                foreach (var s in Load(n).steps)
                {
                    if (t >= 0.999f) break;
                    t += Duration(new[] { s });
                    part.Add(s.GetType().Name + string.Join(",", Flat(new[] { s }).Select(x => x.GetType().Name + JsonUtility.ToJson(x))));
                }
                Assert.AreEqual(1f, t, 0.01f, n);
                return string.Join("|", part);
            }
            string first = Opening(Chests[0]);
            foreach (var n in Chests) Assert.AreEqual(first, Opening(n), n);
        }

        [Test]
        public void ChestCutscenes_HaveEveryPicture()
        {
            foreach (var n in Chests)
                foreach (var s in Flat(Load(n).steps).OfType<SpriteSwapStep>()) Assert.IsNotNull(s.sprite, n);
        }

        [Test]
        public void BossChestPrefab_HasAllCutscenes()
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/BossChest.prefab");
            var so = new SerializedObject(go.GetComponent<BossChest>());
            foreach (var (field, name) in new[] { ("rewardScene", "PetiHadiah"), ("mimicScene", "PetiMimik"), ("curseScene", "PetiKutukan") })
                Assert.AreEqual(Load(name), so.FindProperty(field).objectReferenceValue, field);
            Assert.IsNotNull(go.transform.Find("Fx"));
            Assert.IsFalse(go.transform.Find("Fx").gameObject.activeSelf, "efek tersembunyi sampai cutscene");
        }

        static List<CutsceneStep> Flat(IEnumerable<CutsceneStep> steps) =>
            steps.SelectMany(s => s is ParallelStep p ? Flat(p.steps) : new List<CutsceneStep> { s }).ToList();

        // Keluhan user: layar gelap dan hanya mata merah. Panggung harus terang sebelum baris pertama dan sebelum nama boss.
        [Test]
        public void Stage_IsLit_BeforeAnyoneSpeaks_AndOffAtTheEnd()
        {
            foreach (var (name, first) in new[] { ("Penyatuan", typeof(ShowLineStep)), ("Penutup", typeof(ShowLineStep)) })
            {
                var steps = Flat(Load(name).steps);
                int speak = steps.FindIndex(s => s.GetType() == first);
                var stage = steps.Take(speak).OfType<LightTweenStep>().LastOrDefault(l => l.light == "stage");
                Assert.IsNotNull(stage, name);
                Assert.GreaterOrEqual(stage.intensity, 0.5f, name);
                Assert.AreEqual(0f, steps.OfType<LightTweenStep>().Last(l => l.light == "stage").intensity, name + ": lampu panggung padam lagi");
            }
            var brief = Flat(Load("Penyatuan").shortSteps).OfType<LightTweenStep>().Where(l => l.light == "stage").ToList();
            Assert.GreaterOrEqual(brief.First().intensity, 0.5f);
            Assert.AreEqual(0f, brief.Last().intensity);
        }

        // Benda yang terserap harus dikenali: arwah mini boss muncul di sisi yang sama sebelum potongannya mengalir.
        [Test]
        public void Absorb_ShowsRemnantFirst()
        {
            var steps = Flat(Load("Penyatuan").steps);
            foreach (var side in new[] { "left", "right" })
            {
                int seen = steps.FindIndex(s => s is ActorFadeStep f && f.actor == "remnant_" + side && f.alpha > 0.5f);
                int flow = steps.FindIndex(s => s is ParticlesStep p && p.from == side);
                Assert.GreaterOrEqual(seen, 0, side);
                Assert.Greater(flow, seen, side);
                Assert.AreEqual(0f, steps.OfType<ActorFadeStep>().Last(f => f.actor == "remnant_" + side).alpha, side);
            }
        }

        [Test]
        public void Lines_HaveSpeakerAndPortrait()
        {
            foreach (var d in new[] { Load("Penyatuan"), Load("Penutup") })
                foreach (var l in d.steps.OfType<ShowLineStep>())
                {
                    Assert.IsNotEmpty(l.speaker, l.text);
                    Assert.IsNotNull(l.portrait, l.text);
                }
        }

        // Bara yang diserahkan tidak boleh masih ada di tangan sang guru.
        [Test]
        public void Ending_EmberLeavesHisHand()
        {
            var steps = Flat(Load("Penutup").steps);
            int swap = steps.FindIndex(s => s is SpriteSwapStep w && w.actor == "guru_free" && w.sprite != null && w.sprite.name == "guru_spent_0");
            int flow = steps.FindIndex(s => s is ParticlesStep p && p.prefab == "EmberHandover");
            Assert.GreaterOrEqual(swap, 0);
            Assert.Greater(flow, swap);
        }

        // Font Lilin tanpa elipsis dan tanda pisah: dialog hanya memakai glyph yang ada.
        [Test]
        public void Lines_UseLilinGlyphsOnly()
        {
            foreach (var d in new[] { Load("Penyatuan"), Load("Penutup") })
                foreach (var l in d.steps.OfType<ShowLineStep>())
                    StringAssert.IsMatch(@"^[A-Za-z .,!?']+$", l.text, l.text);
        }
    }
}
