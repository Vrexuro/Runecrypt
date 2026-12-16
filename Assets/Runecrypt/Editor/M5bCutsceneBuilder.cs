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
            BuildFx("BoneAbsorb", "bone_shard_0", Color.white, 14, 0.8f, new Color(1f, 0.86f, 0.68f));
            BuildFx("WickAbsorb", "cold_flame_0", new Color(0.55f, 0.75f, 1f), 10, 0.7f, new Color(0.55f, 0.75f, 1f));
            BuildFx("DarkBurst", "fx_dust_0", new Color(0.4f, 0.32f, 0.6f, 0.5f), 14, 0.8f, violet, lead: false);
            BuildFx("EmberHandover", "free_flame_0", Color.white, 5, 0.2f, amber);
            BuildActors(violet, amber);
            BuildFusion();
            BuildEnding();
            AssetDatabase.SaveAssets();
            Debug.Log("[M5bCutsceneBuilder] Cutscene dibangun.");
        }

        // Urutan (research_notes/Perbaikan ruang terdalam 2D/cutscene.md): kenali sang guru dulu, baru ancamannya,
        // lalu dua arwah mini boss terserap satu per satu, siluet, dan sosok barunya.
        static void BuildFusion()
        {
            Color moon = new Color(0.62f, 0.6f, 0.95f), amber = new Color(1f, 0.72f, 0.4f), violet = new Color(0.78f, 0.6f, 1f);
            var d = Asset("Penyatuan", "fusion");
            d.steps = new List<CutsceneStep>
            {
                new LetterboxStep { show = true, seconds = 0.4f },
                new ParallelStep(
                    new CameraPanStep { anchor = "guru", seconds = 1.5f },
                    Light("stage", 0.75f, moon, 1.5f),
                    Light("guru", 1.1f, amber, 1.5f)),
                new WaitStep { seconds = 0.8f },
                new MoveActorStep { actor = "pemadam_smoke", anchor = "smoke_near", seconds = 1.6f },
                Line("...Muridku? Jangan mendekat. Lari!", 2.4f),
                // Sang Pemadam masuk: baranya padam.
                new ParallelStep(
                    new MoveActorStep { actor = "pemadam_smoke", anchor = "guru", seconds = 1.1f },
                    Light("guru", 0.15f, violet, 1.1f),
                    Light("stage", 0.5f, moon, 1.1f)),
                new SpriteSwapStep { actor = "guru_dark", sprite = S("guru_spent_0") },
                new ActorFadeStep { actor = "pemadam_smoke", alpha = 0f, seconds = 0.4f },
                new ActorActiveStep { actor = "pemadam_smoke", active = false },
            };
            Absorb(d.steps, "left", "BoneAbsorb", new Color(1f, 0.86f, 0.68f));
            Absorb(d.steps, "right", "WickAbsorb", new Color(0.55f, 0.75f, 1f));
            d.steps.AddRange(new CutsceneStep[]
            {
                new WaitStep { seconds = 0.4f },
                new ShakeStep { trauma = 0.6f },
                new SpriteSwapStep { actor = "guru_dark", sprite = S("guru_dark_0") },
                new ActorActiveStep { actor = "guru_eyes", active = true },
                new FlashStep { seconds = 0.25f },
                new WaitStep { seconds = 1.1f },
                new InvokeStep { key = "spawn_guru" },
                new ShakeStep { trauma = 0.4f },
                new ParallelStep(Light("guru", 1.6f, violet, 0.8f), Light("stage", 0.7f, violet, 0.8f)),
                new ShowTitleStep { title = "THE FALLEN KEEPER", seconds = 2.2f },
                new ParallelStep(
                    new CameraReturnStep { seconds = 0.8f },
                    Light("stage", 0f, violet, 0.8f),
                    new LetterboxStep { show = false, seconds = 0.8f }),
            });
            d.shortSteps = new List<CutsceneStep>
            {
                new ActorActiveStep { actor = "pemadam_smoke", active = false },
                new SpriteSwapStep { actor = "guru_dark", sprite = S("guru_dark_0") },
                new ActorActiveStep { actor = "guru_eyes", active = true },
                new ParallelStep(
                    new LetterboxStep { show = true, seconds = 0.4f },
                    new CameraPanStep { anchor = "guru", seconds = 0.8f },
                    Light("stage", 0.6f, moon, 0.8f)),
                new InvokeStep { key = "spawn_guru" },
                new FlashStep { seconds = 0.25f },
                Light("guru", 1.6f, violet, 0.3f),
                new ShowTitleStep { title = "THE FALLEN KEEPER", seconds = 2f },
                new ParallelStep(
                    new CameraReturnStep { seconds = 0.6f },
                    Light("stage", 0f, violet, 0.6f),
                    new LetterboxStep { show = false, seconds = 0.6f }),
            };
            EditorUtility.SetDirty(d);
        }

        // Arwah mini boss menyala di sisinya, lalu terurai dan mengalir masuk ke sang guru.
        static void Absorb(List<CutsceneStep> steps, string side, string fx, Color glow)
        {
            steps.Add(new ParallelStep(
                new ActorFadeStep { actor = "remnant_" + side, alpha = 0.9f, seconds = 0.6f },
                Light("remnant_" + side, 0.9f, glow, 0.6f)));
            steps.Add(new WaitStep { seconds = 0.5f });
            steps.Add(new ParallelStep(
                new ParticlesStep { prefab = fx, from = side, to = "guru", seconds = 1.8f },
                new ActorFadeStep { actor = "remnant_" + side, alpha = 0f, seconds = 1f },
                Light("remnant_" + side, 0f, glow, 1.2f)));
        }

        static LightTweenStep Light(string light, float intensity, Color color, float seconds) =>
            new LightTweenStep { light = light, intensity = intensity, color = color, seconds = seconds };

        static ShowLineStep Line(string text, float hold) => new ShowLineStep
        {
            speaker = Speaker, text = text, holdSeconds = hold,
            portrait = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runecrypt/Art/UI/guru_portrait_0.png"),
        };

        static void BuildEnding()
        {
            Color warm = new Color(1f, 0.82f, 0.6f);
            var d = Asset("Penutup", "ending");
            d.steps = new List<CutsceneStep>
            {
                new ShakeStep { trauma = 0.5f },
                new InvokeStep { key = "free_guru" }, // di balik kilatan: asapnya larut dan sang guru sudah ada di dalamnya
                new FlashStep { seconds = 0.25f },
                new ParallelStep(
                    new LetterboxStep { show = true, seconds = 0.4f },
                    new CameraPanStep { anchor = "guru", seconds = 1.5f },
                    new ParticlesStep { prefab = "DarkBurst", from = "guru", seconds = 1.5f },
                    Light("stage", 0.7f, new Color(0.7f, 0.66f, 0.95f), 1.5f)),
                new MoveActorStep { actor = "player", anchor = "guru_side", seconds = 1.4f },
                new WaitStep { seconds = 0.6f },
                Line("Kau datang sejauh ini... Api ini milikmu sekarang.", 3f),
                // Baranya benar-benar berpindah: tangan sang guru kosong, cahaya pemain melebar.
                new SpriteSwapStep { actor = "guru_free", sprite = S("guru_spent_0") },
                new ParallelStep(
                    new ParticlesStep { prefab = "EmberHandover", from = "guru", to = "player", seconds = 1.8f },
                    Light("guru_free", 0.25f, warm, 1.8f)),
                new InvokeStep { key = "player_glow" },
                new WaitStep { seconds = 0.8f },
                Line("Jaga ia. Bukan untuk membakar, tapi untuk menjaga.", 3f),
                new ParallelStep(
                    new CameraPanStep { anchor = "furnace", seconds = 2f },
                    new MoveActorStep { actor = "player", anchor = "furnace_front", seconds = 2f }),
                new InvokeStep { key = "light_furnace" },
                new WaitStep { seconds = 1.2f },
                new ParallelStep(
                    Light("global", 1.1f, new Color(1f, 0.88f, 0.72f), 4f),
                    Light("stage", 0f, warm, 4f)),
                new WaitStep { seconds = 2f },
                new FadeStep { toAlpha = 1f, seconds = 1f },
            };
            d.shortSteps = new List<CutsceneStep>();
            EditorUtility.SetDirty(d);
        }

        // Sang guru sebelum dirasuki (manusia, baranya masih menyala), asap Sang Pemadam, arwah dua mini boss, sang guru bebas.
        static void BuildActors(Color violet, Color amber)
        {
            var dark = Keeper("GuruDark", amber, 0f, 4f);
            var eyes = Sprite("Eyes", "guru_eyes_0", Color.white, true);
            eyes.transform.SetParent(dark.transform, false);
            eyes.GetComponent<SpriteRenderer>().sortingOrder = 6;
            eyes.SetActive(false);
            Save(dark, "Prefabs/GuruDark");

            var smoke = Sprite("PemadamSmoke", "pemadam_0", new Color(1f, 1f, 1f, 0.85f), false);
            smoke.GetComponent<SpriteRenderer>().sortingOrder = 7;
            Save(smoke, "Prefabs/PemadamSmoke");

            Remnant("RemnantOssuarium", "ossuarium_idle_0", new Color(1f, 0.9f, 0.78f, 0f));
            Remnant("RemnantPemungut", "pemungut_idle_0", new Color(0.72f, 0.85f, 1f, 0f));

            Save(Keeper("GuruFree", amber, 0.9f, 3f), "Prefabs/GuruFree");
        }

        // Sang guru manusia: napas dua frame, bayangan tapak, cahaya bara.
        static GameObject Keeper(string name, Color light, float intensity, float radius)
        {
            var go = Sprite(name, "guru_free_0", Color.white, false);
            var so = new SerializedObject(go.AddComponent<SpriteFlipbook>());
            var arr = so.FindProperty("frames");
            arr.arraySize = 2;
            for (int i = 0; i < 2; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = S("guru_free_" + i);
            so.FindProperty("fps").floatValue = 1.5f;
            so.ApplyModifiedPropertiesWithoutUndo();
            GroundShadow(go);
            Light(go, light, intensity, radius);
            return go;
        }

        // Mulai tak terlihat (alpha 0); ActorFadeStep memunculkannya.
        static void Remnant(string name, string sprite, Color color)
        {
            var go = Sprite(name, sprite, color, true);
            Light(go, Color.white, 0f, 2.6f);
            Save(go, "Prefabs/" + name);
        }

        // Gugus sprite unlit melingkar (serap/pancar), dipindah ParticlesStep dari titik ke titik.
        // lead: cahayanya ikut potongan pertama (aliran), bukan diam di titik asal (pancaran).
        static void BuildFx(string name, string sprite, Color color, int count, float radius, Color light, bool lead = true)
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
            Light(lead ? root.transform.GetChild(0).gameObject : root, light, 1.2f, 2.2f);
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
