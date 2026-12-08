using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    public struct MapSprites { public Sprite pixel, frame, chest, skull, crown, seal; }

    // Peta Lentera (spec 2026-12-08 §5): satu kotak per ruangan, sambungan pintu, ikon, dan titik pemain.
    // Dipakai dua kali oleh HudView: minimap (12x7) dan peta penuh (24x15).
    // Tanpa latar (spec 2026-12-09): kotak berlubang, semua elemen bertepi gelap 1 px supaya terbaca di atas lantai.
    public class FloorMapView : MonoBehaviour
    {
        static readonly Color Ink = Hex("#07060B"), SeenLine = Hex("#8C7AC0"), VisitFill = Hex("#1C1828"), Ember = Hex("#E07A3A"),
            LitFill = Hex("#B9874A"), LitEdge = Hex("#F2C27A"), Gold = Hex("#FFCC66"), Red = Hex("#E0474C"), Bone = Hex("#D9D1BD"),
            SealDimCol = Hex("#6E2A30");
        static readonly Vector2Int Dot = new Vector2Int(2, 2);

        class Cell { public Image ink, frame, fill, seal, icon; }

        readonly Dictionary<FloorRoom, Cell> cells = new Dictionary<FloorRoom, Cell>();
        readonly List<(FloorRoom a, FloorRoom b, Image img, Image ink)> links = new List<(FloorRoom, FloorRoom, Image, Image)>();
        readonly Dictionary<FloorRoom, MapIcon> icons = new Dictionary<FloorRoom, MapIcon>();
        Vector2Int cellSize;
        int gap;
        MapSprites sprites;
        RectTransform dotRoot;
        CanvasGroup dotGroup;

        public RectTransform Rect => (RectTransform)transform;
        internal Vector2 DotLocal { get; private set; }

        public static FloorMapView Create(RectTransform parent, string name, FloorLayout layout, Vector2Int cell, int gap, MapSprites sprites)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            var view = rt.gameObject.AddComponent<FloorMapView>();
            view.Build(layout, cell, gap, sprites);
            return view;
        }

        void Build(FloorLayout layout, Vector2Int cell, int gap, MapSprites s)
        {
            cellSize = cell; this.gap = gap; sprites = s;
            int size = 0;
            foreach (var r in layout.Rooms) size = Mathf.Max(size, Mathf.Max(r.Cell.x, r.Cell.y) + 1);
            Rect.sizeDelta = new Vector2(size * (cell.x + gap) - gap, size * (cell.y + gap) - gap);

            // Sambungan lebih dulu supaya tergambar di bawah kotak; semua tepi gelap garis di bawah semua garis.
            var segs = new List<(FloorRoom a, FloorRoom b, Vector2 pos, Vector2 size, Vector2 pad)>();
            foreach (var r in layout.Rooms)
                foreach (var (_, o) in layout.Exits(r))
                {
                    if (o.Cell.x < r.Cell.x || o.Cell.y < r.Cell.y) continue; // satu kali per pasang
                    bool horizontal = o.Cell.x != r.Cell.x;
                    var p = Origin(r);
                    var pos = horizontal ? new Vector2(p.x + cell.x, p.y + cell.y / 2 - 1) : new Vector2(p.x + cell.x / 2 - 1, p.y + cell.y);
                    segs.Add((r, o, pos, horizontal ? new Vector2(gap, 2) : new Vector2(2, gap), horizontal ? new Vector2(0, 1) : new Vector2(1, 0)));
                }
            var inks = new List<Image>();
            foreach (var g in segs)
            {
                var ink = Img("LinkInk", Rect, g.pos - g.pad, g.size + g.pad * 2, s.pixel);
                ink.color = Ink;
                inks.Add(ink);
            }
            // Tepi gelap kotak (1 px di luar kotak) di bawah garis, supaya tidak memotong ujung garis di minimap (jarak 3).
            var roomInks = new Dictionary<FloorRoom, Image>();
            foreach (var r in layout.Rooms)
                roomInks[r] = Sliced(Img("Ink", Rect, Origin(r) - Vector2.one, cell + Vector2Int.one * 2, s.frame));
            for (int i = 0; i < segs.Count; i++)
                links.Add((segs[i].a, segs[i].b, Img("Link", Rect, segs[i].pos, segs[i].size, s.pixel), inks[i]));
            foreach (var r in layout.Rooms)
            {
                var p = Origin(r);
                var c = new Cell
                {
                    ink = roomInks[r],
                    fill = Img("Fill", Rect, p + Vector2.one, cell - Vector2Int.one * 2, s.pixel),
                    frame = Sliced(Img("Frame", Rect, p, cell, s.frame)),
                    seal = Img("Seal", Rect, p, cell, s.seal),
                    icon = Img("Icon", Rect, p + new Vector2((cell.x - 5) / 2, (cell.y - 5) / 2), new Vector2(5, 5), null),
                };
                cells[r] = c;
            }
            dotRoot = Img("Player", Rect, Vector2.zero, Dot + Vector2Int.one * 2, s.pixel).rectTransform;
            dotRoot.GetComponent<Image>().color = Bone;
            Img("Core", dotRoot, Vector2.one, Dot, s.pixel).color = Red;
            dotGroup = dotRoot.gameObject.AddComponent<CanvasGroup>();
            dotRoot.gameObject.SetActive(false);
        }

        Vector2 Origin(FloorRoom r) => new Vector2(r.Cell.x * (cellSize.x + gap), r.Cell.y * (cellSize.y + gap));

        public void Refresh(MinimapModel model, bool bossUnlocked)
        {
            foreach (var (a, b, img, ink) in links)
            {
                img.enabled = ink.enabled = model.ShowLink(a, b);
                img.color = model.LinkLit(a, b) ? LitFill : SeenLine;
            }
            foreach (var kv in cells)
            {
                var r = kv.Key; var c = kv.Value;
                var state = model.StateOf(r);
                var icon = model.IconOf(r, bossUnlocked);
                icons[r] = icon;
                bool box = state != MapCellState.Hidden;
                c.ink.enabled = c.frame.enabled = c.fill.enabled = box;
                c.ink.color = Ink;
                c.fill.color = state == MapCellState.Cleared ? LitFill : state == MapCellState.Visited ? VisitFill : Color.clear; // terlihat = berlubang
                c.frame.color = model.IsCurrent(r) ? Gold
                    : state == MapCellState.Cleared ? LitEdge : state == MapCellState.Visited ? Ember : SeenLine;
                c.seal.enabled = icon == MapIcon.SealDim;
                c.seal.color = SealDimCol;
                c.icon.enabled = icon != MapIcon.None;
                c.icon.sprite = icon == MapIcon.Treasure ? sprites.chest : icon == MapIcon.MiniBoss ? sprites.crown : sprites.skull;
                c.icon.color = icon == MapIcon.Treasure || icon == MapIcon.MiniBoss ? Color.white
                    : icon == MapIcon.SealDim ? new Color(Red.r, Red.g, Red.b, 0.55f) : Red;
            }
        }

        public void SetPlayer(FloorRoom room, Vector2 world, Rect roomRect)
        {
            if (room == null || !cells.ContainsKey(room)) { dotRoot.gameObject.SetActive(false); return; }
            DotLocal = MapMath.InCell(world, roomRect, cellSize, Dot);
            dotRoot.anchoredPosition = Origin(room) + DotLocal - Vector2.one; // tepi tulang 1 px di sekeliling inti 2x2
            dotRoot.gameObject.SetActive(true);
        }

        internal Color CellColor(FloorRoom r) => cells[r].fill.color;
        internal Color FrameColor(FloorRoom r) => cells[r].frame.color;
        internal bool InkShown(FloorRoom r) => cells[r].ink.enabled;
        internal bool LinkInkShown(FloorRoom a, FloorRoom b)
        {
            foreach (var l in links) if ((l.a == a && l.b == b) || (l.a == b && l.b == a)) return l.ink.enabled;
            return false;
        }
        internal MapIcon ShownIcon(FloorRoom r) => icons.TryGetValue(r, out var i) ? i : MapIcon.None;

        void Update()
        {
            float a = 0.8f + 0.2f * Mathf.Cos(2f * Mathf.PI * Time.unscaledTime); // ±1 Hz, 1 → 0,6 → 1
            dotGroup.alpha = a;
            foreach (var kv in icons)
                if (kv.Value == MapIcon.SealOpen) cells[kv.Key].icon.color = new Color(Red.r, Red.g, Red.b, a);
        }

        static Image Img(string name, Transform parent, Vector2 pos, Vector2 size, Sprite sprite)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            return img;
        }

        // Border 9-slice 1 px sprite = 1 unit UI (tanpa ini sprite 16 PPU di canvas 100 PPU membuat border ±6 px).
        static Image Sliced(Image img)
        {
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f / img.pixelsPerUnit;
            return img;
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
    }
}
