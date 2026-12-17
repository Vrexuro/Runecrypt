using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.EditorTools
{
    // M5b: konten akhir run sebagai aset (spec M5b §5–§7). Sprite dari ArtSource/scripts/make_m5b_props.py.
    public static class M5bContentBuilder
    {
        internal const string Art = "Assets/Runecrypt/Art/Finale/";
        const string PrefabDir = "Assets/Runecrypt/Prefabs/";
        const string CurseDir = "Assets/Runecrypt/Data/Curses/";

        [MenuItem("Runecrypt/M5b/Build Properti Akhir Run")]
        public static void BuildProps()
        {
            BuildChestAndCurse();
            BuildGate();
            BuildFurnace();
            BuildBossDoor();
        }

        // Tirai jubah bermata merah di pintu ruang boss (spec §12), dipasang lewat MiniBossDefinition.doorPrefab Sang Pemadam.
        static void BuildBossDoor()
        {
            var go = new GameObject("BossDoorVeil");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("door_veil_0");
            sr.sortingOrder = 1;
            Flipbook(go, "door_veil_", 2, 3f, true);
            go.AddComponent<BossDoorAura>();
            var veil = Save(go, "BossDoorVeil");
            var def = AssetDatabase.LoadAssetAtPath<MiniBossDefinition>("Assets/Runecrypt/Data/MiniBosses/SangPemadam.asset");
            if (def == null) return;
            def.doorPrefab = veil;
            EditorUtility.SetDirty(def);
        }

        static void BuildChestAndCurse()
        {
            var curse = BuildCurse();
            var go = ChestBody("BossChest", 0.6f, 2f);
            var chest = go.AddComponent<BossChest>();
            var so = new SerializedObject(chest);
            so.FindProperty("closedSprite").objectReferenceValue = S("boss_chest_0");
            so.FindProperty("openSprite").objectReferenceValue = S("boss_chest_1");
            so.FindProperty("rewardPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "ChestReward.prefab");
            so.FindProperty("mimicPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "Mimik.prefab").GetComponent<Enemy>();
            so.FindProperty("curse").objectReferenceValue = curse;
            so.ApplyModifiedPropertiesWithoutUndo();
            M5cChestCutsceneBuilder.Wire(go);
            Save(go, "BossChest");

            // Peti ruang harta: gambar sama, cahaya lebih terang karena selalu aman (spec 2026-12-16 §4).
            var safe = ChestBody("TreasureChest", 1f, 3f);
            var tso = new SerializedObject(safe.AddComponent<TreasureChest>());
            tso.FindProperty("openSprite").objectReferenceValue = S("boss_chest_1");
            tso.ApplyModifiedPropertiesWithoutUndo();
            Save(safe, "TreasureChest");
        }

        static GameObject ChestBody(string name, float glow, float radius)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("Props") };
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("boss_chest_0");
            sr.sortingOrder = -1; // di bawah pemain, sama dengan badan tungku
            Part(go, "Shadow", "boss_chest_shadow_0", new Vector2(0.05f, -0.8f), -2).color = new Color(1f, 1f, 1f, 0.55f);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.5f, 1.35f);
            box.offset = new Vector2(0f, -0.175f);
            Glow(go, new Color(1f, 0.8f, 0.4f), glow, radius);
            return go;
        }

        // Gerbang Segel 64x64 (4x4 petak): punggungnya menempel ke dinding atas, jadi padat dari ambang sampai dinding.
        static void BuildGate()
        {
            var go = new GameObject("SealedGate") { layer = LayerMask.NameToLayer("Props") };
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("sealed_gate_0");
            sr.sortingOrder = -1;
            Part(go, "Shadow", "sealed_gate_shadow_0", new Vector2(0.15f, -1.75f), -2).color = new Color(1f, 1f, 1f, 0.55f);
            Flipbook(go, "sealed_gate_", 4, 3f, false, first: 4);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(3.4f, 3.4f);
            box.offset = new Vector2(0f, 0.3f);
            Glow(go, new Color(1f, 0.58f, 0.28f), 1.4f, 5f).transform.localPosition = new Vector2(0f, -0.6f); // di anak tangga
            var so = new SerializedObject(go.AddComponent<SealedGate>());
            var opening = so.FindProperty("opening");
            opening.arraySize = 4;
            for (int i = 0; i < 4; i++) opening.GetArrayElementAtIndex(i).objectReferenceValue = S("sealed_gate_" + i);
            so.ApplyModifiedPropertiesWithoutUndo();
            Save(go, "SealedGate");
        }

        // Tungku 24x24: mati sampai Light (flipbook api nonaktif, Light2D 0).
        // Tungku 2,5 petak: padat setinggi badannya. Pemain selalu digambar di atas badan dan di bawah cerobong ("Top"),
        // jadi ia tampak berdiri di depan atau di belakang tungku tanpa perlu sorting per frame.
        static void BuildFurnace()
        {
            var go = new GameObject("Furnace") { layer = LayerMask.NameToLayer("Props") };
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("furnace_0");
            sr.sortingOrder = -1;
            Part(go, "Top", "furnace_top_0", Vector2.zero, 4);
            Part(go, "Shadow", "furnace_shadow_0", new Vector2(0.05f, -1.15f), -2).color = new Color(1f, 1f, 1f, 0.55f);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(2.25f, 1.5f);
            box.offset = new Vector2(0f, -0.4f);
            Flipbook(go, "furnace_", 4, 8f, false, first: 1);
            var light = Glow(go, new Color(1f, 0.56f, 0.26f), 0f, 7f);
            light.transform.localPosition = new Vector2(0f, -0.5f); // di mulut tungku
            var furnace = go.AddComponent<Furnace>();
            var so = new SerializedObject(furnace);
            so.FindProperty("offSprite").objectReferenceValue = S("furnace_0");
            so.FindProperty("glow").objectReferenceValue = light;
            so.FindProperty("glowIntensity").floatValue = 2.2f;
            so.ApplyModifiedPropertiesWithoutUndo();
            Save(go, "Furnace");
        }

        static SpriteRenderer Part(GameObject go, string name, string sprite, Vector2 at, int order)
        {
            var child = new GameObject(name);
            child.transform.SetParent(go.transform, false);
            child.transform.localPosition = at;
            var sr = child.AddComponent<SpriteRenderer>();
            sr.sprite = S(sprite);
            sr.sortingOrder = order;
            return sr;
        }

        static Light2D Glow(GameObject go, Color color, float intensity, float radius)
        {
            var child = new GameObject("Glow");
            child.transform.SetParent(go.transform, false);
            var light = child.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.pointLightOuterRadius = radius;
            return light;
        }

        static void Flipbook(GameObject go, string prefix, int count, float fps, bool enabled, int first = 0)
        {
            var fb = go.AddComponent<SpriteFlipbook>();
            var so = new SerializedObject(fb);
            var arr = so.FindProperty("frames");
            arr.arraySize = count;
            for (int i = 0; i < count; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = S(prefix + (first + i));
            so.FindProperty("fps").floatValue = fps;
            so.ApplyModifiedPropertiesWithoutUndo();
            fb.enabled = enabled;
        }

        static CurseDefinition BuildCurse()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Runecrypt/Data/Curses")) AssetDatabase.CreateFolder("Assets/Runecrypt/Data", "Curses");
            string path = CurseDir + "KutukanRedup.asset";
            var curse = AssetDatabase.LoadAssetAtPath<CurseDefinition>(path);
            if (curse == null)
            {
                curse = ScriptableObject.CreateInstance<CurseDefinition>();
                AssetDatabase.CreateAsset(curse, path);
            }
            curse.displayName = "DIMMING CURSE";
            curse.icon = S("curse_dim");
            curse.lightFactor = 0.8f;
            EditorUtility.SetDirty(curse);
            AssetDatabase.SaveAssets();
            return curse;
        }

        internal static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png");

        internal static GameObject Save(GameObject go, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
