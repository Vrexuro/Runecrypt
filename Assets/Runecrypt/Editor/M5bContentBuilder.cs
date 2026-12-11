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

        [MenuItem("Runecrypt/M5b/Build Peti dan Kutukan")]
        public static void BuildChestAndCurse()
        {
            var curse = BuildCurse();
            var go = new GameObject("BossChest") { layer = LayerMask.NameToLayer("Props") };
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("boss_chest_closed");
            sr.sortingOrder = 3;
            go.AddComponent<BoxCollider2D>().size = new Vector2(0.8f, 0.6f);
            var glow = new GameObject("Glow");
            glow.transform.SetParent(go.transform, false);
            var light = glow.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = new Color(1f, 0.8f, 0.4f);
            light.intensity = 0.6f;
            light.pointLightOuterRadius = 1.5f;
            var chest = go.AddComponent<BossChest>();
            var so = new SerializedObject(chest);
            so.FindProperty("closedSprite").objectReferenceValue = S("boss_chest_closed");
            so.FindProperty("openSprite").objectReferenceValue = S("boss_chest_open");
            so.FindProperty("rewardPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "ChestReward.prefab");
            so.FindProperty("mimicPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "Mimik.prefab").GetComponent<Enemy>();
            so.FindProperty("curse").objectReferenceValue = curse;
            so.ApplyModifiedPropertiesWithoutUndo();
            Save(go, "BossChest");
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
