using Runecrypt.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Runecrypt.Game
{
    // Bahan pengecap ruangan (spec M4a §6.3): tile dan prefab per jenis sel peta. Diisi builder M4a.
    [CreateAssetMenu(menuName = "Runecrypt/Room Palette")]
    public class RoomPalette : ScriptableObject
    {
        [Tooltip("Ubin lantai; dipilih dengan bobot di floorWeights (kosong = sama rata).")]
        public TileBase[] floorTiles;
        public int[] floorWeights;
        public TileBase wallTile;
        [Tooltip("Ubin pilar dan tembok dalam (kosong = pakai wallTile).")]
        public TileBase pillarTile;
        public Sprite doorBarsSprite;
        [Tooltip("M5b: bingkai emas pintu menuju ruang harta.")]
        public Sprite treasureDoorFrame;

        public GameObject tombstone, sarcophagus, brazier, urn, frostPuddle, iceCrystal, lightningPillar;

        public GameObject PrefabFor(RoomCell c)
        {
            switch (c)
            {
                case RoomCell.Tombstone: return tombstone;
                case RoomCell.Sarcophagus: return sarcophagus;
                case RoomCell.Brazier: return brazier;
                case RoomCell.Urn: return urn;
                case RoomCell.FrostPuddle: return frostPuddle;
                case RoomCell.IceCrystal: return iceCrystal;
                case RoomCell.LightningPillar: return lightningPillar;
                default: return null;
            }
        }
    }
}
