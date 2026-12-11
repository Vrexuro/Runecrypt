using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M5b: aset hasil builder (spec M5b §5).
    public class M5bContentTests
    {
        [Test]
        public void Curse_IsDimmingCurse()
        {
            var c = AssetDatabase.LoadAssetAtPath<CurseDefinition>("Assets/Runecrypt/Data/Curses/KutukanRedup.asset");
            Assert.IsNotNull(c);
            Assert.AreEqual("DIMMING CURSE", c.displayName);
            Assert.AreEqual(0.8f, c.lightFactor, 1e-4f);
            Assert.IsNotNull(c.icon);
        }

        [Test]
        public void BossChest_PrefabWired()
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/BossChest.prefab");
            Assert.IsNotNull(go);
            var so = new SerializedObject(go.GetComponent<BossChest>());
            foreach (var f in new[] { "closedSprite", "openSprite", "rewardPrefab", "mimicPrefab", "curse" })
                Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
        }
    }
}
