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
        static readonly string[] EffectPrefabs = { "Skill_SabitBara", "Skill_BusurArang", "CharcoalArrow", "EmberPatch", "Skill_BintangRuntuh", "Skill_CakramBara", "SkillHitSparks", "ArrowStuck", "SlashX", "IceTink", "Skill_NagaTimur" };
        // Cahaya aturan hanya boleh ada di sini (spec Efek Skill §5.1).
        static readonly string[] RuleLightAllowed = { "CharcoalArrow", "EmberPatch", "ArrowStuck" };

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
            Check<EmberScythe>("SabitBara", 4f, Rarity.Common);
            Check<CharcoalBow>("BusurArang", 5f, Rarity.Rare);
            Check<FallingStar>("BintangRuntuh", 7f, Rarity.Rare);
            Check<CinderDisc>("CakramBara", 3f, Rarity.Common);
            Check<EmberDragon>("NagaTimur", 10f, Rarity.Epic);
        }

        // Spec Efek Skill §5.2 (revisi M2.6 §5.4): aksi singkat, sisa di lantai boleh lama tapi di lapisan bawah,
        // semuanya di bawah mata musuh, kilatan tidak ikut aturan cahaya.
        [Test]
        public void SkillEffects_ReadabilityRules()
        {
            foreach (var name in EffectPrefabs)
            {
                var go = Prefab(name);
                foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true))
                    if (ps.main.startLifetime.constantMax > 0.4f)
                        Assert.LessOrEqual(ps.GetComponent<ParticleSystemRenderer>().sortingOrder, 1, name + "/" + ps.name + ": sisa > 0,4 dtk harus order <= 1");
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                    Assert.LessOrEqual(r.sortingOrder, 5, name + "/" + r.name);
                if (System.Array.IndexOf(RuleLightAllowed, name) < 0)
                    Assert.IsEmpty(go.GetComponentsInChildren<LightSourceBehaviour>(true), name + ": tanpa cahaya aturan");
                foreach (var flare in go.GetComponentsInChildren<FlareFade>(true))
                {
                    Assert.LessOrEqual(new SerializedObject(flare).FindProperty("duration").floatValue, 0.2f, name);
                    Assert.IsFalse(flare.GetComponent<Light2D>().shadowsEnabled, name);
                    Assert.IsNull(flare.GetComponent<LightSourceBehaviour>(), name);
                }
            }
            Assert.AreEqual(1.5f, Prefab("CharcoalArrow").GetComponentInChildren<LightSourceBehaviour>(true).Radius, 1e-4f, "cahaya anak panah");
            var bow = new SerializedObject(Prefab("Skill_BusurArang").GetComponent<CharcoalBow>());
            Assert.IsNotNull(bow.FindProperty("arrowPrefab").objectReferenceValue, "anak panah terpasang");
        }

        // M3s2 Task 9: setiap fase skill punya bunyi khas (spec Efek Skill §5.6).
        [TestCase("DiscThrow", "sfx_disc_throw")]
        [TestCase("DiscCatch", "sfx_disc_catch")]
        [TestCase("ScytheCast", "sfx_scythe")]
        [TestCase("BowDraw", "sfx_bow_draw")]
        [TestCase("BowFull", "sfx_bow_full")]
        [TestCase("BowRelease", "sfx_bow_release")]
        [TestCase("StarFall", "sfx_star_fall")]
        [TestCase("StarImpact", "sfx_star_impact")]
        [TestCase("BlazeBurst", "sfx_blaze")]
        // SFX hibrida CC0 (laporan SFX): varian acak dan bunyi yang dulu kosong.
        [TestCase("ScytheCast", "sfx_scythe_3")]
        [TestCase("DragonSummon", "sfx_dragon_summon")]
        [TestCase("DragonBite", "sfx_dragon_bite_2")]
        [TestCase("IceTink", "sfx_ice_tink")]
        [TestCase("PlayerHurt", "sfx_player_hurt")]
        public void SkillProfiles_HaveOwnClips(string profile, string clip)
        {
            var p = AssetDatabase.LoadAssetAtPath<FeedbackProfile>("Assets/Runecrypt/Data/Feedback/" + profile + ".asset");
            Assert.IsNotNull(p, profile);
            Assert.IsNotNull(p.clips, profile);
            Assert.IsTrue(p.clips.Any(c => c != null && c.name == clip), profile + " memakai " + clip);
        }

        // M3s2 Task 8: Semburan Api dan Lentera Terbang diganti Cakram Bara dan Bintang Runtuh.
        [Test]
        public void Pool_HasNoRemovedSkills()
        {
            Assert.IsNull(AssetDatabase.LoadAssetAtPath<SkillDefinition>(Data + "SemburanApi.asset"), "Semburan Api dihapus");
            Assert.IsNull(AssetDatabase.LoadAssetAtPath<SkillDefinition>(Data + "LenteraTerbang.asset"), "Lentera Terbang dihapus");
        }

        // M3s2 Task 7: Kobaran baru (spec Efek Skill §5.5).
        [Test]
        public void Blaze_HasTonguesShockAndScorch()
        {
            var blaze = Prefab("BlazeRing").transform;
            Assert.IsNotNull(blaze.Find("Tongues"), "cincin lidah api");
            Assert.IsNotNull(blaze.Find("Shock"), "gelombang kejut");
            var scorch = blaze.Find("Scorch");
            Assert.IsNotNull(scorch, "lingkar hangus");
            Assert.LessOrEqual(scorch.GetComponent<SpriteRenderer>().sortingOrder, 1, "sisa di lantai");
        }

        // M3s2: ikon api kecil menyala bersama burnLight musuh (spec Efek Skill §5.1).
        [Test]
        public void Enemies_HaveBurnIconUnderBurnLight()
        {
            int checkedCount = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Runecrypt/Prefabs" }))
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                var enemy = go.GetComponent<Enemy>();
                if (enemy == null) continue;
                var burn = new SerializedObject(enemy).FindProperty("burnLight").objectReferenceValue as GameObject;
                Assert.IsNotNull(burn, go.name + ": burnLight");
                var icon = burn.GetComponentInChildren<SpriteFlipbook>(true);
                Assert.IsNotNull(icon, go.name + ": ikon terbakar");
                Assert.AreEqual(3, new SerializedObject(icon).FindProperty("frames").arraySize, go.name);
                Assert.LessOrEqual(icon.GetComponent<SpriteRenderer>().sortingOrder, 9, go.name + ": di bawah mata musuh");
                checkedCount++;
            }
            Assert.Greater(checkedCount, 0, "ada prefab musuh");
        }

        [Test]
        public void Player_BodyIsChildWithPose()
        {
            var player = Prefab("Player");
            var body = player.transform.Find("Body");
            Assert.IsNotNull(body, "child Body");
            var sr = body.GetComponent<SpriteRenderer>();
            Assert.IsNotNull(sr);
            Assert.AreSame(sr, new SerializedObject(player.GetComponent<PlayerController>()).FindProperty("bodySprite").objectReferenceValue);
            Assert.IsNull(player.GetComponent<SpriteRenderer>(), "sprite tidak lagi di root");
            Assert.IsNotNull(player.GetComponent<PlayerPose>());
            Assert.IsNotNull(body.Find("Hand"), "titik tangan");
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
            Assert.AreEqual(5, so.FindProperty("skillPool").arraySize); // M3s2: sementara 5 (T3), lalu 6 (T4), 4 (T8), 5 (T10)
            Assert.IsNotNull(so.FindProperty("skillPickupPrefab").objectReferenceValue);
        }

        // Spec Pickup §5.7: lima ikon baru 16×16 sebagai satu set; tepi luar tiap bentuk bergaris #1A1420,
        // tanpa titik merah mata musuh (#E0474C) yang berdiri sendiri; terpasang di SkillDefinition.icon.
        [Test]
        public void SkillIcons_AreSixteenAndOutlined()
        {
            var outline = new Color32(0x1A, 0x14, 0x20, 255);
            var defs = new[] { ("CakramBara", "disc"), ("SabitBara", "scythe"), ("BusurArang", "bow"), ("BintangRuntuh", "star"), ("NagaTimur", "dragon") };
            foreach (var (def, file) in defs)
            {
                string path = $"Assets/Runecrypt/Art/Skills/skill_{file}_0.png";
                Assert.AreEqual(path, AssetDatabase.GetAssetPath(Def(def).icon), def + " memakai ikon baru");
                var tex = new Texture2D(2, 2);
                Assert.IsTrue(ImageConversion.LoadImage(tex, System.IO.File.ReadAllBytes(path)));
                Assert.AreEqual(16, tex.width, file);
                Assert.AreEqual(16, tex.height, file);
                Color32 At(int x, int y) => x < 0 || y < 0 || x >= 16 || y >= 16 ? default : (Color32)tex.GetPixel(x, y);
                bool Red(Color32 c) => c.a > 0 && c.r == 0xE0 && c.g == 0x47 && c.b == 0x4C;
                int opaque = 0;
                for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                {
                    var c = At(x, y);
                    if (c.a == 0) continue;
                    opaque++;
                    bool edge = At(x - 1, y).a == 0 || At(x + 1, y).a == 0 || At(x, y - 1).a == 0 || At(x, y + 1).a == 0;
                    if (edge) Assert.AreEqual(outline, c, $"{file}: tepi luar ({x},{y}) harus garis gelap");
                    bool lonelyRed = Red(c) && !Red(At(x - 1, y)) && !Red(At(x + 1, y)) && !Red(At(x, y - 1)) && !Red(At(x, y + 1));
                    Assert.IsFalse(lonelyRed, $"{file}: titik #E0474C di ({x},{y}) mirip mata musuh");
                }
                Assert.Greater(opaque, 40, file + " berisi bentuk");
                Object.DestroyImmediate(tex);
            }
        }
    }
}
