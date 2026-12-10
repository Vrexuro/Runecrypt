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
        public void UpgradePool_HasSixWithThreeTiers()
        {
            var all = Upgrades();
            Assert.AreEqual(6, all.Length);
            Assert.IsTrue(all.All(u => u.maxTier == 3 && u.mods != null && u.mods.Length > 0));
            Assert.AreEqual(3, all.Count(u => u.path == UpgradePath.Fire));
            Assert.AreEqual(3, all.Count(u => u.path == UpgradePath.Light));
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
            Assert.AreEqual(6, pool.arraySize);
            for (int i = 0; i < pool.arraySize; i++) Assert.IsNotNull(pool.GetArrayElementAtIndex(i).objectReferenceValue);
        }
    }
}
