using System.Linq;
using System.IO;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Runecrypt.EditorTools
{
    // Builder M4a (rencana Task 5 dan 8): bahan pengecap ruangan, definisi layout, dan menu pratinjau ruangan.
    public static class M4aFloorBuilder
    {
        public const string RoomsDir = "Assets/Runecrypt/Data/Rooms/";
        public const string MapsDir = RoomsDir + "Maps/";
        public const string PalettePath = RoomsDir + "RoomPalette.asset";
        const string TilesDir = "Assets/Runecrypt/Data/Tiles/";
        const string Prefabs = "Assets/Runecrypt/Prefabs/";

        // Bobot ubin lantai sama dengan kit makam M2.5 (polos dominan).
        static readonly (string name, int weight)[] FloorWeights =
            { ("plain", 14), ("cracked", 2), ("moss", 2), ("bones", 1), ("rune", 1) };

        public static RoomPalette BuildPalette()
        {
            var p = AssetDatabase.LoadAssetAtPath<RoomPalette>(PalettePath);
            if (p == null)
            {
                Directory.CreateDirectory(RoomsDir);
                p = ScriptableObject.CreateInstance<RoomPalette>();
                AssetDatabase.CreateAsset(p, PalettePath);
            }
            p.floorTiles = new TileBase[FloorWeights.Length];
            p.floorWeights = new int[FloorWeights.Length];
            for (int i = 0; i < FloorWeights.Length; i++)
            {
                p.floorTiles[i] = AssetDatabase.LoadAssetAtPath<TileBase>(TilesDir + "CryptFloor_" + FloorWeights[i].name + ".asset");
                p.floorWeights[i] = FloorWeights[i].weight;
            }
            var wall = AssetDatabase.LoadAssetAtPath<Tile>(TilesDir + "Wall.asset");
            p.wallTile = wall;
            p.doorBarsSprite = wall != null ? wall.sprite : null; // shortcut: jeruji sementara = ubin tembok; pintu bergaya di M5
            p.treasureDoorFrame = M5bContentBuilder.S("door_gold"); // M5b §12
            p.tombstone = Load("Tombstone");
            p.sarcophagus = Load("Sarcophagus");
            p.brazier = Load("Brazier");
            p.urn = Load("AshUrn");
            p.frostPuddle = Load("FrostPuddle");
            p.iceCrystal = Load("IceCrystal");
            p.lightningPillar = Load("LightningPillar");
            EditorUtility.SetDirty(p);
            AssetDatabase.SaveAssets();
            return p;
        }

        static GameObject Load(string name) => AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab");

        public const string ScenePath = "Assets/Runecrypt/Scenes/M4_Lantai.unity";
        const string LayoutsDir = RoomsDir + "Layouts/";
        // Akar scene arena yang dibawa ke scene lantai; sisanya (tilemap, pilar, props, ArenaDirector) dibuang.
        static readonly string[] Keep = { "CameraRig", "LightFieldHost", "Global Light 2D", "Player", "Feedback", "RoomFlash" };
        static readonly string[] Enemies = { "TulangPenjaga", "PelitaSesat", "BiarawanBeku", "JubahGuntur" };

        // Definisi layout dari setiap peta teks; jenis dan tingkat dari awalan nama file.
        public static RoomLayoutDefinition[] BuildLayouts()
        {
            Directory.CreateDirectory(LayoutsDir);
            var result = new System.Collections.Generic.List<RoomLayoutDefinition>();
            foreach (var file in Directory.GetFiles(MapsDir, "*.txt"))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                string path = LayoutsDir + name + ".asset";
                var def = AssetDatabase.LoadAssetAtPath<RoomLayoutDefinition>(path);
                if (def == null)
                {
                    def = ScriptableObject.CreateInstance<RoomLayoutDefinition>();
                    AssetDatabase.CreateAsset(def, path);
                }
                def.map = AssetDatabase.LoadAssetAtPath<TextAsset>(MapsDir + name + ".txt");
                def.kind = RoomLayoutDefinition.KindFromName(name);
                def.tier = name.StartsWith("sulit_") ? RoomTier.Hard : name.StartsWith("sedang_") ? RoomTier.Medium : RoomTier.Easy;
                def.displayName = name.Substring(name.IndexOf('_') + 1).Replace('_', ' ');
                def.title = RoomTitles.TryGetValue(name.Substring(name.IndexOf('_') + 1), out var t) ? t : def.displayName;
                EditorUtility.SetDirty(def);
                result.Add(def);
            }
            AssetDatabase.SaveAssets();
            return result.ToArray();
        }

        // Nama tampil bahasa Inggris (reports/Daftar nama Inggris.md, disetujui user 10 Des 2026).
        static readonly System.Collections.Generic.Dictionary<string, string> RoomTitles = new System.Collections.Generic.Dictionary<string, string>
        {
            ["awal"] = "The Threshold", ["harta"] = "Treasury", ["boss"] = "Sealed Sanctum", ["terdalam"] = "The Deepest",
            ["galeri_nisan"] = "Gallery of Graves", ["galeri_petir"] = "Storm Gallery", ["kapel_empat_pilar"] = "Four-Pillar Chapel",
            ["kolam_beku"] = "Frozen Pool", ["ladang_kristal"] = "Crystal Field", ["lingkar_tiang"] = "Pylon Ring",
            ["makam_tengah"] = "Central Tomb", ["pelataran_anglo"] = "Brazier Court", ["pulau_terang"] = "Isle of Light",
            ["ruang_terbelah"] = "Sundered Hall", ["salib_makam"] = "Cruciform Crypt", ["sarkofagus_terjaga"] = "Watched Sarcophagus",
            ["sudut_runtuh"] = "Fallen Corner",
        };

        [MenuItem("Runecrypt/M4a/Build Lantai")]
        public static void BuildScene()
        {
            var loaded = new System.Collections.Generic.List<(string, bool)>();
            for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
            {
                var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
                loaded.Add((s.path, s.isDirty));
            }
            if (!SceneSafety.SafeToReplaceScenes(loaded, M1Builder.ScenePath))
            {
                Debug.LogError("[M4aFloorBuilder] Ada scene yang belum disimpan. Simpan dulu, lalu jalankan lagi Build Lantai.");
                return;
            }
            // Build All hanya menandai arena kotor; simpan dulu supaya hasilnya tidak dibuang saat scene lain dibuka.
            var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (active.path == M1Builder.ScenePath && active.isDirty) UnityEditor.SceneManagement.EditorSceneManager.SaveScene(active);
            // Pool relic, skill, dan pickup diambil dari arena M1 supaya satu sumber kebenaran.
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(M1Builder.ScenePath, UnityEditor.SceneManagement.OpenSceneMode.Single);
            var arena = new SerializedObject(Object.FindFirstObjectByType<ArenaDirector>());
            var relics = Refs(arena, "relicPool");
            var skills = Refs(arena, "skillPool");
            var relicPickup = arena.FindProperty("relicPickupPrefab").objectReferenceValue;
            var skillPickup = arena.FindProperty("skillPickupPrefab").objectReferenceValue;

            // Timpa isi file tanpa mengganti .meta, supaya GUID scene lantai tetap (Build Settings dan git stabil).
            if (File.Exists(ScenePath))
            {
                File.Copy(M1Builder.ScenePath, ScenePath, true);
                AssetDatabase.ImportAsset(ScenePath, ImportAssetOptions.ForceUpdate);
            }
            else AssetDatabase.CopyAsset(M1Builder.ScenePath, ScenePath);
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath, UnityEditor.SceneManagement.OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects())
                if (System.Array.IndexOf(Keep, root.name) < 0) Object.DestroyImmediate(root);
            // Setelah OpenScene: membuka scene membongkar aset yang dimuat sebelumnya (referensi jadi kosong).
            var palette = BuildPalette();
            var layouts = BuildLayouts();

            var floor = new GameObject("FloorDirector").AddComponent<FloorDirector>();
            var so = new SerializedObject(floor);
            SetRefs(so, "layouts", layouts);
            so.FindProperty("palette").objectReferenceValue = palette;
            SetRefs(so, "enemyPrefabs", System.Array.ConvertAll(Enemies, n => (Object)Load(n).GetComponent<Enemy>()));
            SetRefs(so, "relicPool", relics);
            SetRefs(so, "skillPool", skills);
            so.FindProperty("relicPickupPrefab").objectReferenceValue = relicPickup;
            so.FindProperty("skillPickupPrefab").objectReferenceValue = skillPickup;
            so.FindProperty("torchPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<WallTorch>("Assets/Runecrypt/Prefabs/WallTorch.prefab");
            so.FindProperty("emberPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<EmberSpirit>("Assets/Runecrypt/Prefabs/EmberSpirit.prefab");
            so.FindProperty("wallScript").objectReferenceValue = BuildWallScript();
            so.FindProperty("roomLitProfile").objectReferenceValue = M25CryptBuilder.TakeProfile("RoomLit", 0f, 0.8f, "sfx_room_lit");
            // M4c: mini boss ruang bersih ke-5 dan ke-10 (jalankan Runecrypt/M4c/Build Mini Boss lebih dulu).
            // M5a: Sang Pemadam di ruang boss.
            so.FindProperty("finalBoss").objectReferenceValue = Load("SangPemadam")?.GetComponent<MiniBoss>();
            SetRefs(so, "miniBosses", System.Array.ConvertAll(new[] { "Ossuarium", "Pemungut" }, n => (Object)Load(n).GetComponent<MiniBoss>()));
            so.FindProperty("miniChestPrefab").objectReferenceValue = Load("BossChest")?.GetComponent<BossChest>();
            so.FindProperty("treasureChestPrefab").objectReferenceValue = Load("TreasureChest")?.GetComponent<TreasureChest>();
            so.ApplyModifiedPropertiesWithoutUndo();
            // M5b: akhir run (jalankan Runecrypt/M5b/... lebih dulu; cutscene dari Task 7, boleh kosong).
            var finale = floor.gameObject.AddComponent<FinaleDirector>();
            var fso = new SerializedObject(finale);
            fso.FindProperty("fusion").objectReferenceValue = AssetDatabase.LoadAssetAtPath<CutsceneDefinition>("Assets/Runecrypt/Data/Cutscenes/Penyatuan.asset");
            fso.FindProperty("ending").objectReferenceValue = AssetDatabase.LoadAssetAtPath<CutsceneDefinition>("Assets/Runecrypt/Data/Cutscenes/Penutup.asset");
            fso.FindProperty("guruPrefab").objectReferenceValue = Load("SangGuru")?.GetComponent<MiniBoss>();
            fso.FindProperty("chestPrefab").objectReferenceValue = Load("BossChest")?.GetComponent<BossChest>();
            fso.FindProperty("gatePrefab").objectReferenceValue = Load("SealedGate")?.GetComponent<SealedGate>();
            fso.FindProperty("furnacePrefab").objectReferenceValue = Load("Furnace")?.GetComponent<Furnace>();
            fso.FindProperty("guruDarkPrefab").objectReferenceValue = Load("GuruDark");
            fso.FindProperty("smokePrefab").objectReferenceValue = Load("PemadamSmoke");
            fso.FindProperty("guruFreePrefab").objectReferenceValue = Load("GuruFree");
            SetRefs(fso, "fxPrefabs", System.Array.ConvertAll(new[] { "BoneAbsorb", "WickAbsorb", "DarkBurst", "EmberHandover" }, n => (Object)Load("Fx/" + n)));
            SetRefs(fso, "remnantPrefabs", new Object[] { Load("RemnantOssuarium"), Load("RemnantPemungut") });
            fso.ApplyModifiedPropertiesWithoutUndo();

            var hud = new GameObject("HUD").AddComponent<HudView>();
            var hso = new SerializedObject(hud);
            foreach (var (field, file) in new[] { ("heartFull", "hud_heart_full"), ("heartHalf", "hud_heart_half"),
                         ("heartEmpty", "hud_heart_empty"), ("slotFrame", "hud_slot_frame"), ("pixel", "hud_pixel"),
                         ("mapChest", "hud_map_chest"), ("mapSkull", "hud_map_skull"), ("mapCrown", "hud_map_crown"),
                         ("mapSealSmall", "hud_map_seal_s"), ("mapSealLarge", "hud_map_seal_l"), ("mapFrame", "hud_map_frame"),
                         ("bracket", "hud_bracket"), ("skullLit", "hud_skull_pip_0"), ("skullDim", "hud_skull_pip_1"),
                         ("flourish", "hud_flourish"),
                         ("xpEmpty", "hud_xp_wick_empty"), ("xpLit", "hud_xp_wick_lit") }) // M4b-1
                hso.FindProperty(field).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runecrypt/Art/UI/" + file + ".png");
            // Relikui Makam (spec HUD Inggris §8): lentera 2 frame, lilin padam/nyala 1/nyala 2
            SetRefs(hso, "lantern", new[] { "hud_lantern_fire_0", "hud_lantern_fire_1" }.Select(f => (Object)AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runecrypt/Art/UI/" + f + ".png")).ToArray());
            hso.FindProperty("upgradeDenied").objectReferenceValue = M25CryptBuilder.TakeProfile("UpgradeDenied", 0f, 0.5f, "sfx_upgrade_denied");
            SetRefs(hso, "candle", new[] { "hud_candle_0", "hud_candle_1", "hud_candle_2" }.Select(f => (Object)AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runecrypt/Art/UI/" + f + ".png")).ToArray());
            hso.ApplyModifiedPropertiesWithoutUndo();
            M5cAudioBuilder.WireFloor(); // M5c-1 (jalankan Runecrypt/M5c/Build Audio lebih dulu)

            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
            var others = System.Linq.Enumerable.Where(EditorBuildSettings.scenes, s => s.path != ScenePath);
            EditorBuildSettings.scenes = System.Linq.Enumerable.ToArray(
                System.Linq.Enumerable.Concat(new[] { new EditorBuildSettingsScene(ScenePath, true) }, others));
            AssetDatabase.SaveAssets(); // tulis urutan Build Settings ke disk sekarang, bukan nanti
            Debug.Log("[M4aFloorBuilder] Lantai: " + ScenePath);
        }

        // Naskah tulisan dinding lantai 1 (spec Ruangan Terang §5.6, disetujui user 3 Des 2026). Hanya diisi saat aset
        // dibuat, supaya baris yang diedit di Inspector tidak ditimpa build berikutnya.
        static WallScript BuildWallScript() => M1ActorBuilder.LoadOrCreate<WallScript>(RoomsDir + "WallScript_Lantai1.asset", s => s.lines = new[]
        {
            "Muridku, kalau kau membaca ini, baramu masih hidup.",
            "Para penjaga tidak mati. Mereka hanya lupa siapa diri mereka.",
            "Bebaskan mereka, dan api mereka akan pulang ke obor.",
            "Sesuatu di bawah sana menelan cahaya. Ia selalu lapar.",
            "Penjaga terkuat pun jatuh di sini. Jangan lengah.",
            "Lenteraku mulai redup. Kukirim pulang selagi masih menyala.",
            "Ia meniru suara orang yang kau sayangi. Jangan menjawab.",
            "Aku mendengar napasnya di balik dinding ini.",
            "Kalau aku tidak kembali, jangan cari aku. Cari tungkunya.",
            "Tungku menunggu di ruang terdalam. Nyalakan, apa pun yang terjadi.",
        });

        static Object[] Refs(SerializedObject so, string field)
        {
            var p = so.FindProperty(field);
            var result = new Object[p.arraySize];
            for (int i = 0; i < p.arraySize; i++) result[i] = p.GetArrayElementAtIndex(i).objectReferenceValue;
            return result;
        }

        static void SetRefs(SerializedObject so, string field, Object[] values)
        {
            var p = so.FindProperty(field);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        // Objek DontSave bertahan walau scene berganti; tanpa ini pratinjau mengganggu GameObject.Find di test arena.
        [InitializeOnLoadMethod]
        static void HookPreviewCleanup() =>
            UnityEditor.SceneManagement.EditorSceneManager.sceneOpened += (_, __) => ClosePreview();

        [MenuItem("Runecrypt/Ruangan/Tutup Pratinjau")]
        static void ClosePreview()
        {
            var old = GameObject.Find("RoomPreview");
            if (old != null) Object.DestroyImmediate(old);
        }

        // Pratinjau: cap peta teks yang dipilih ke scene aktif, tanpa ikut tersimpan (spec M4a §5).
        [MenuItem("Runecrypt/Ruangan/Pratinjau")]
        static void Preview()
        {
            // Tanpa pilihan: peta pertama di folder, supaya menu tetap berguna.
            var text = Selection.activeObject as TextAsset
                       ?? AssetDatabase.LoadAssetAtPath<TextAsset>(MapsDir + "mudah_kapel_empat_pilar.txt");
            ClosePreview();
            var room = RoomStamper.Stamp(RoomMap.Parse(text.text), BuildPalette(), new Vector2Int(0, 40), null, "RoomPreview",
                new[] { DoorSide.Up, DoorSide.Down, DoorSide.Left, DoorSide.Right });
            foreach (var t in room.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.DontSave;
            Selection.activeGameObject = room.gameObject;
            SceneView.lastActiveSceneView?.Frame(new Bounds(new Vector3(15f, 48.5f, 0f), new Vector3(32f, 19f, 1f)), false);
        }
    }
}
