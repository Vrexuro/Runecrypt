using System.IO;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M5a Task 5: data dan prefab Sang Pemadam hasil builder (spec M5a §4).
    public class PemadamContentTests
    {
        const string Prefab = "Assets/Runecrypt/Prefabs/SangPemadam.prefab";

        [Test]
        public void Pemadam_DataMatchesSpec()
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            Assert.IsNotNull(go, "prefab ada");
            var boss = go.GetComponent<MiniBoss>();
            var enemy = go.GetComponent<Enemy>();
            Assert.IsNotNull(go.GetComponent<PemadamBrain>());
            Assert.AreEqual("The Extinguisher", boss.Definition.displayName);
            CollectionAssert.AreEqual(new[] { 0.66f, 0.33f }, boss.Definition.phaseThresholds);
            Assert.AreEqual(2f, boss.Definition.introSeconds, 1e-4f);
            Assert.AreEqual(360f, enemy.Definition.maxHp, 1e-4f);
            Assert.AreEqual(2f, enemy.Definition.contactDamage, 1e-4f);
            Assert.AreEqual(5f, enemy.Definition.controlCooldown, 1e-4f, "buta dibatasi seperti mini boss; stun lolos lewat PemadamBrain");
            Assert.IsNull(new SerializedObject(boss).FindProperty("heartPrefab").objectReferenceValue, "tanpa hati jatuhan");
        }

        [Test]
        public void Pemadam_AttacksWired()
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            var so = new SerializedObject(go.GetComponent<PemadamBrain>());
            foreach (var f in new[] { "darkRing", "slam", "bigSlam", "pelitaPrefab", "iceCrystalPrefab", "pillarPrefab" })
                Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
            Assert.AreEqual(4, so.FindProperty("propOffsets").arraySize);
        }

        // Setiap offset prop (dari tengah ruang boss, sel 15,8) jatuh di sel lantai '.', ≥ 3,5 tile dari pintu.
        [Test]
        public void Pemadam_PropOffsetsLandOnFloor()
        {
            var rows = File.ReadAllLines("Assets/Runecrypt/Data/Rooms/Maps/khusus_boss.txt");
            var so = new SerializedObject(AssetDatabase.LoadAssetAtPath<GameObject>(Prefab).GetComponent<PemadamBrain>());
            var offs = so.FindProperty("propOffsets");
            for (int i = 0; i < offs.arraySize; i++)
            {
                var o = offs.GetArrayElementAtIndex(i).vector2Value;
                foreach (int sy in new[] { 1, -1 }) // arah baris peta vs dunia tidak penting: cek kedua kemungkinan
                {
                    int x = 15 + Mathf.RoundToInt(o.x), y = 8 + sy * Mathf.RoundToInt(o.y);
                    Assert.AreEqual('.', rows[y][x], $"offset {o} di sel ({x},{y})");
                    for (int ry = 0; ry < rows.Length; ry++)
                        for (int rx = 0; rx < rows[ry].Length; rx++)
                            if (rows[ry][rx] == 'D')
                                Assert.GreaterOrEqual(Vector2.Distance(new Vector2(x, y), new Vector2(rx, ry)), 3.5f, $"offset {o} dekat pintu");
                }
            }
        }
    }
}
