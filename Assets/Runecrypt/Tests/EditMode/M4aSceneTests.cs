using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runecrypt.Tests
{
    // M4a Task 8: scene M4_Lantai dari builder (rencana M4a Task 8).
    public class M4aSceneTests
    {
        const string ScenePath = "Assets/Runecrypt/Scenes/M4_Lantai.unity";
        Scene opened, previous;
        bool close;

        [TearDown]
        public void Close()
        {
            if (!opened.IsValid()) return;
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            if (close) EditorSceneManager.CloseScene(opened, true);
            opened = default;
        }

        T Find<T>() where T : Component
        {
            previous = SceneManager.GetActiveScene();
            opened = SceneManager.GetSceneByPath(ScenePath);
            close = !opened.isLoaded;
            if (close) opened = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            return opened.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).SingleOrDefault();
        }

        [Test]
        public void Scene_HasWiredFloorDirector()
        {
            var d = Find<FloorDirector>();
            Assert.IsNotNull(d, "FloorDirector ada");
            var so = new SerializedObject(d);
            Assert.GreaterOrEqual(so.FindProperty("layouts").arraySize, 6);
            Assert.IsNotNull(so.FindProperty("palette").objectReferenceValue);
            Assert.AreEqual(4, so.FindProperty("enemyPrefabs").arraySize, "Tulang, Pelita, Biarawan, Jubah");
            Assert.Greater(so.FindProperty("relicPool").arraySize, 0);
            Assert.Greater(so.FindProperty("skillPool").arraySize, 0);
            Assert.IsNotNull(so.FindProperty("relicPickupPrefab").objectReferenceValue);
            Assert.IsNotNull(so.FindProperty("skillPickupPrefab").objectReferenceValue);
        }

        [Test]
        public void Scene_WiresTorchesAndWallScript()
        {
            var so = new SerializedObject(Find<FloorDirector>());
            Assert.IsNotNull(so.FindProperty("torchPrefab").objectReferenceValue, "prefab obor");
            Assert.IsNotNull(so.FindProperty("emberPrefab").objectReferenceValue, "prefab bara roh");
            var script = so.FindProperty("wallScript").objectReferenceValue as WallScript;
            Assert.IsNotNull(script, "naskah lantai 1");
            Assert.AreEqual(10, script.lines.Length, "10 baris (spec §5.6)");
            Assert.AreEqual("Muridku, kalau kau membaca ini, baramu masih hidup.", script.lines[0]);
            Assert.AreEqual("RoomLit", so.FindProperty("roomLitProfile").objectReferenceValue?.name, "bunyi ruangan terang");
        }

        [Test]
        public void Scene_HasHudPlayerAndCamera_NoArena()
        {
            Assert.IsNotNull(Find<HudView>(), "HUD");
            var roots = opened.GetRootGameObjects();
            Assert.IsTrue(roots.Any(g => g.GetComponentInChildren<PlayerController>(true) != null), "pemain");
            Assert.IsTrue(roots.Any(g => g.GetComponentInChildren<CameraFollow>(true) != null), "kamera");
            Assert.IsFalse(roots.Any(g => g.GetComponentInChildren<ArenaDirector>(true) != null), "arena lama dibuang");
        }

        [Test]
        // M5a: Judul pertama, lantai kedua (TitlePlayModeTests.BuildSettings_TitleFirstFloorSecond).
        public void Scene_IsSecondInBuild_AfterTitle()
        {
            Assert.AreEqual(ScenePath, EditorBuildSettings.scenes[1].path);
        }

        [Test]
        public void Palette_HasPrefabForEveryPropCell()
        {
            var p = AssetDatabase.LoadAssetAtPath<RoomPalette>("Assets/Runecrypt/Data/Rooms/RoomPalette.asset");
            Assert.IsNotNull(p);
            foreach (var c in new[] { RoomCell.Tombstone, RoomCell.Sarcophagus, RoomCell.Brazier, RoomCell.Urn,
                                      RoomCell.FrostPuddle, RoomCell.IceCrystal, RoomCell.LightningPillar })
                Assert.IsNotNull(p.PrefabFor(c), c.ToString());
            Assert.IsNotNull(p.wallTile);
            Assert.AreEqual(5, p.floorTiles.Count(t => t != null));
        }
    }
}
