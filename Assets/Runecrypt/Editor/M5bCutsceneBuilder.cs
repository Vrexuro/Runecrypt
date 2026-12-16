using System.Collections.Generic;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.EditorTools
{
    // M5b Task 7 (spec M5b §10): aset cutscene Penyatuan dan Penutup, aktor, dan efek partikel.
    // Sprite yang dipakai sudah ada (codeart_guru.py, make_pemadam.py); nama anchor/aktor/lampu/event mengikuti FinaleDirector.
    public static class M5bCutsceneBuilder
    {
        const string Dir = "Assets/Runecrypt/Data/Cutscenes/";
        const string FxDir = "Assets/Runecrypt/Prefabs/Fx/";
        const string Bosses = "Assets/Runecrypt/Art/Bosses/";
        const string UnlitMat = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        const string Speaker = "Guru";

        [MenuItem("Runecrypt/M5b/Build Cutscene")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Runecrypt/Data/Cutscenes")) AssetDatabase.CreateFolder("Assets/Runecrypt/Data", "Cutscenes");
            if (!AssetDatabase.IsValidFolder("Assets/Runecrypt/Prefabs/Fx")) AssetDatabase.CreateFolder("Assets/Runecrypt/Prefabs", "Fx");
            var violet = new Color(0.75f, 0.6f, 1f);
            var amber = new Color(1f, 0.7f, 0.35f);
            BuildFx("BoneAbsorb", "bone_shard_0", Color.white, 6, 0.7f, null);
            BuildFx("WickAbsorb", "free_flame_0", new Color(0.55f, 0.7f, 1f), 5, 0.6f, null);
            BuildFx("DarkBurst", "dark_orb_0", Color.white, 10, 1.4f, violet);
            BuildFx("EmberHandover", "free_flame_0", Color.white, 3, 0.3f, amber);
            BuildActors(violet, amber);
            BuildFusion();
            BuildEnding();
            AssetDatabase.SaveAssets();
            Debug.Log("[M5bCutsceneBuilder] Cutscene dibangun.");
        }

        static void BuildFusion()
        {
            var d = Asset("Penyatuan", "fusion");
            d.steps = new List<CutsceneStep>
            {
                new LetterboxStep { show = true, seconds = 0.4f },
                new CameraPanStep { anchor = "guru", seconds = 1.5f },
                new WaitStep { seconds = 2f },
                new MoveActorStep { actor = "pemadam_smoke", anchor = "guru", seconds = 2.5f },
                new ShowLineStep { speaker = Speaker, text = "...Muridku? Jangan mendekat. Lari!", holdSeconds = 3f },
                new ParticlesStep { prefab = "BoneAbsorb", from = "left", to = "guru", seconds = 2f },
                new ParticlesStep { prefab = "WickAbsorb", from = "right", to = "guru", seconds = 2f },
                new ShakeStep { trauma = 0.6f },
                new FlashStep { seconds = 0.2f },
                new ActorActiveStep { actor = "pemadam_smoke", active = false },
                new SpriteSwapStep { actor = "guru_dark", sprite = S("guru_dark_0") },
                new ActorActiveStep { actor = "guru_eyes", active = true },
                new WaitStep { seconds = 1.5f },
                new LightTweenStep { light = "guru", intensity = 1.5f, color = new Color(0.75f, 0.6f, 1f), seconds = 1.5f },
                new InvokeStep { key = "spawn_guru" },
                new ShowTitleStep { title = "THE FALLEN KEEPER", seconds = 2.5f },
                new CameraReturnStep { seconds = 0.8f },
                new LetterboxStep { show = false, seconds = 0.4f },
            };
            d.shortSteps = new List<CutsceneStep>
            {
                new LetterboxStep { show = true, seconds = 0.4f },
                new FlashStep { seconds = 0.2f },
                new ActorActiveStep { actor = "pemadam_smoke", active = false },
                new InvokeStep { key = "spawn_guru" },
                new ShowTitleStep { title = "THE FALLEN KEEPER", seconds = 2f },
                new LetterboxStep { show = false, seconds = 0.4f },
            };
            EditorUtility.SetDirty(d);
        }

        static void BuildEnding()
        {
            var d = Asset("Penutup", "ending");
            d.steps = new List<CutsceneStep>
            {
                new LetterboxStep { show = true, seconds = 0.4f },
                new FlashStep { seconds = 0.2f },
                new ShakeStep { trauma = 0.5f },
                new ParticlesStep { prefab = "DarkBurst", from = "guru", seconds = 1.5f },
                new InvokeStep { key = "free_guru" },
                new CameraPanStep { anchor = "guru", seconds = 1.2f },
                new WaitStep { seconds = 1.5f },
                new ShowLineStep { speaker = Speaker, text = "Kau datang sejauh ini... Api ini milikmu sekarang.", holdSeconds = 3.5f },
                new ShowLineStep { speaker = Speaker, text = "Jaga ia. Bukan untuk membakar, tapi untuk menjaga.", holdSeconds = 3.5f },
                new ParticlesStep { prefab = "EmberHandover", from = "guru", to = "player", seconds = 2f },
                new InvokeStep { key = "player_glow" },
                new WaitStep { seconds = 1.5f },
                new CameraPanStep { anchor = "furnace", seconds = 1.5f },
                new MoveActorStep { actor = "player", anchor = "furnace_front", seconds = 2f },
                new InvokeStep { key = "light_furnace" },
                new WaitStep { seconds = 1f },
                new LightTweenStep { light = "global", intensity = 1.1f, color = new Color(1f, 0.88f, 0.72f), seconds = 4f },
                new WaitStep { seconds = 2f },
                new FadeStep { toAlpha = 1f, seconds = 1f },
            };
            d.shortSteps = new List<CutsceneStep>();
            EditorUtility.SetDirty(d);
        }

        // Sang guru sebelum dirasuki (manusia gelap berlutut), asap Sang Pemadam, sang guru bebas.
        static void BuildActors(Color violet, Color amber)
        {
            var dark = Sprite("GuruDark", "guru_free_0", new Color(0.3f, 0.26f, 0.36f), false);
            var eyes = Sprite("Eyes", "guru_eyes_0", Color.white, true);
            eyes.transform.SetParent(dark.transform, false);
            eyes.GetComponent<SpriteRenderer>().sortingOrder = 6;
            eyes.SetActive(false);
            GroundShadow(dark);
            Light(dark, violet, 0f, 4f);
            Save(dark, "Prefabs/GuruDark");

            var smoke = Sprite("PemadamSmoke", "pemadam_0", new Color(1f, 1f, 1f, 0.75f), false);
            smoke.GetComponent<SpriteRenderer>().sortingOrder = 5;
            Save(smoke, "Prefabs/PemadamSmoke");

            var free = Sprite("GuruFree", "guru_free_0", Color.white, false);
            var fb = free.AddComponent<SpriteFlipbook>();
            var so = new SerializedObject(fb);
            var arr = so.FindProperty("frames");
            arr.arraySize = 2;
            for (int i = 0; i < 2; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = S("guru_free_" + i);
            so.FindProperty("fps").floatValue = 1.5f;
            so.ApplyModifiedPropertiesWithoutUndo();
            GroundShadow(free);
            Light(free, amber, 0.8f, 2f);
            Save(free, "Prefabs/GuruFree");
        }

        // Gugus sprite unlit melingkar (serap/pancar), dipindah ParticlesStep dari titik ke titik.
        static void BuildFx(string name, string sprite, Color color, int count, float radius, Color? light)
        {
            var root = new GameObject(name);
            for (int i = 0; i < count; i++)
            {
                float a = i * Mathf.PI * 2f / count;
                var part = Sprite("Part" + i, sprite, color, true);
                part.transform.SetParent(root.transform, false);
                part.transform.localPosition = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
                part.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
            }
            if (light.HasValue) Light(root, light.Value, 1.2f, radius * 3f);
            Save(root, "Prefabs/Fx/" + name);
        }

        static GameObject Sprite(string name, string sprite, Color color, bool unlit)
        {
            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(sprite);
            sr.color = color;
            sr.sortingOrder = 5;
            if (unlit) sr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(UnlitMat);
            return go;
        }

        // Bayangan tapak di lutut sang guru (baris 58 dari 64), supaya ia tidak terlihat melayang.
        static void GroundShadow(GameObject go)
        {
            var shadow = Sprite("Shadow", "", new Color(1f, 1f, 1f, 0.55f), false);
            shadow.transform.SetParent(go.transform, false);
            shadow.transform.localPosition = new Vector2(0f, -1.65f);
            var sr = shadow.GetComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runecrypt/Art/Finale/boss_chest_shadow_0.png");
            sr.sortingOrder = -2;
        }

        static void Light(GameObject go, Color color, float intensity, float radius)
        {
            var child = new GameObject("Glow");
            child.transform.SetParent(go.transform, false);
            var l = child.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.pointLightOuterRadius = radius;
        }

        static CutsceneDefinition Asset(string file, string id)
        {
            string path = Dir + file + ".asset";
            var d = AssetDatabase.LoadAssetAtPath<CutsceneDefinition>(path);
            if (d == null)
            {
                d = ScriptableObject.CreateInstance<CutsceneDefinition>();
                AssetDatabase.CreateAsset(d, path);
            }
            d.id = id;
            return d;
        }

        static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Bosses + name + ".png");

        static void Save(GameObject go, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Runecrypt/" + path + ".prefab");
            Object.DestroyImmediate(go);
        }
    }
}
