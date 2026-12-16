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

        static T Asset<T>(string path) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(Root + path + ".asset");
            Assert.IsNotNull(a, path);
            return a;
        }

        static FeedbackProfile Field(string prefab, System.Type brain, string field)
        {
            var c = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/" + prefab + ".prefab").GetComponent(brain);
            var p = new SerializedObject(c).FindProperty(field).objectReferenceValue as FeedbackProfile;
            Assert.IsNotNull(p, prefab + "." + field);
            Assert.IsNotEmpty(p.clips, p.name);
            Assert.IsTrue(p.clips.All(x => x != null), p.name);
            return p;
        }

        [Test]
        public void EveryEnemyKind_HasOwnDeathClip()
        {
            var defs = AssetDatabase.FindAssets("t:EnemyDefinition", new[] { Root + "Data/Enemies" })
                .Select(g => AssetDatabase.LoadAssetAtPath<EnemyDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            Assert.AreEqual(9, defs.Length);
            foreach (var d in defs) Assert.IsTrue(d.deathProfile != null && d.deathProfile.clips.Length == 1 && d.deathProfile.clips[0] != null, d.name);
            CollectionAssert.AllItemsAreUnique(defs.Select(d => d.deathProfile.clips[0].name));
            foreach (var d in defs) Assert.Greater(d.deathProfile.flashDuration, 0f, d.name + ": kedipan dari profil lama tetap ada");
        }

        [Test]
        public void EveryTelegraphedEnemy_HasImportantWarning()
        {
            foreach (var p in new[] { Field("PelitaSesat", typeof(SwoopBrain), "windupProfile"), Field("JubahGuntur", typeof(BlinkBrain), "telegraphProfile"),
                         Field("Mimik", typeof(HopBrain), "markProfile") })
            {
                Assert.IsTrue(p.important, p.name);
                Assert.AreEqual(0.7f, p.volume, 0.001f, p.name);
            }
        }

        // Pemungut memutar bunyi ayunan dan pungutannya dari otaknya; RadialBurst punya chargeProfile sendiri.
        [TestCase("Ossuarium", 3)]
        [TestCase("Pemungut", 5)]
        [TestCase("SangPemadam", 3)]
        [TestCase("SangGuru", 5)]
        public void EveryBossTelegraph_HasImportantWarning(string boss, int attacks)
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/" + boss + ".prefab");
            int n = 0;
            foreach (var a in root.GetComponents<BossAttack>())
            {
                var so = new SerializedObject(a);
                if (so.FindProperty("telegraph").floatValue <= 0f) continue;
                n++;
                var brain = root.GetComponent<PemungutBrain>();
                string field = a is RadialBurst ? "chargeProfile" : "warnProfile";
                if (brain != null && (a is ArcSwing || a is LightSnuffer)) { so = new SerializedObject(brain); field = a is ArcSwing ? "swingProfile" : "snuffProfile"; }
                var p = so.FindProperty(field)?.objectReferenceValue as FeedbackProfile;
                Assert.IsNotNull(p, boss + "." + a.GetType().Name + "." + field);
                Assert.IsNotNull(p.clips.FirstOrDefault(), p.name);
                Assert.IsTrue(p.important, p.name);
                Assert.GreaterOrEqual(p.volume, 0.699f, p.name);
            }
            Assert.AreEqual(attacks, n, boss);
        }

        [TestCase("Ossuarium")]
        [TestCase("Pemungut")]
        [TestCase("SangPemadam")]
        [TestCase("SangGuru")]
        public void EveryBoss_HasIntroAndDeath_ThatDuckMusic(string boss)
        {
            foreach (var p in new[] { Asset<MiniBossDefinition>("Data/MiniBosses/" + boss).introProfile, Asset<EnemyDefinition>("Data/Enemies/" + boss).deathProfile })
            {
                Assert.IsNotNull(p, boss);
                Assert.IsTrue(p.important && p.clips[0] != null, p.name);
                Assert.AreEqual(0.5f, p.duck, 0.001f, p.name);
            }
        }

        [Test]
        public void BigImpacts_DuckMusic()
        {
            foreach (var n in new[] { "PlayerHurt", "BlazeBurst", "StarImpact", "OssuariumImpact", "DarkBlastBig" })
                Assert.AreEqual(0.4f, Asset<FeedbackProfile>("Data/Feedback/" + n).duck, 0.001f, n);
            Assert.IsTrue(Asset<FeedbackProfile>("Data/Feedback/PlayerHurt").important);
            var burst = Asset<ReactionDefinition>("Data/Reactions/LedakanCahaya").spawnProfile;
            Assert.AreEqual("LightBurst", burst.name);
            Assert.AreEqual("sfx_light_burst", burst.clips[0].name);
        }

        [Test]
        public void PlayerAndWorldPrefabs_HaveSounds()
        {
            Field("Player", typeof(PlayerController), "dashProfile");
            Assert.IsTrue(Field("Player", typeof(PlayerController), "deathProfile").important);
            Field("Player", typeof(LowHpPulse), "profile");
            Field("BossChest", typeof(BossChest), "openProfile");
            Field("BossChest", typeof(BossChest), "curseProfile");
            Field("SealedGate", typeof(SealedGate), "appearProfile");
            Field("SealedGate", typeof(SealedGate), "enterProfile");
            Field("Furnace", typeof(Furnace), "igniteProfile");
        }

        [TestCase("M4_Lantai")]
        [TestCase("Judul")]
        public void Scenes_CanPlayMenuSounds(string scene)
        {
            Assert.AreEqual(1, InScene<MenuSfx>(scene, x =>
            {
                var so = new SerializedObject(x);
                foreach (var f in new[] { "move", "confirm", "back" }) Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
            }));
            Assert.AreEqual(1, InScene<FeedbackPlayer>(scene, x => Assert.IsNotNull(x.GetComponent<SfxPlayer>())));
        }

        [Test]
        public void Floor_HasGateSounds() => InScene<FloorDirector>("M4_Lantai", x =>
        {
            var so = new SerializedObject(x);
            foreach (var f in new[] { "gateCloseProfile", "gateOpenProfile" }) Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
        });

        // Ruangan boss dan Ruang Terdalam sengaja tanpa musik: tersisa ambien (spec §5).
        [Test]
        public void Floor_HasAmbience() => Assert.AreEqual(1, InScene<ScaledAudioSource>("M4_Lantai", x =>
        {
            var a = x.GetComponent<AudioSource>();
            Assert.AreEqual("amb_crypt_loop", a.clip.name);
            Assert.IsTrue(a.loop && a.playOnAwake);
        }));

        [Test]
        public void EveryLooseAudioSource_FollowsSoundVolume()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Prefab", new[] { Root + "Prefabs" }))
                foreach (var a in AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g)).GetComponentsInChildren<AudioSource>(true))
                    Assert.IsNotNull(a.GetComponent<ScaledAudioSource>(), a.transform.root.name);
        }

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
