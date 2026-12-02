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

        // Pratinjau: cap peta teks yang dipilih ke scene aktif, tanpa ikut tersimpan (spec M4a §5).
        [MenuItem("Runecrypt/Ruangan/Pratinjau")]
        static void Preview()
        {
            // Tanpa pilihan: peta pertama di folder, supaya menu tetap berguna.
            var text = Selection.activeObject as TextAsset
                       ?? AssetDatabase.LoadAssetAtPath<TextAsset>(MapsDir + "mudah_kapel_empat_pilar.txt");
            var old = GameObject.Find("RoomPreview");
            if (old != null) Object.DestroyImmediate(old);
            var room = RoomStamper.Stamp(RoomMap.Parse(text.text), BuildPalette(), new Vector2Int(0, 40), null, "RoomPreview",
                new[] { DoorSide.Up, DoorSide.Down, DoorSide.Left, DoorSide.Right });
            foreach (var t in room.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.DontSave;
            Selection.activeGameObject = room.gameObject;
            SceneView.lastActiveSceneView?.Frame(new Bounds(new Vector3(15f, 48.5f, 0f), new Vector3(32f, 19f, 1f)), false);
        }
    }
}
