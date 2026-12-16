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
        const string AudioDir = "Assets/Runecrypt/Audio/";
        const string FeedbackDir = "Assets/Runecrypt/Data/Feedback/";
        const string EnemyDir = "Assets/Runecrypt/Data/Enemies/";
        const string PrefabDir = "Assets/Runecrypt/Prefabs/";
        const float WarningVolume = 0.7f;

        [MenuItem("Runecrypt/M5c/Build Audio")]
        public static void Build()
        {
            ImportMusic();
            BuildTracks();
            BuildEnemySfx();
            BuildWorldSfx();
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

        static void BuildEnemySfx()
        {
            Wire<SwoopBrain>("PelitaSesat", ("windupProfile", Warning("PelitaWindup", "sfx_pelita_windup")), ("diveProfile", Sfx("PelitaDive", "sfx_pelita_dive", 0.5f)));
            Wire<RangedBrain>("BiarawanBeku", ("fireProfile", Sfx("BiarawanCast", "sfx_biarawan_cast", 0.5f)));
            Wire<BlinkBrain>("JubahGuntur", ("blinkProfile", Sfx("JubahBlink", "sfx_jubah_blink", 0.5f)),
                ("telegraphProfile", Warning("JubahTelegraph", "sfx_jubah_telegraph")), ("strikeProfile", Sfx("JubahBolt", "sfx_jubah_bolt", 0.5f)));
            Wire<HopBrain>("Mimik", ("markProfile", Warning("MimikMark", "sfx_mimik_mark")), ("landProfile", Sfx("MimikLand", "sfx_mimik_land", 0.5f)));

            foreach (var (def, clip) in new[] { ("PelitaSesat", "pelita"), ("BiarawanBeku", "biarawan"), ("JubahGuntur", "jubah"), ("Mimik", "mimik") })
                Death(def, "sfx_" + clip + "_death", 0.45f);
            foreach (var (def, clip) in new[] { ("Ossuarium", "ossuarium"), ("Pemungut", "pemungut"), ("SangPemadam", "pemadam"), ("SangGuru", "guru") })
            {
                Big(Death(def, "sfx_" + clip + "_death", 0.8f), 0.5f);
                var boss = AssetDatabase.LoadAssetAtPath<MiniBossDefinition>("Assets/Runecrypt/Data/MiniBosses/" + def + ".asset");
                boss.introProfile = Big(Sfx(def + "Intro", "sfx_" + clip + "_intro", 0.8f), 0.5f);
                EditorUtility.SetDirty(boss);
            }

            // Peringatan boss memakai bunyi yang sudah ada, sekeras peringatan musuh dan tidak bisa terpotong.
            foreach (var name in new[] { "OssuariumChargeUp", "VortexChargeUp", "DarkRingCharge", "LanternFlare", "PemungutSwing", "PemungutSnuff" })
            {
                var p = Big(Existing(name), 0f);
                p.volume = Mathf.Max(p.volume, WarningVolume);
                EditorUtility.SetDirty(p);
            }
            Warn<ChargeAttack>("Ossuarium", "OssuariumChargeUp");
            Warn<LobStrike>("Pemungut", "VortexChargeUp");
            Warn<LobStrike>("SangPemadam", "DarkRingCharge");
            Warn<LobStrike>("SangGuru", "DarkRingCharge");
            Warn<ChargeAttack>("SangGuru", "OssuariumChargeUp");
            Warn<ArcSwing>("SangGuru", "PemungutSwing");
            Warn<LightSnuffer>("SangGuru", "PemungutSnuff");

            // Bunyi besar yang sudah ada ikut meredam musik (spec §5).
            foreach (var name in new[] { "PlayerHurt", "BlazeBurst", "StarImpact", "OssuariumImpact", "DarkBlastBig" })
            {
                var p = Existing(name);
                p.duck = 0.4f;
                p.important |= name == "PlayerHurt";
                EditorUtility.SetDirty(p);
            }
            var blaze = Existing("BlazeBurst");
            var burst = Sfx("LightBurst", "sfx_light_burst", blaze.volume);
            CopyLook(blaze, burst);
            burst.duck = 0.5f;
            var reaction = AssetDatabase.LoadAssetAtPath<ReactionDefinition>("Assets/Runecrypt/Data/Reactions/LedakanCahaya.asset");
            reaction.spawnProfile = burst;
            EditorUtility.SetDirty(reaction);
        }

        static void BuildWorldSfx()
        {
            Ensure<LowHpPulse>("Player");
            Ensure<ScaledAudioSource>("ColdFlame"); // dentumnya ikut setelan SOUND
            Wire<PlayerController>("Player", ("dashProfile", Sfx("Dash", "sfx_dash", 0.35f)), ("deathProfile", Big(Sfx("PlayerDeath", "sfx_player_death", 0.8f), 0f)));
            Wire<LowHpPulse>("Player", ("profile", Sfx("Heartbeat", "sfx_heartbeat", 0.5f)));
            Wire<BossChest>("BossChest", ("openProfile", Sfx("ChestOpen", "sfx_chest_open", 0.6f)), ("curseProfile", Sfx("Curse", "sfx_curse", 0.6f)));
            Wire<TreasureChest>("TreasureChest", ("openProfile", Existing("ChestOpen")));
            Wire<SealedGate>("SealedGate", ("appearProfile", Sfx("SealedAppear", "sfx_sealed_appear", 0.6f)), ("enterProfile", Sfx("SealedEnter", "sfx_sealed_enter", 0.6f)));
            Wire<Furnace>("Furnace", ("igniteProfile", Sfx("FurnaceIgnite", "sfx_furnace", 0.6f)));
            Sfx("GateClose", "sfx_gate_close", 0.6f);
            Sfx("GateOpen", "sfx_gate_open", 0.6f);
            Sfx("MenuMove", "sfx_menu_move", 0.35f);
            Sfx("MenuConfirm", "sfx_menu_confirm", 0.35f);
            Sfx("MenuBack", "sfx_menu_back", 0.35f);
        }

        static void Ensure<T>(string prefab) where T : Component
        {
            string path = PrefabDir + prefab + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<T>() != null) return;
            var root = PrefabUtility.LoadPrefabContents(path);
            root.AddComponent<T>();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        static FeedbackProfile Existing(string name) => AssetDatabase.LoadAssetAtPath<FeedbackProfile>(FeedbackDir + name + ".asset");

        // Klip dipasang ulang setiap build; volume hanya saat aset dibuat, supaya setelan Inspector bertahan.
        static FeedbackProfile Sfx(string name, string clip, float volume)
        {
            string path = AudioDir + clip + ".wav";
            var imp = (AudioImporter)AssetImporter.GetAtPath(path);
            var s = imp.defaultSampleSettings;
            if (!s.preloadAudioData) // tanpa ini bunyi pertama terlambat karena klip baru dimuat
            {
                s.preloadAudioData = true;
                imp.defaultSampleSettings = s;
                imp.SaveAndReimport();
            }
            var p = M1ActorBuilder.LoadOrCreate<FeedbackProfile>(FeedbackDir + name + ".asset", x => x.volume = volume);
            p.clips = new[] { AssetDatabase.LoadAssetAtPath<AudioClip>(path) };
            EditorUtility.SetDirty(p);
            return p;
        }

        static FeedbackProfile Warning(string name, string clip) => Big(Sfx(name, clip, WarningVolume), 0f);

        // Semua komponen sejenis: Sang Pemadam punya dua LobStrike.
        static void Warn<T>(string prefab, string profile) where T : BossAttack
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + prefab + ".prefab");
            var so = new SerializedObject(go.GetComponents<T>());
            so.FindProperty("warnProfile").objectReferenceValue = Existing(profile);
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SavePrefabAsset(go);
        }

        static FeedbackProfile Big(FeedbackProfile p, float duck)
        {
            p.important = true;
            p.duck = duck;
            return p;
        }

        static void CopyLook(FeedbackProfile from, FeedbackProfile to)
        {
            to.flashColor = from.flashColor; to.flashAlpha = from.flashAlpha; to.flashDuration = from.flashDuration;
            to.hitStop = from.hitStop; to.shakeTrauma = from.shakeTrauma; to.particlePrefab = from.particlePrefab;
        }

        // Kedipan, hit-stop, guncangan, dan partikel mati tetap sama dengan Tulang Penjaga; hanya bunyinya yang khas.
        static FeedbackProfile Death(string enemy, string clip, float volume)
        {
            var p = Sfx("Death" + enemy, clip, volume);
            CopyLook(Existing("DeathTulang"), p);
            var def = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(EnemyDir + enemy + ".asset");
            def.deathProfile = p;
            EditorUtility.SetDirty(def);
            return p;
        }

        static void Wire<T>(string prefab, params (string field, FeedbackProfile profile)[] profiles) where T : Component
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + prefab + ".prefab");
            var so = new SerializedObject(go.GetComponent<T>());
            foreach (var (field, profile) in profiles) so.FindProperty(field).objectReferenceValue = profile;
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SavePrefabAsset(go);
        }

        public static void WireFloor()
        {
            Director(("crypt", "Crypt"), ("dawn", "Dawn"), ("fallen", "Fallen"));
            Menu();
            Scene(Object.FindFirstObjectByType<FloorDirector>(), ("gateCloseProfile", "GateClose"), ("gateOpenProfile", "GateOpen"));
            M25CryptBuilder.AddAmbience(new GameObject("Ambience"));
        }

        public static void WireTitle()
        {
            Director(("title", "Title"));
            Menu();
            var feedback = new GameObject("Feedback"); // judul tidak disalin dari arena, jadi belum punya pemutar bunyi
            feedback.AddComponent<SfxPlayer>();
            feedback.AddComponent<FeedbackPlayer>();
        }

        static void Menu() => Scene(new GameObject("MenuSfx").AddComponent<MenuSfx>(), ("move", "MenuMove"), ("confirm", "MenuConfirm"), ("back", "MenuBack"));

        static void Scene(Component c, params (string field, string profile)[] profiles)
        {
            var so = new SerializedObject(c);
            foreach (var (field, profile) in profiles) so.FindProperty(field).objectReferenceValue = Existing(profile);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Director(params (string field, string track)[] tracks)
        {
            var so = new SerializedObject(new GameObject("Music").AddComponent<MusicDirector>());
            foreach (var (field, track) in tracks) so.FindProperty(field).objectReferenceValue = Load(track);
            so.FindProperty("titleScene").boolValue = tracks[0].field == "title";
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
