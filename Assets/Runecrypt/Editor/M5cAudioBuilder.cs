using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // M5c-1: aset lagu berlapis dan profil bunyi (spec M5c-1 §4, §8). Klip dari ArtSource/scripts/make_music.py dan
    // make_sfx_m5c.py. Dijalankan sesudah semua prefab musuh, boss, dan props dibangun, sebelum scene.
    public static class M5cAudioBuilder
    {
        const string MusicClips = "Assets/Runecrypt/Audio/Music/";
        const string MusicDir = "Assets/Runecrypt/Data/Music/";

        [MenuItem("Runecrypt/M5c/Build Audio")]
        public static void Build()
        {
            ImportMusic();
            BuildTracks();
            AssetDatabase.SaveAssets();
            Debug.Log("[M5cAudioBuilder] Musik dan profil bunyi dibangun.");
        }

        static void ImportMusic()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { MusicClips.TrimEnd('/') }))
            {
                var imp = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                var s = imp.defaultSampleSettings;
                if (s.loadType == AudioClipLoadType.CompressedInMemory && s.compressionFormat == AudioCompressionFormat.Vorbis && s.preloadAudioData) continue;
                s.loadType = AudioClipLoadType.CompressedInMemory;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.7f;
                s.preloadAudioData = true; // semua lapisan harus siap pada dspTime yang sama
                imp.defaultSampleSettings = s;
                imp.SaveAndReimport();
            }
        }

        static void BuildTracks()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Runecrypt/Data/Music")) AssetDatabase.CreateFolder("Assets/Runecrypt/Data", "Music");
            Track("Title", true, Layer("title", "main"));
            Track("Crypt", true,
                Layer("crypt", "explore_a", MusicRole.Explore, variant: 0),
                Layer("crypt", "explore_b", MusicRole.Explore, variant: 1),
                Layer("crypt", "explore_c", MusicRole.Explore, variant: 2),
                Layer("crypt", "drums", MusicRole.Drums),
                Layer("crypt", "strings", MusicRole.Strings));
            Music("Ossuarium", Track("Guardian", true, Layer("guardian", "base"), Layer("guardian", "phase", min: 1)));
            Music("Pemungut", Load("Guardian"));
            // Musiknya ikut dipadamkan: tema hilang di fase 2, cello dan organ di fase Kelaparan.
            Music("SangPemadam", Track("Extinguisher", true,
                Layer("extinguisher", "base"),
                Layer("extinguisher", "cello", max: 1),
                Layer("extinguisher", "organ", max: 1),
                Layer("extinguisher", "theme", max: 0),
                Layer("extinguisher", "heart", min: 2)));
            Music("SangGuru", Track("Keeper", true,
                Layer("keeper", "base"), Layer("keeper", "cello"), Layer("keeper", "drums", min: 1), Layer("keeper", "theme", min: 2)));
            Track("Dawn", false, Layer("dawn", "main"));
            Track("Fallen", false, Layer("fallen", "main"));
        }

        static MusicLayer Layer(string song, string name, MusicRole role = MusicRole.Always, int variant = 0, int min = 0, int max = 99) => new MusicLayer
        {
            name = name, role = role, variant = variant, minPhase = min, maxPhase = max,
            clip = AssetDatabase.LoadAssetAtPath<AudioClip>(MusicClips + song + "_" + name + ".ogg"),
        };

        static MusicTrack Track(string name, bool loop, params MusicLayer[] layers)
        {
            var t = M1ActorBuilder.LoadOrCreate<MusicTrack>(MusicDir + name + ".asset", _ => { });
            // Volume yang disetel di Inspector dipertahankan; sisanya dipasang ulang setiap build.
            foreach (var l in layers)
            {
                var old = System.Array.Find(t.layers, x => x.name == l.name);
                if (old != null) l.volume = old.volume;
            }
            t.layers = layers;
            t.loop = loop;
            EditorUtility.SetDirty(t);
            return t;
        }

        static MusicTrack Load(string name) => AssetDatabase.LoadAssetAtPath<MusicTrack>(MusicDir + name + ".asset");

        static void Music(string boss, MusicTrack track)
        {
            var d = AssetDatabase.LoadAssetAtPath<MiniBossDefinition>("Assets/Runecrypt/Data/MiniBosses/" + boss + ".asset");
            d.music = track;
            EditorUtility.SetDirty(d);
        }

        public static void WireFloor() => Director(("crypt", "Crypt"), ("dawn", "Dawn"), ("fallen", "Fallen"));
        public static void WireTitle() => Director(("title", "Title"));

        static void Director(params (string field, string track)[] tracks)
        {
            var so = new SerializedObject(new GameObject("Music").AddComponent<MusicDirector>());
            foreach (var (field, track) in tracks) so.FindProperty(field).objectReferenceValue = Load(track);
            so.FindProperty("titleScene").boolValue = tracks[0].field == "title";
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
