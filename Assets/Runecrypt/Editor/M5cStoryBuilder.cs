using System.Collections.Generic;
using Runecrypt.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace Runecrypt.EditorTools
{
    // M5c-2 (spec §6): aset cerita pembuka dan pemasangannya di layar judul. Video dari ArtSource/scripts/make_cerita.py;
    // waktu teks sama dengan TEKS di script itu.
    public static class M5cStoryBuilder
    {
        const string AssetPath = "Assets/Runecrypt/Data/Story/Cerita_Pyromancer.asset";
        const string ClipPath = "Assets/Runecrypt/Video/Cerita_Pyromancer.mp4";

        static readonly (float from, float to, string text)[] Lines =
        {
            (1.0f, 4.9f, "Malam itu, sesuatu turun dari langit."),
            (7.4f, 11.6f, "Ia lapar, dan ia memakan cahaya."),
            (15.2f, 18.4f, "Di dasar Runecrypt ada api yang lebih tua."),
            (18.8f, 21.4f, "Ia turun mencarinya."),
            (23.0f, 26.0f, "Guruku turun menghadapinya."),
            (27.4f, 30.2f, "Ia tidak kembali."),
            (33.0f, 37.6f, "Hanya lenteranya yang pulang, membawa satu bara."),
            (40.0f, 43.8f, "Kalau bara ini padam, tidak ada lagi cahaya."),
        };

        [MenuItem("Runecrypt/M5c/Build Cerita")]
        public static void Build()
        {
            var open = new List<(string, bool)>();
            for (int i = 0; i < SceneManager.sceneCount; i++) open.Add((SceneManager.GetSceneAt(i).path, SceneManager.GetSceneAt(i).isDirty));
            if (!SceneSafety.SafeToReplaceScenes(open, M5aTitleBuilder.ScenePath))
            {
                Debug.LogError("[M5cStoryBuilder] Ada scene yang belum disimpan. Simpan dulu, lalu jalankan lagi.");
                return;
            }
            var story = AssetDatabase.LoadAssetAtPath<StoryDefinition>(AssetPath);
            if (story == null)
            {
                if (!AssetDatabase.IsValidFolder("Assets/Runecrypt/Data/Story")) AssetDatabase.CreateFolder("Assets/Runecrypt/Data", "Story");
                story = ScriptableObject.CreateInstance<StoryDefinition>();
                AssetDatabase.CreateAsset(story, AssetPath);
            }
            story.clip = AssetDatabase.LoadAssetAtPath<VideoClip>(ClipPath);
            story.lines = new List<StoryLine>();
            foreach (var (from, to, text) in Lines) story.lines.Add(new StoryLine { from = from, to = to, text = text });
            EditorUtility.SetDirty(story);
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.OpenScene(M5aTitleBuilder.ScenePath, OpenSceneMode.Single);
            WireTitle(Object.FindFirstObjectByType<TitleMenu>());
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[M5cStoryBuilder] Cerita terpasang: " + AssetPath);
        }

        // Juga dipanggil M5aTitleBuilder, supaya membangun ulang judul tidak menghilangkan cerita.
        internal static void WireTitle(TitleMenu menu)
        {
            var so = new SerializedObject(menu);
            so.FindProperty("story").objectReferenceValue = AssetDatabase.LoadAssetAtPath<StoryDefinition>(AssetPath);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
