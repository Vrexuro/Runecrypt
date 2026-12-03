"""Konsep halus M4c: O1 Gumpalan Tulang (Ossuarium Hidup) dan P1 Pengumpul Lentera (Pemungut Sumbu).

48x48, bayangan bertingkat (cahaya dari kiri atas), varian "terang" (Tersingkap) dan "gelap" (hanya mata,
inti bara, dan lentera yang tampak; GDD §5.5). Masih konsep untuk dipilih user, belum aset game.

    python ArtSource/scripts/codeart_m4c_refine.py
"""
import json
import math
import shutil
import subprocess
import sys
from pathlib import Path

from PIL import Image, ImageDraw

sys.path.insert(0, str(Path(__file__).resolve().parent))
from codeart_m3s2 import Grid  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SPECS = ROOT / "ArtSource" / "codeart" / "m4c_refine"
OUT = SPECS / "out"
SHEET = ROOT / "ArtSource" / "prototype" / "m4c_konsep_halus.png"
RENDER = Path.home() / ".claude" / "skills" / "codeart2d" / "scripts" / "render_pixelspec.py"

PAL = {
    "K": "#1A1420", "k": "#261C2C",  # k = gelap bagian dalam (bukan warna garis luar)
    # tulang: terang -> paling gelap
    "B": "#E6DFCB", "b": "#B8AE98", "n": "#7E7462", "N": "#4A4238",
    # bara dan mata
    "E": "#E0474C", "e": "#FF9A8A", "r": "#7A2A22", "o": "#FF8A3D", "y": "#FFCC66", "w": "#FFE296",
    # jubah ungu makam + pantulan hangat lentera
    "D": "#342852", "P": "#544280", "Q": "#6E5AA0", "U": "#8A5A6A",
    # kayu galah dan besi lentera
    "m": "#5A3E30", "M": "#8A6248", "t": "#8A8494", "T": "#4E4858",
}

# Versi gelap: tubuh hampir hilang, yang menyala (mata, inti, kaca lentera) tetap.
DARK = {
    "B": "#2A2432", "b": "#241F2C", "n": "#1F1A27", "N": "#1C1723",
    "D": "#17131F", "P": "#1C1729", "Q": "#211B30", "U": "#241C28",
    "m": "#1E171C", "M": "#251D22", "t": "#2A2630", "T": "#201C26",
}


def stamp(g, x, y, rows):
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch != ".":
                g.px(x + i, y + j, ch)


SKULL = [".BBb.", "BBBbn", "Bkbkn", ".bnb.", ".n.n."]
BIG_SKULL = ["..BBBBb..", ".BBBBBbn.", "BBBBBBbbn", "BkkBBbkkn", "BkEBBbkEn", ".BBBkbbn.", ".bBnBnbn.", "..B.b.n.."]
LANTERN = ["..t..", ".TTT.", "TwwyT", "TwyoT", "TyooT", ".TTT."]


def blob(g, discs, ch, grow=0.0, dx=0, dy=0):
    for cx, cy, r in discs:
        if r + grow > 0:
            g.disc(cx + dx, cy + dy, r + grow, ch)


def o1_gumpalan():
    g = Grid(48, 48)
    discs = [(24, 27, 16), (15, 31, 10), (33, 31, 10), (24, 18, 10), (12, 23, 6), (36, 23, 6)]
    blob(g, discs, "N")
    blob(g, discs, "n", -2, -1, -1)
    blob(g, discs, "b", -5, -2, -3)
    for cx, cy, r, a0, a1 in [(13, 33, 7, 150, 260), (35, 33, 7, 280, 390), (24, 40, 6, 200, 340)]:
        for a in range(a0, a1, 6):  # tulang rusuk: garis terang dengan bayangan di bawahnya
            x, y = cx + math.cos(math.radians(a)) * r, cy + math.sin(math.radians(a)) * r
            g.px(x, y + 1, "N")
            g.px(x, y, "B")
    for (x0, y0, x1, y1) in [(9, 38, 4, 43), (39, 38, 44, 43)]:  # tulang paha mencuat
        g.line(x0, y0, x1, y1, "b")
        g.line(x0, y0 - 1, x1, y1 - 1, "B")
        stamp(g, x1 - 1, y1 - 1, ["BB", "bn"])
    for x, y in [(8, 24), (35, 24), (10, 33), (33, 34), (18, 38), (26, 38)]:
        stamp(g, x, y, SKULL)
    g.disc(24, 29, 4.6, "k")  # celah inti bara padam
    g.disc(24, 29, 3.2, "r")
    g.disc(24, 29, 1.9, "E")
    g.px(24, 29, "o"); g.px(23, 28, "y")
    for (x0, y0, x1, y1) in [(20, 26, 17, 23), (28, 32, 31, 35), (27, 25, 30, 22)]:
        g.line(x0, y0, x1, y1, "k")  # retakan dari inti
    stamp(g, 20, 8, BIG_SKULL)
    g.px(22, 11, "e")  # kilau mata
    return g


