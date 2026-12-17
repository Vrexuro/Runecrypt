using Runecrypt.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.EditorTools
{
    // M5a Task 8 (spec M5a §5, §7a): scene Judul (latar makam, cahaya berkedip, TitleMenu) dan urutan Build Settings
    // Judul → M4_Lantai. Latar dari ArtSource/scripts/make_title.py.
    public static class M5aTitleBuilder
    {
        public const string ScenePath = "Assets/Runecrypt/Scenes/Judul.unity";
        const string FloorPath = "Assets/Runecrypt/Scenes/M4_Lantai.unity";

        [MenuItem("Runecrypt/M5a/Build Title Scene")]
        public static void BuildScene()
        {
            var loaded = new System.Collections.Generic.List<(string, bool)>();
            for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
            {
                var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
                loaded.Add((s.path, s.isDirty));
            }
            if (!SceneSafety.SafeToReplaceScenes(loaded, ScenePath))
            {
                Debug.LogError("[M5aTitleBuilder] Ada scene yang belum disimpan. Simpan dulu, lalu jalankan lagi.");
                return;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 270f / 16f / 2f; // latar 480x270 px pas satu layar
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.gameObject.AddComponent<AudioListener>();

            var global = new GameObject("GlobalLight").AddComponent<Light2D>();
            global.lightType = Light2D.LightType.Global;
            global.intensity = 0.22f;
            global.color = new Color(0.6f, 0.55f, 0.8f);

            var bg = new GameObject("Background").AddComponent<SpriteRenderer>();
            bg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runecrypt/Art/UI/title_bg.png");
            bg.sortingOrder = -10;

            // Nyala hangat di bawah logo dan dua obor di pilar.
            Flicker("LogoGlow", new Vector2(0f, 4.5f), new Color(1f, 0.7f, 0.4f), 1.1f, 9f, 0.15f);
            Flicker("TorchLeft", new Vector2(-7.5f, 2f), new Color(1f, 0.55f, 0.25f), 0.9f, 4.5f, 0.3f);
            Flicker("TorchRight", new Vector2(6.5f, 2f), new Color(1f, 0.55f, 0.25f), 0.9f, 4.5f, 0.3f);

            M5cStoryBuilder.WireTitle(new GameObject("TitleMenu").AddComponent<TitleMenu>());
            M5cAudioBuilder.WireTitle();

            EditorSceneManager.SaveScene(scene, ScenePath);
            var others = System.Linq.Enumerable.Where(EditorBuildSettings.scenes, s => s.path != ScenePath && s.path != FloorPath);
            EditorBuildSettings.scenes = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Concat(
                new[] { new EditorBuildSettingsScene(ScenePath, true), new EditorBuildSettingsScene(FloorPath, true) }, others));
            AssetDatabase.SaveAssets();
            Debug.Log("[M5aTitleBuilder] Judul: " + ScenePath);
        }

        static void Flicker(string name, Vector2 at, Color color, float intensity, float radius, float amount)
        {
            var light = new GameObject(name).AddComponent<Light2D>();
            light.transform.position = at;
            light.lightType = Light2D.LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.pointLightOuterRadius = radius;
            light.pointLightInnerRadius = 0f;
            var so = new SerializedObject(light.gameObject.AddComponent<LightFlicker>());
            so.FindProperty("amount").floatValue = amount;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
