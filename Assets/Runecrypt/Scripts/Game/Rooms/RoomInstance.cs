using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Satu ruangan hasil cap. Hanya ruangan yang sedang dimasuki yang hidup (spec M4a §6.9: performa).
    public class RoomInstance : MonoBehaviour
    {
        readonly List<Transform> spawns = new List<Transform>();
        readonly Dictionary<DoorSide, DoorGate> gates = new Dictionary<DoorSide, DoorGate>();

        public Rect WorldRect { get; private set; }
        public Vector2Int Origin { get; private set; }
        public RoomMap Map { get; private set; }
        public IReadOnlyList<Transform> Spawns => spawns;
        public IEnumerable<DoorGate> Gates => gates.Values;

        public void Init(RoomMap map, Vector2Int origin)
        {
            Map = map;
            Origin = origin;
            WorldRect = new Rect(origin.x, origin.y, RoomMap.Width, RoomMap.Height);
        }

        public void AddSpawn(Transform t) => spawns.Add(t);
        public void AddGate(DoorGate g) => gates[g.Side] = g;
        public DoorGate Gate(DoorSide side) => gates.TryGetValue(side, out var g) ? g : null;

        // Titik tengah sel peta di dunia.
        public Vector2 CellCenter(Vector2Int cell) => new Vector2(Origin.x + cell.x + 0.5f, Origin.y + cell.y + 0.5f);

        public void SetLive(bool live)
        {
            foreach (Transform child in transform) child.gameObject.SetActive(live);
        }
    }
}
