using System.Collections.Generic;
using System.IO;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // M4b-1 (Docs/plans/2026-12-10-m4b-progres-pemain.md Task 3): 6 upgrade api/cahaya bertingkat I–III.
    // Dipanggil dari M1ActorBuilder saat membangun prefab Player.
    public static class M4bProgressBuilder
    {
        const string Dir = "Assets/Runecrypt/Data/Upgrades/";

        [MenuItem("Runecrypt/M4b/Build Upgrades")]
        public static void Menu()
        {
            BuildUpgrades();
            AssetDatabase.SaveAssets();
        }

        public static List<UpgradeDefinition> BuildUpgrades()
        {
            Directory.CreateDirectory(Dir);
            return new List<UpgradeDefinition>
            {
                Up("ApiMembara", "Searing Fire", "Fireball damage +10%.", UpgradePath.Fire, M(Stat.Damage, StatOp.Percent, 0.10f)),
                Up("BaraTakPadam", "Undying Ember", "Burn damage +25%.", UpgradePath.Fire, M(Stat.BurnDamage, StatOp.Percent, 0.25f)),
                Up("NapasTungku", "Furnace Breath", "Blaze cooldown -10%.", UpgradePath.Fire, M(Stat.BlazeCooldown, StatOp.Percent, -0.10f)),
                Up("CahayaMelebar", "Wider Glow", "Your light radius +10%.", UpgradePath.Light, M(Stat.LightRadius, StatOp.Percent, 0.10f)),
                Up("SorotTersingkap", "Exposing Light", "Lit enemies take +5% more damage.", UpgradePath.Light, M(Stat.ExposedDamage, StatOp.Add, 0.05f)),
                Up("LidahTerang", "Bright Shot", "Fireballs cast 20% more light.", UpgradePath.Light, M(Stat.ProjectileLight, StatOp.Percent, 0.20f)),
                // M4b-2a (spec 2026-12-10-m4b2a §4). Langkah Ringan dan Nyala Hidup satu tingkat saja.
                Up("UapMendidih", "Boiling Steam", "Steam damage +50%.", UpgradePath.Fire, M(Stat.SteamDamage, StatOp.Percent, 0.5f)),
                Up("KilatMentari", "Solar Flash", "Light Burst damage +50%.", UpgradePath.Light, M(Stat.LightBurstDamage, StatOp.Percent, 0.5f)),
                Up("LangkahRingan", "Light Step", "Move speed +10%.", UpgradePath.Fire, M(Stat.MoveSpeed, StatOp.Percent, 0.10f), maxTier: 1),
                Up("NyalaHidup", "Living Flame", "Restore 2 HP.", UpgradePath.Light, null, maxTier: 1, heal: 2f),
            };
        }

        const string PrefabDir = "Assets/Runecrypt/Prefabs/Relics/";
        const string UnlitMat = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        // M4b-2a (spec 2026-12-10-m4b2a §5): relic 13–15 membawa prefab perilaku. Dipanggil dari M2ContentBuilder,
        // jadi ikut masuk ke semua pool relic (arena, peti, lantai).
        public static List<RelicDefinition> BuildBehaviourRelics()
        {
            Directory.CreateDirectory(PrefabDir);
            var soot = M2ContentBuilder.Relic("SayapJelaga", "Soot Wings", "Dash cooldown -30%. Dashing leaves a trail of fire.", false,
                M(Stat.DashCooldown, StatOp.Percent, -0.3f));
            var chain = M2ContentBuilder.Relic("RantaiNyala", "Flame Chain", "Enemies that die burning pass their Burn to the nearest lit enemy.", false);
            var skull = M2ContentBuilder.Relic("TengkorakPijar", "Ember Skull", "A burning skull circles you, hurting enemies it touches and giving off light.", false);
            soot.behaviour = BuildSootWings(BuildFirePatch());
            chain.behaviour = BuildFlameChain();
            skull.behaviour = BuildEmberSkull();
            foreach (var r in new[] { soot, chain, skull }) EditorUtility.SetDirty(r);
            return new List<RelicDefinition> { soot, chain, skull };
        }

        static FirePatch BuildFirePatch()
        {
            var go = new GameObject("FirePatch");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = M2ContentBuilder.Sprite("fire_patch_0");
            sr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(UnlitMat); // api menyala sendiri di gelap
            sr.sortingOrder = -5; // di lantai, di bawah musuh dan pemain
            var fb = go.AddComponent<SpriteFlipbook>();
            var so = new SerializedObject(fb);
            var frames = so.FindProperty("frames");
            frames.arraySize = 4;
            for (int i = 0; i < 4; i++) frames.GetArrayElementAtIndex(i).objectReferenceValue = M2ContentBuilder.Sprite("fire_patch_" + i);
            so.FindProperty("fps").floatValue = 10f;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.AddComponent<FirePatch>();
            M1Builder.MakePointLight("Light", go.transform, "#FF8A3D", 0.75f);
            return Save(go, "FirePatch").GetComponent<FirePatch>();
        }

        static GameObject BuildSootWings(FirePatch patch)
        {
            var go = new GameObject("SootWings");
            var trail = go.AddComponent<DashTrail>();
            var so = new SerializedObject(trail);
            so.FindProperty("patchPrefab").objectReferenceValue = patch;
            so.ApplyModifiedPropertiesWithoutUndo();
            return Save(go, "SootWings");
        }

        static GameObject BuildFlameChain()
        {
            var go = new GameObject("FlameChain");
            var chain = go.AddComponent<BurnChain>();
            var so = new SerializedObject(chain);
            so.FindProperty("lineMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(UnlitMat);
            so.ApplyModifiedPropertiesWithoutUndo();
            return Save(go, "FlameChain");
        }

        static GameObject BuildEmberSkull()
        {
            var go = new GameObject("EmberSkull");
            var orbit = go.AddComponent<OrbitSkull>();
            var skull = new GameObject("Skull");
            skull.transform.SetParent(go.transform, false);
            var sr = skull.AddComponent<SpriteRenderer>();
            sr.sprite = M2ContentBuilder.Sprite("ember_skull_0");
            sr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(UnlitMat);
            sr.sortingOrder = 5; // di atas pemain
            var fb = skull.AddComponent<SpriteFlipbook>();
            var fso = new SerializedObject(fb);
            var frames = fso.FindProperty("frames");
            frames.arraySize = 2;
            for (int i = 0; i < 2; i++) frames.GetArrayElementAtIndex(i).objectReferenceValue = M2ContentBuilder.Sprite("ember_skull_" + i);
            fso.FindProperty("fps").floatValue = 4f;
            fso.ApplyModifiedPropertiesWithoutUndo();
            M1Builder.MakePointLight("Light", skull.transform, "#FFB060", 1f);
            var so = new SerializedObject(orbit);
            so.FindProperty("skull").objectReferenceValue = skull.transform;
            so.ApplyModifiedPropertiesWithoutUndo();
            return Save(go, "EmberSkull");
        }

        static GameObject Save(GameObject go, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static StatMod M(Stat s, StatOp op, float v) => new StatMod { stat = s, op = op, value = v };

        static UpgradeDefinition Up(string file, string name, string desc, UpgradePath path, StatMod? mod,
            int maxTier = 3, float heal = 0f)
        {
            var u = M1ActorBuilder.LoadOrCreate<UpgradeDefinition>(Dir + file + ".asset", _ => { });
            u.displayName = name; // data selalu diperbarui pada aset lama
            u.description = desc;
            u.path = path;
            u.maxTier = maxTier;
            u.heal = heal;
            u.mods = mod.HasValue ? new[] { mod.Value } : new StatMod[0];
            EditorUtility.SetDirty(u);
            return u;
        }
    }
}
