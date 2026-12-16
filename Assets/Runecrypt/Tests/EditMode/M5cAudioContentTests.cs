using System.IO;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runecrypt.Tests
{
    // M5c-1: aset musik dan bunyi hasil M5cAudioBuilder.
    public class M5cAudioContentTests
    {
        const string Root = "Assets/Runecrypt/";

        static MusicTrack Track(string name)
        {
            var t = AssetDatabase.LoadAssetAtPath<MusicTrack>(Root + "Data/Music/" + name + ".asset");
            Assert.IsNotNull(t, "lagu " + name);
            return t;
        }

        [TestCase("Title", 1, true)]
        [TestCase("Crypt", 5, true)]
        [TestCase("Guardian", 2, true)]
        [TestCase("Extinguisher", 5, true)]
        [TestCase("Keeper", 4, true)]
        [TestCase("Dawn", 1, false)]
        [TestCase("Fallen", 1, false)]
        public void EveryTrack_LayersHaveEqualSamples(string name, int layers, bool loop)
        {
            var t = Track(name);
            Assert.AreEqual(layers, t.layers.Length);
            Assert.AreEqual(loop, t.loop);
            foreach (var l in t.layers)
            {
                Assert.IsNotNull(l.clip, l.name);
                Assert.AreEqual(t.layers[0].clip.samples, l.clip.samples, l.name);
                Assert.AreEqual(t.layers[0].clip.frequency, l.clip.frequency, l.name);
            }
        }

        static string Sounding(string track, int phase)
        {
            var s = new MusicState { bossPhase = phase };
            return string.Join(",", Track(track).layers.Where(l => MusicScore.Layer(l, s) > 0f).Select(l => l.name));
        }

        [Test]
        public void BossTracks_FollowPhases()
        {
            Assert.AreEqual("base", Sounding("Guardian", 0));
            Assert.AreEqual("base,phase", Sounding("Guardian", 1));
            Assert.AreEqual("base,cello,organ,theme", Sounding("Extinguisher", 0));
            Assert.AreEqual("base,cello,organ", Sounding("Extinguisher", 1));
            Assert.AreEqual("base,heart", Sounding("Extinguisher", 2));
            Assert.AreEqual("base,cello", Sounding("Keeper", 0));
            Assert.AreEqual("base,cello,drums", Sounding("Keeper", 1));
            Assert.AreEqual("base,cello,drums,theme", Sounding("Keeper", 2));
        }

        [Test]
        public void MusicClips_AreVorbisCompressedInMemoryPreloaded()
        {
            var guids = AssetDatabase.FindAssets("t:AudioClip", new[] { Root + "Audio/Music" });
            Assert.AreEqual(19, guids.Length);
            foreach (var g in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(g);
                var s = ((AudioImporter)AssetImporter.GetAtPath(path)).defaultSampleSettings;
                Assert.AreEqual(AudioClipLoadType.CompressedInMemory, s.loadType, path);
                Assert.AreEqual(AudioCompressionFormat.Vorbis, s.compressionFormat, path);
                Assert.IsTrue(s.preloadAudioData, path);
            }
        }

        [TestCase("Ossuarium", "Guardian")]
        [TestCase("Pemungut", "Guardian")]
        [TestCase("SangPemadam", "Extinguisher")]
        [TestCase("SangGuru", "Keeper")]
        public void EveryBoss_HasMusic(string boss, string track) =>
            Assert.AreSame(Track(track), AssetDatabase.LoadAssetAtPath<MiniBossDefinition>(Root + "Data/MiniBosses/" + boss + ".asset").music);

        [TestCase("M4_Lantai", false, "crypt", "dawn", "fallen")]
        [TestCase("Judul", true, "title")]
        public void FloorAndTitleScenes_HaveWiredMusicDirector(string scene, bool title, params string[] fields)
        {
            var d = InScene<MusicDirector>(scene, x =>
            {
                var so = new SerializedObject(x);
                Assert.AreEqual(title, so.FindProperty("titleScene").boolValue);
                foreach (var f in fields) Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
            });
            Assert.AreEqual(1, d, "satu MusicDirector di " + scene);
        }

        [Test]
        public void MusicFolder_Under25MB() =>
            Assert.Less(Directory.GetFiles(Root + "Audio/Music", "*.ogg").Sum(f => new FileInfo(f).Length), 25L * 1024 * 1024);

        // Buka scene additive bila belum terbuka, periksa setiap komponen, tutup lagi. Mengembalikan jumlahnya.
        static int InScene<T>(string name, System.Action<T> check) where T : Component
        {
            string path = Root + "Scenes/" + name + ".unity";
            var previous = SceneManager.GetActiveScene();
            var s = SceneManager.GetSceneByPath(path);
            bool close = !s.isLoaded;
            if (close) s = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                var all = s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();
                foreach (var c in all) check(c);
                return all.Length;
            }
            finally
            {
                if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
                if (close) EditorSceneManager.CloseScene(s, true);
            }
        }
    }
}
