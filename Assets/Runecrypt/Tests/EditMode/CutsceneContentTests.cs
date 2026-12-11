using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEditor;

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
            Assert.IsTrue(d.steps.OfType<LightTweenStep>().Any(l => l.light == "global" && l.intensity > 1f));
        }

        [Test]
        public void Durations_WithinBudget()
        {
            Assert.That(Duration(Load("Penyatuan").steps), Is.InRange(20f, 30f));
            Assert.That(Duration(Load("Penyatuan").shortSteps), Is.LessThanOrEqualTo(6f));
            Assert.That(Duration(Load("Penutup").steps), Is.InRange(25f, 40f));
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
