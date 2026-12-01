using NUnit.Framework;
using Runecrypt.Core;
using UnityEditor;

namespace Runecrypt.Tests
{
    // M3b Task 7 dan 9 (Docs/plans/2026-12-01-m3b-sisi-petir.md): aset hasil builder dan wiring arena.
    public class M3bArenaTests
    {
        const string Relics = "Assets/Runecrypt/Data/Relics/";

        [Test]
        public void GemaGuntur_Asset_AddsOneTileAndOneSecond()
        {
            var relic = AssetDatabase.LoadAssetAtPath<RelicDefinition>(Relics + "GemaGuntur.asset");
            Assert.IsNotNull(relic, "relic 12 dibangun builder");
            Assert.AreEqual("Gema Guntur", relic.displayName);
            var stats = new PlayerStats();
            stats.Add(relic.mods);
            Assert.AreEqual(4f, stats.Get(Stat.LightBurstRadius, 3f), 1e-4f, "radius Ledakan Cahaya +1 tile");
            Assert.AreEqual(2.5f, stats.Get(Stat.LightBurstDuration, 1.5f), 1e-4f, "terang +1 detik");
        }
    }
}
