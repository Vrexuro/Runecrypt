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
    // M3s Task 7: aset skill, prefab efek, dan wiring arena (spec Skill Senjata §5.3, §5.4).
    public class SkillAssetTests
    {
        const string Data = "Assets/Runecrypt/Data/Skills/";
        const string Prefabs = "Assets/Runecrypt/Prefabs/";
        static readonly string[] EffectPrefabs = { "Skill_SemburanApi", "Skill_SabitBara", "Skill_LenteraTerbang", "Skill_BusurArang", "CharcoalArrow" };

        static SkillDefinition Def(string name)
        {
            var d = AssetDatabase.LoadAssetAtPath<SkillDefinition>(Data + name + ".asset");
            Assert.IsNotNull(d, name + " ada");
            return d;
        }

        static GameObject Prefab(string name)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab");
            Assert.IsNotNull(go, name + " ada");
            return go;
        }

        [Test]
        public void SkillDefinitions_MatchSpec()
        {
            void Check<T>(string name, float cooldown, Rarity rarity) where T : SkillEffect
            {
                var d = Def(name);
                Assert.AreEqual(cooldown, d.cooldown, 1e-4f, name);
                Assert.AreEqual(rarity, d.rarity, name);
                Assert.IsNotNull(d.icon, name + " punya ikon");
                Assert.IsNotNull(d.effectPrefab.GetComponent<T>(), name + " memakai " + typeof(T).Name);
            }
            Check<FlameSpray>("SemburanApi", 3f, Rarity.Common);
            Check<EmberScythe>("SabitBara", 4f, Rarity.Common);
            Check<FloatingLantern>("LenteraTerbang", 8f, Rarity.Rare);
            Check<CharcoalBow>("BusurArang", 5f, Rarity.Rare);
        }

        // Spec M2.6 §5.4: efek pemain singkat, di bawah mata musuh, kilatan tidak ikut aturan cahaya.
        [Test]
        public void SkillEffects_ReadabilityRules()
        {
            foreach (var name in EffectPrefabs)
            {
                var go = Prefab(name);
                foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true))
                    Assert.LessOrEqual(ps.main.startLifetime.constantMax, 0.4f, name + "/" + ps.name);
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                    Assert.LessOrEqual(r.sortingOrder, 5, name + "/" + r.name);
                foreach (var flare in go.GetComponentsInChildren<FlareFade>(true))
                {
                    Assert.LessOrEqual(new SerializedObject(flare).FindProperty("duration").floatValue, 0.2f, name);
                    Assert.IsFalse(flare.GetComponent<Light2D>().shadowsEnabled, name);
                    Assert.IsNull(flare.GetComponent<LightSourceBehaviour>(), name);
                }
            }
            Assert.AreEqual(3.5f, Prefab("Skill_LenteraTerbang").GetComponentInChildren<LightSourceBehaviour>(true).Radius, 1e-4f, "cahaya aturan Lentera");
            Assert.AreEqual(1.5f, Prefab("CharcoalArrow").GetComponentInChildren<LightSourceBehaviour>(true).Radius, 1e-4f, "cahaya anak panah");
            var bow = new SerializedObject(Prefab("Skill_BusurArang").GetComponent<CharcoalBow>());
            Assert.IsNotNull(bow.FindProperty("arrowPrefab").objectReferenceValue, "anak panah terpasang");
        }

        Scene opened, previousActive;
        bool closeOnTearDown;

        [TearDown]
        public void CloseArena()
        {
            if (!opened.IsValid()) return;
            if (previousActive.IsValid() && previousActive.isLoaded) SceneManager.SetActiveScene(previousActive);
            if (closeOnTearDown) EditorSceneManager.CloseScene(opened, true);
            opened = default;
        }

        [Test]
        public void Arena_HasSkillPoolAndPickup()
        {
            previousActive = SceneManager.GetActiveScene();
            opened = SceneManager.GetSceneByPath("Assets/Runecrypt/Scenes/M1_Prototype.unity");
            closeOnTearDown = !opened.isLoaded;
            if (closeOnTearDown) opened = EditorSceneManager.OpenScene("Assets/Runecrypt/Scenes/M1_Prototype.unity", OpenSceneMode.Additive);
            var director = opened.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<ArenaDirector>(true)).Single();
            var so = new SerializedObject(director);
            Assert.AreEqual(4, so.FindProperty("skillPool").arraySize);
            Assert.IsNotNull(so.FindProperty("skillPickupPrefab").objectReferenceValue);
        }
    }
}
