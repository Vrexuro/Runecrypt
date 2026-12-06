using System.Collections.Generic;
using System.Linq;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace Runecrypt.Game
{
    // Mengecap peta teks ke Tilemap dan prefab (spec M4a §5 pendekatan B). Tembok tepi dan pengisi sudut =
    // tilemap padat; pilar dan tembok dalam = tile visual + satu badan per gugus (collider + ShadowCaster2D,
    // pola M1Builder), supaya penghalang di tengah arena membuat kantong gelap.
    public static class RoomStamper
    {
        static readonly DoorSide[] AllSides = { DoorSide.Up, DoorSide.Down, DoorSide.Left, DoorSide.Right };
        static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        public static RoomInstance Stamp(RoomMap map, RoomPalette palette, Vector2Int origin, Transform parent, string name,
            IReadOnlyCollection<DoorSide> openSides)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            var room = root.AddComponent<RoomInstance>();
            room.Init(map, origin);
            int wallLayer = LayerMask.NameToLayer("Walls");

            var grid = new GameObject("Grid").AddComponent<Grid>();
            grid.transform.SetParent(root.transform, false);
            var floor = Tilemap(grid, "Floor", -10);
            var obstacles = Tilemap(grid, "Obstacles", 0);
            var walls = Tilemap(grid, "Walls", 0);
            walls.gameObject.layer = wallLayer;
            walls.gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            var tc = walls.gameObject.AddComponent<TilemapCollider2D>();
            tc.compositeOperation = Collider2D.CompositeOperation.Merge;
            var composite = walls.gameObject.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;

            var shape = RoomRules.ShapeWalls(map);
            var open = new HashSet<Vector2Int>(openSides.SelectMany(RoomMap.SlotCells));
            var rng = new System.Random(origin.x * 73856093 ^ origin.y * 19349663); // kosmetik
            var pillarTile = palette.pillarTile != null ? palette.pillarTile : palette.wallTile;
            var blockers = new bool[RoomMap.Width, RoomMap.Height];

            for (int y = 0; y < RoomMap.Height; y++)
                for (int x = 0; x < RoomMap.Width; x++)
                {
                    var c = map[x, y];
                    var cell = new Vector3Int(origin.x + x, origin.y + y, 0);
                    floor.SetTile(cell, FloorTile(palette, rng));
                    bool solidWall = (c == RoomCell.Wall && shape[x, y]) || (c == RoomCell.Door && !open.Contains(new Vector2Int(x, y)));
                    if (solidWall) walls.SetTile(cell, palette.wallTile);
                    else if (c == RoomCell.Pillar || c == RoomCell.Wall)
                    {
                        obstacles.SetTile(cell, pillarTile);
                        blockers[x, y] = true;
                    }
                }
            tc.ProcessTilemapChanges();
            composite.GenerateGeometry();

            BuildBlockerBodies(blockers, room, wallLayer);
            PlaceProps(map, palette, room);
            foreach (var side in openSides) room.AddGate(BuildGate(side, room, palette, wallLayer));
            return room;
        }

        static Tilemap Tilemap(Grid grid, string name, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(grid.transform, false);
            var tm = go.AddComponent<Tilemap>();
            go.AddComponent<TilemapRenderer>().sortingOrder = order;
            return tm;
        }

        static TileBase FloorTile(RoomPalette p, System.Random rng)
        {
            if (p.floorTiles == null || p.floorTiles.Length == 0) return null;
            if (p.floorWeights == null || p.floorWeights.Length != p.floorTiles.Length) return p.floorTiles[rng.Next(p.floorTiles.Length)];
            int roll = rng.Next(p.floorWeights.Sum());
            for (int i = 0; i < p.floorTiles.Length; i++)
            {
                if (roll < p.floorWeights[i]) return p.floorTiles[i];
                roll -= p.floorWeights[i];
            }
            return p.floorTiles[0];
        }

        // Satu badan per gugus 4-terhubung: BoxCollider2D per sel dan satu ShadowCaster2D.
        static void BuildBlockerBodies(bool[,] blockers, RoomInstance room, int layer)
        {
            var seen = new bool[RoomMap.Width, RoomMap.Height];
            for (int y = 0; y < RoomMap.Height; y++)
                for (int x = 0; x < RoomMap.Width; x++)
                {
                    if (!blockers[x, y] || seen[x, y]) continue;
                    var cells = new List<Vector2Int>();
                    var q = new Queue<Vector2Int>();
                    q.Enqueue(new Vector2Int(x, y));
                    seen[x, y] = true;
                    while (q.Count > 0)
                    {
                        var p = q.Dequeue();
                        cells.Add(p);
                        foreach (var d in Dirs)
                        {
                            var n = p + d;
                            if (!RoomMap.InBounds(n.x, n.y) || seen[n.x, n.y] || !blockers[n.x, n.y]) continue;
                            seen[n.x, n.y] = true;
                            q.Enqueue(n);
                        }
                    }
                    var body = new GameObject("PillarBody");
                    body.layer = layer;
                    body.transform.SetParent(room.transform, false);
                    var anchor = cells[0];
                    body.transform.position = room.CellCenter(anchor);
                    foreach (var c in cells)
                    {
                        var box = body.AddComponent<BoxCollider2D>();
                        box.size = Vector2.one;
                        box.offset = c - anchor;
                    }
                    body.AddComponent<ShadowCaster2D>();
                }
        }

        static void PlaceProps(RoomMap map, RoomPalette palette, RoomInstance room)
        {
            var props = new GameObject("Props").transform;
            props.SetParent(room.transform, false);
            var spawns = new GameObject("Spawns").transform;
            spawns.SetParent(room.transform, false);
            for (int y = 0; y < RoomMap.Height; y++)
                for (int x = 0; x < RoomMap.Width; x++)
                {
                    var c = map[x, y];
                    Vector2 pos = room.CellCenter(new Vector2Int(x, y));
                    if (c == RoomCell.Spawn)
                    {
                        var s = new GameObject("Spawn").transform;
                        s.SetParent(spawns, false);
                        s.position = pos;
                        room.AddSpawn(s);
                        continue;
                    }
                    var prefab = palette.PrefabFor(c);
                    if (prefab == null) continue;
                    if (c == RoomCell.Sarcophagus) pos.x += 0.5f; // benda 2x1: di tengah dua sel
                    Object.Instantiate(prefab, pos, Quaternion.identity, props);
                }
        }

        static DoorGate BuildGate(DoorSide side, RoomInstance room, RoomPalette palette, int wallLayer)
        {
            var slot = RoomMap.SlotCells(side);
            Vector2 center = room.CellCenter(slot[0]) + (room.CellCenter(slot[slot.Count - 1]) - room.CellCenter(slot[0])) * 0.5f;
            var size = side == DoorSide.Up || side == DoorSide.Down ? new Vector2(2f, 1f) : new Vector2(1f, 3f);

            var go = new GameObject("Door_" + side);
            go.transform.SetParent(room.transform, false);
            go.transform.position = center;
            var trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = size;

            var barsGo = new GameObject("Bars");
            barsGo.layer = wallLayer;
            barsGo.transform.SetParent(go.transform, false);
            barsGo.transform.localScale = new Vector3(size.x, size.y, 1f); // sprite 1 tile direntangkan selebar celah
            var bars = barsGo.AddComponent<BoxCollider2D>();
            bars.size = Vector2.one;
            SpriteRenderer sr = null;
            if (palette.doorBarsSprite != null)
            {
                sr = barsGo.AddComponent<SpriteRenderer>();
                sr.sprite = palette.doorBarsSprite;
                sr.color = new Color(0.55f, 0.45f, 0.5f); // jeruji sementara lebih gelap dari tembok
            }
            var gate = go.AddComponent<DoorGate>();
            gate.Init(side, bars, sr);
            return gate;
        }
    }
}
