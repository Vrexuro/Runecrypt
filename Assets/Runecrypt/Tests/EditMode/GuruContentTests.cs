using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M5b Task 5: aset Sang Guru hasil builder (spec M5b §8).
    public class GuruContentTests
    {
        [Test]
        public void Content_MatchesSpec()
        {
            var mb = AssetDatabase.LoadAssetAtPath<MiniBossDefinition>("Assets/Runecrypt/Data/MiniBosses/SangGuru.asset");
            Assert.IsNotNull(mb);
            Assert.AreEqual("THE FALLEN KEEPER", mb.displayName);
            CollectionAssert.AreEqual(new[] { 0.66f, 0.33f }, mb.phaseThresholds);
            Assert.AreEqual(0f, mb.introSeconds);
            var def = AssetDatabase.LoadAssetAtPath<EnemyDefinition>("Assets/Runecrypt/Data/Enemies/SangGuru.asset");
            Assert.IsNotNull(def);
            Assert.AreEqual(480f, def.maxHp);
            Assert.AreEqual(1.4f, def.moveSpeed, 1e-4f);
            Assert.AreEqual(2f, def.contactDamage);
            Assert.AreEqual(5f, def.controlCooldown);
            var go = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/SangGuru.prefab");
            Assert.IsNotNull(go);
            var brain = go.GetComponent<GuruBrain>();
            Assert.IsNotNull(brain);
            var so = new SerializedObject(brain);
            foreach (var f in new[] { "swing", "charge", "snuffer", "darkRing", "slam" })
                Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
            Assert.IsNull(new SerializedObject(go.GetComponent<MiniBoss>()).FindProperty("heartPrefab")?.objectReferenceValue, "tanpa hati");
        }
    }
}
