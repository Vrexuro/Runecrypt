using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.Tests
{
    // Aset upgrade dan XP musuh (spec M4b-1 §5.1, §5.5; rencana Task 3).
    public class UpgradeContentTests
    {
        static UpgradeDefinition[] Upgrades() => AssetDatabase.FindAssets("t:UpgradeDefinition", new[] { "Assets/Runecrypt/Data/Upgrades" })
            .Select(g => AssetDatabase.LoadAssetAtPath<UpgradeDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToArray();

        [Test]
        public void UpgradePool_HasTen()
        {
            var all = Upgrades();
            Assert.AreEqual(10, all.Length);
            Assert.AreEqual(5, all.Count(u => u.path == UpgradePath.Fire));
            Assert.AreEqual(5, all.Count(u => u.path == UpgradePath.Light));
        }

        // M4b-2a (spec §4).
        [TestCase("ApiMembara", Stat.Damage, 0.10f, 3)]
        [TestCase("UapMendidih", Stat.SteamDamage, 0.5f, 3)]
        [TestCase("KilatMentari", Stat.LightBurstDamage, 0.5f, 3)]
        [TestCase("LangkahRingan", Stat.MoveSpeed, 0.1f, 1)]
        public void Upgrade_StatAndTiers(string file, Stat stat, float value, int tiers)
        {
            var u = AssetDatabase.LoadAssetAtPath<UpgradeDefinition>("Assets/Runecrypt/Data/Upgrades/" + file + ".asset");
            Assert.IsNotNull(u, file);
            Assert.AreEqual(tiers, u.maxTier);
            Assert.AreEqual(1, u.mods.Length);
            Assert.AreEqual(stat, u.mods[0].stat);
            Assert.AreEqual(StatOp.Percent, u.mods[0].op);
            Assert.AreEqual(value, u.mods[0].value, 1e-5f);
        }

        [Test]
        public void LivingFlame_HealsTwoOnce()
        {
            var u = AssetDatabase.LoadAssetAtPath<UpgradeDefinition>("Assets/Runecrypt/Data/Upgrades/NyalaHidup.asset");
            Assert.IsNotNull(u);
            Assert.AreEqual(1, u.maxTier);
            Assert.AreEqual(2f, u.heal, 1e-5f);
            Assert.IsTrue(u.mods == null || u.mods.Length == 0);
        }

        [TestCase("TulangPenjaga", 1)]
        [TestCase("PelitaSesat", 1)]
        [TestCase("BiarawanBeku", 2)]
        [TestCase("JubahGuntur", 2)]
        [TestCase("Mimik", 3)]
        [TestCase("Ossuarium", 10)]
        [TestCase("Pemungut", 10)]
        public void EnemyXp_MatchesSpec(string file, int xp)
        {
            var d = AssetDatabase.LoadAssetAtPath<EnemyDefinition>("Assets/Runecrypt/Data/Enemies/" + file + ".asset");
            Assert.IsNotNull(d, file);
            Assert.AreEqual(xp, d.xp, file);
        }

        [Test]
        public void PlayerPrefab_HasUpgradePool()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Player.prefab");
            var pool = new SerializedObject(prefab.GetComponent<PlayerController>()).FindProperty("upgradePool");
            Assert.AreEqual(10, pool.arraySize);
            for (int i = 0; i < pool.arraySize; i++) Assert.IsNotNull(pool.GetArrayElementAtIndex(i).objectReferenceValue);
        }
    }
}
