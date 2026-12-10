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

        // M4b-2a (spec §5, §6): 15 relic di pool lantai, 6 Langka, relic 13–15 membawa prefab perilaku.
        [Test]
        public void FloorRelicPool_HasFifteenWithRarity()
        {
            var relics = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/ChestReward.prefab");
            var pool = new SerializedObject(relics.GetComponent<ChestReward>()).FindProperty("relicPool");
            var all = Enumerable.Range(0, pool.arraySize)
                .Select(i => (RelicDefinition)pool.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
            Assert.AreEqual(15, all.Distinct().Count(r => r != null));
            var rare = all.Where(r => r.rarity == RelicRarity.Rare).Select(r => r.name).OrderBy(n => n).ToArray();
            CollectionAssert.AreEqual(new[] { "BaraKembar", "CerminRetak", "JantungTungku", "MataNgengat", "RantaiNyala", "TengkorakPijar" }, rare);
        }

        [TestCase("SayapJelaga", typeof(DashTrail))]
        [TestCase("RantaiNyala", typeof(BurnChain))]
        [TestCase("TengkorakPijar", typeof(OrbitSkull))]
        public void BehaviourRelic_HasBehaviourPrefab(string file, System.Type component)
        {
            var r = AssetDatabase.LoadAssetAtPath<RelicDefinition>("Assets/Runecrypt/Data/Relics/" + file + ".asset");
            Assert.IsNotNull(r, file);
            Assert.IsNotNull(r.behaviour, file);
            Assert.IsNotNull(r.behaviour.GetComponent(component), file);
        }

        [Test]
        public void SootWings_CutsDashCooldown()
        {
            var r = AssetDatabase.LoadAssetAtPath<RelicDefinition>("Assets/Runecrypt/Data/Relics/SayapJelaga.asset");
            Assert.IsNotNull(r);
            Assert.AreEqual(Stat.DashCooldown, r.mods[0].stat);
            Assert.AreEqual(-0.3f, r.mods[0].value, 1e-5f);
            var trail = r.behaviour.GetComponent<DashTrail>();
            Assert.IsNotNull(new SerializedObject(trail).FindProperty("patchPrefab").objectReferenceValue, "petak api terpasang");
        }
    }
}
