using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Runecrypt.Tests
{
    // M3b Task 7 dan 9 (Docs/plans/2026-12-01-m3b-sisi-petir.md): aset hasil builder dan wiring arena.
    public class M3bArenaTests
    {
        const string Relics = "Assets/Runecrypt/Data/Relics/";
        const string Scene = "Assets/Runecrypt/Scenes/M1_Prototype.unity";
        const string Prefabs = "Assets/Runecrypt/Prefabs/";
        const int TelegraphOrder = 9; // keterbacaan M2.6: di atas efek pemain (<= 5), di bawah mata (10)

        [Test]
        public void GemaGuntur_Asset_AddsOneTileAndOneSecond()
        {
            var relic = AssetDatabase.LoadAssetAtPath<RelicDefinition>(Relics + "GemaGuntur.asset");
            Assert.IsNotNull(relic, "relic 12 dibangun builder");
            Assert.AreEqual("Thunder Echo", relic.displayName);
            var stats = new PlayerStats();
            stats.Add(relic.mods);
            Assert.AreEqual(4f, stats.Get(Stat.LightBurstRadius, 3f), 1e-4f, "radius Ledakan Cahaya +1 tile");
            Assert.AreEqual(2.5f, stats.Get(Stat.LightBurstDuration, 1.5f), 1e-4f, "terang +1 detik");
        }

        [Test]
        public void LedakanCahaya_Asset_UsesGddNumbers()
        {
            var def = AssetDatabase.LoadAssetAtPath<ReactionDefinition>("Assets/Runecrypt/Data/Reactions/LedakanCahaya.asset");
            Assert.IsNotNull(def);
            Assert.IsTrue(def.Matches(Element.Fire, Element.Lightning));
            Assert.AreEqual(3f, def.radius);
            Assert.AreEqual(10f, def.damagePerTick);
            Assert.AreEqual(0.5f, def.stunDuration);
            Assert.AreEqual(1.5f, def.roomFlashDuration);
            Assert.IsNotNull(def.effectPrefab.GetComponent<LightBurst>());
        }

        static GameObject Prefab(string name)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab");
            Assert.IsNotNull(go, name + " ada");
            return go;
        }

        [Test]
        public void JubahGuntur_Prefab_IsLightningEnemyWithBolt()
        {
            var go = Prefab("JubahGuntur");
            var enemy = go.GetComponent<Enemy>();
            Assert.AreEqual(16f, enemy.Definition.maxHp);
            Assert.AreEqual(Element.Lightning, enemy.Definition.element);
            Assert.IsNotNull(go.GetComponent<BlinkBrain>());
            var bolt = go.GetComponentInChildren<LightningBolt>(true);
            Assert.IsNotNull(bolt);
            var so = new SerializedObject(bolt);
            foreach (var field in new[] { "telegraphLine", "boltLine" })
            {
                var sr = (SpriteRenderer)so.FindProperty(field).objectReferenceValue;
                Assert.IsNotNull(sr, field);
                Assert.AreEqual(TelegraphOrder, sr.sortingOrder, field + " terbaca di atas efek pemain");
            }
            Assert.AreEqual(M1JuiceBuilderEyesOrder(), go.transform.Find("Eyes").GetComponent<SpriteRenderer>().sortingOrder);
        }

        [Test]
        public void Mimik_Prefab_HopsAndDropsChestReward()
        {
            var go = Prefab("Mimik");
            var def = go.GetComponent<Enemy>().Definition;
            Assert.AreEqual(36f, def.maxHp);
            Assert.IsNotNull(go.GetComponent<HopBrain>());
            var marker = (SpriteRenderer)new SerializedObject(go.GetComponent<HopBrain>()).FindProperty("marker").objectReferenceValue;
            Assert.IsNotNull(marker);
            Assert.AreEqual(TelegraphOrder, marker.sortingOrder);
            var reward = def.dropOnDeath.GetComponent<ChestReward>();
            Assert.IsNotNull(reward, "Mimik menjatuhkan hadiah peti");
            Assert.Greater(new SerializedObject(reward).FindProperty("relicPool").arraySize, 0);
            Assert.IsNotNull(def.remains, "gaya mati berdarah meninggalkan bekas");
            Assert.IsNotNull(def.deathEffect);
        }

        static int M1JuiceBuilderEyesOrder() => 10;

        Scene opened, previousActive;
        bool closeOnTearDown;

        Scene OpenArena()
        {
            previousActive = SceneManager.GetActiveScene();
            opened = SceneManager.GetSceneByPath(Scene);
            closeOnTearDown = !opened.isLoaded;
            if (closeOnTearDown) opened = EditorSceneManager.OpenScene(Scene, OpenSceneMode.Additive);
            SceneManager.SetActiveScene(opened);
            return opened;
        }

        [TearDown]
        public void CloseArena()
        {
            if (!opened.IsValid()) return;
            if (previousActive.IsValid() && previousActive.isLoaded) SceneManager.SetActiveScene(previousActive);
            if (closeOnTearDown) EditorSceneManager.CloseScene(opened, true);
            opened = default;
        }

        static T[] InScene<T>(Scene s) where T : Component =>
            s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();

        [Test]
        public void Arena_HasTwoLightningPillars_OneMimicSleeper_RoomFlash()
        {
            var scene = OpenArena();
            var pillars = InScene<ReactiveProp>(scene).Where(p => p.name.StartsWith("LightningPillar")).ToList();
            Assert.AreEqual(2, pillars.Count, "dua Tiang Petir");
            foreach (var p in pillars)
            {
                var so = new SerializedObject(p);
                Assert.IsTrue(so.FindProperty("permanent").boolValue);
                Assert.IsNotNull(so.FindProperty("chargedLight").objectReferenceValue, "ujung bermuatan adalah sumber cahaya");
            }
            var sleepers = InScene<MimicSleeper>(scene);
            Assert.AreEqual(1, sleepers.Length, "satu peti tidur Mimik (sementara sampai M5)");
            Assert.IsNotNull(new SerializedObject(sleepers[0]).FindProperty("mimicPrefab").objectReferenceValue);
            var flash = InScene<RoomFlash>(scene);
            Assert.AreEqual(1, flash.Length);
            var light = (Light2D)new SerializedObject(flash[0]).FindProperty("globalLight").objectReferenceValue;
            Assert.IsNotNull(light);
            Assert.AreEqual(Light2D.LightType.Global, light.lightType);
        }

        [Test]
        public void Arena_WavesIncludeJubahGuntur_NotMimik_RelicPoolHasGemaGuntur()
        {
            var director = InScene<ArenaDirector>(OpenArena()).Single();
            var so = new SerializedObject(director);
            var prefabs = so.FindProperty("enemyPrefabs");
            var names = Enumerable.Range(0, prefabs.arraySize)
                .Select(i => ((Enemy)prefabs.GetArrayElementAtIndex(i).objectReferenceValue).Definition.displayName).ToList();
            CollectionAssert.Contains(names, "Thunder Shroud");
            CollectionAssert.DoesNotContain(names, "Mimic", "Mimik hanya dari peti");
            var pool = so.FindProperty("relicPool");
            var relics = Enumerable.Range(0, pool.arraySize).Select(i => pool.GetArrayElementAtIndex(i).objectReferenceValue.name).ToList();
            CollectionAssert.Contains(relics, "GemaGuntur");
        }
    }
}