def p1_pengumpul():
    g = Grid(48, 48)
    cx = 19
    for y in range(15, 44):  # jubah melebar ke bawah, terang di kiri, pantulan hangat di kanan
        half = 4 + (y - 15) * 0.42
        x0, x1 = round(cx - half), round(cx + half)
        for x in range(x0, x1 + 1):
            u = (x - x0) / max(1, x1 - x0)
            g.px(x, y, "Q" if 0.15 < u < 0.3 else "P" if u < 0.6 else "D")
        g.px(x1, y, "U")
    for k in range(4):  # lipatan jubah
        g.line(cx - 2 + k * 3, 22, cx - 6 + k * 4.5, 42, "D")
    for x in range(4, 36):  # ujung compang-camping
        if x % 4 in (0, 1):
            g.px(x, 43, ".")
    g.line(cx - 7, 26, cx + 7, 26, "m")  # tali pinggang
    g.disc(cx, 11, 6, "P")  # tudung
    g.disc(cx - 1, 9, 3.5, "Q")
    g.px(cx - 1, 4, "P"); g.px(cx, 4, "P")
    g.disc(cx + 1, 12, 3.6, "k")
    for ex in (cx - 1, cx + 3):
        g.px(ex, 12, "E")
    g.px(cx - 1, 11, "e")
    for i in range(3):  # lengan jubah ke galah
        g.line(cx + 4, 19 + i, cx + 12, 21 + i, "D" if i == 2 else "P")
    stamp(g, 32, 19, ["Bb.", "BBb", ".bn"])  # tangan kerangka
    for y in range(4, 45):  # galah kayu dua tone
        g.px(35, y, "m"); g.px(34, y, "M")
    g.line(35, 3, 41, 3, "T"); g.line(42, 4, 42, 8, "T")  # kait besi
    for y in range(9, 11):
        g.px(42, y, "t")
    stamp(g, 40, 11, LANTERN)
    g.line(36, 22, 40, 22, "T")  # lengan kait kecil di galah
    g.px(40, 23, "t")
    stamp(g, 38, 24, LANTERN)
    g.px(cx - 4, 27, "t")  # lentera di pinggang
    stamp(g, cx - 6, 28, LANTERN)
    for y in range(29, 34):
        g.px(cx - 7, y, "U")
    return g


ASSETS = [("o1_gumpalan_tulang", "O1 Gumpalan Tulang (Ossuarium Hidup)", o1_gumpalan),
          ("p1_pengumpul_lentera", "P1 Pengumpul Lentera (Pemungut Sumbu)", p1_pengumpul)]


def write(name, g):
    rows = g.rows()
    border = [(x, y) for y, r in enumerate(rows) for x, ch in enumerate(r)
              if ch != "." and (x in (0, g.w - 1) or y in (0, g.h - 1))]
    assert not border, f"{name}: piksel di tepi kanvas {border[:5]}"
    used = sorted({ch for r in rows for ch in r if ch != "."} | {"K"})
    spec = {
        "schema": "codeart2d.pixelspec.v1",
        "name": name,
        "canvas": [g.w, g.h],
        "palette": {c: PAL[c] for c in used},
        "variants": {"terang": {}, "gelap": {c: v for c, v in DARK.items() if c in used}},
        "outline": {"mode": "solid", "color": "K"},
        "layers": [{"name": "art", "origin": [0, 0], "rows": rows}],
    }
    path = SPECS / f"{name}.pixelspec.json"
    path.write_text(json.dumps(spec, indent=1), encoding="utf-8")
    return path


def main():
    SPECS.mkdir(parents=True, exist_ok=True)
    if OUT.exists():
        shutil.rmtree(OUT)
    OUT.mkdir()
    rows = []
    for name, label, fn in ASSETS:
        spec = write(name, fn())
        out = OUT / name
        subprocess.run([sys.executable, str(RENDER), "--spec", str(spec), "--output-dir", str(out),
                        "--variants", "all", "--preview-scale", "8"])
        if not out.exists():  # exit 4 tetap diterbitkan (QA fail); selain itu gagal
            raise SystemExit(f"render {name} gagal")
        load = lambda v: Image.open(out / v / "frames" / f"{name}.png").convert("RGBA")
        rows.append((label, load("terang"), load("gelap")))

    scale, pad, label_h = 6, 20, 20
    w, h = 48 * scale, 48 * scale
    sheet = Image.new("RGBA", (pad + 2 * (w + pad) + 3 * 48 + pad, pad + len(rows) * (h + label_h + pad)), "#0E0A12")
    draw = ImageDraw.Draw(sheet)
    for i, (label, lit, dark) in enumerate(rows):
        y0 = pad + i * (h + label_h + pad)
        draw.text((pad, y0), f"{label}: terang (Tersingkap)", fill="#FFCC66")
        draw.text((pad + w + pad, y0), "gelap (hanya yang menyala tampak)", fill="#9A8AB0")
        sheet.alpha_composite(lit.resize((w, h), Image.NEAREST), (pad, y0 + label_h))
        sheet.alpha_composite(dark.resize((w, h), Image.NEAREST), (pad + w + pad, y0 + label_h))
        x1 = pad + 2 * (w + pad)
        draw.text((x1, y0), "1x", fill="#9A8AB0")
        sheet.alpha_composite(lit, (x1, y0 + label_h))
        sheet.alpha_composite(dark, (x1 + 48 + 8, y0 + label_h))
    sheet.save(SHEET)
    print(f"[sheet] {SHEET}")


if __name__ == "__main__":
    main()
