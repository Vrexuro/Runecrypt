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
