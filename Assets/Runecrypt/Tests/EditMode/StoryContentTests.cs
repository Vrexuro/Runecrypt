using NUnit.Framework;
using Runecrypt.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M5c-2 Task 2: aset cerita Pyromancer dan pemasangannya di layar judul (spec §9).
    public class StoryContentTests
    {
        internal const string AssetPath = "Assets/Runecrypt/Data/Story/Cerita_Pyromancer.asset";

        [Test]
        public void Pyromancer_StoryIsComplete()
        {
            var d = AssetDatabase.LoadAssetAtPath<StoryDefinition>(AssetPath);
            Assert.IsNotNull(d.clip);
            Assert.AreEqual(8, d.lines.Count);
            Assert.That(d.clip.length, Is.InRange(44.0, 52.0));
            var go = new GameObject("Measure", typeof(RectTransform));
            var label = MenuKit.Label(go.transform, Vector2.zero, new Vector2(310f, 12f), PixelFonts.Lilin, Color.white, TextAnchor.MiddleCenter);
            float last = 0f;
            try
            {
                foreach (var l in d.lines)
                {
                    Assert.GreaterOrEqual(l.from, last, l.text);
                    last = l.to;
                    Assert.LessOrEqual(l.to, d.clip.length, l.text);
                    Assert.GreaterOrEqual(l.to - l.from, 0.3f * l.text.Split(' ').Length + 0.5f, l.text);
                    label.text = l.text;
                    Assert.LessOrEqual(label.preferredWidth, 300f, l.text);
                }
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void TitleScene_HasStory()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Runecrypt/Scenes/Judul.unity", OpenSceneMode.Additive);
            StoryDefinition story = null;
            foreach (var root in scene.GetRootGameObjects())
                if (root.TryGetComponent<TitleMenu>(out var menu)) story = menu.Story;
            if (UnityEngine.SceneManagement.SceneManager.sceneCount > 1) EditorSceneManager.CloseScene(scene, true);
            Assert.AreEqual(AssetDatabase.LoadAssetAtPath<StoryDefinition>(AssetPath), story);
            Assert.IsNotNull(story);
        }
    }
}
