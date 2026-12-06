"""Konsep wujud mini boss M4c (reports/Referensi wujud mini boss.md): 3 usulan Ossuarium Hidup, 3 Pemungut Sumbu.

Hanya untuk dipilih user, belum aset game. Menulis PixelSpec ke ArtSource/codeart/m4c_concepts/, merendernya lewat
codeart2d (gratis, lokal), lalu menyusun lembar perbandingan ArtSource/prototype/m4c_konsep_miniboss.png.

    python ArtSource/scripts/codeart_m4c_concepts.py
"""
import json
import math
import shutil
import subprocess
import sys
from pathlib import Path

from PIL import Image, ImageDraw

sys.path.insert(0, str(Path(__file__).resolve().parent))
from codeart_m3s2 import Grid  # noqa: E402  (helper grid yang sama dengan aset M3s2)

ROOT = Path(__file__).resolve().parents[2]
SPECS = ROOT / "ArtSource" / "codeart" / "m4c_concepts"
OUT = SPECS / "out"
SHEET = ROOT / "ArtSource" / "prototype" / "m4c_konsep_miniboss.png"
RENDER = Path.home() / ".claude" / "skills" / "codeart2d" / "scripts" / "render_pixelspec.py"

# Palet GDD §7.1 ditambah bayangan tulang, karat, logam, asap, dan bayangan tembus.
PAL = {
    "K": "#1A1420", "D": "#342852", "P": "#544280",
    "B": "#D9D1BD", "b": "#A89F8C", "n": "#6E6656",
    "E": "#E0474C", "r": "#7A2A22",
    "o": "#FF8A3D", "y": "#FFCC66", "w": "#FFE296",
    "m": "#6A4A3A", "M": "#9A6A4A",
    "t": "#8A8494", "T": "#5A5464",
    "s": "#2A2230", "S": "#4A4058",
    "h": "#54428077", "H": "#1A142077", "q": "#E0474C99",
}


def skull(g, x, y, eye="K", big=False):
    rows = ([".BBBBB.", "BBBBBBB", "BKKBKKB", "BKKBKKB", "BBBnBBB", ".BnBnB.", ".B.B.B."] if big
            else [".BBB.", "BBBBB", "BKBKB", ".BBB.", ".BnB."])
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch != ".":
                g.px(x + i, y + j, ch)
    if eye != "K":
        if big:
            g.px(x + 1, y + 3, eye); g.px(x + 4, y + 3, eye)
        else:
            g.px(x + 1, y + 2, eye); g.px(x + 3, y + 2, eye)


def o1_gumpalan():
    g = Grid(32, 32)
    g.disc(16, 17, 13, "n")
    g.disc(15, 15, 11, "b")
    for a in range(0, 360, 40):  # tulang rusuk melengkung di permukaan
        r = math.radians(a)
        g.line(16 + math.cos(r) * 6, 17 + math.sin(r) * 6, 16 + math.cos(r + 0.5) * 12, 17 + math.sin(r + 0.5) * 12, "B")
    for x, y in [(4, 12), (22, 9), (5, 20), (21, 21), (12, 25), (9, 5)]:
        skull(g, x, y)
    g.disc(16, 18, 3.2, "K")  # celah inti bara padam
    g.disc(16, 18, 2, "r")
    g.px(16, 18, "E"); g.px(15, 18, "o")
    skull(g, 12, 3, eye="E", big=True)
    return g


def o2_tengkorak_agung():
    g = Grid(48, 32)
    g.disc(24, 12, 9, "B")  # tempurung
    for y in range(12, 22):
        g.line(17, y, 31, y, "B")
    g.disc(24, 10, 8.5, "m")  # helm penjaga berkarat
    for y in range(10, 32):
        for x in range(48):
            if g.c[y][x] == "m":
                g.c[y][x] = "B"
    g.line(16, 10, 32, 10, "M"); g.line(24, 3, 24, 9, "M")
    g.disc(20, 14, 2.4, "K"); g.disc(28, 14, 2.4, "K")
    g.px(20, 14, "E"); g.px(28, 14, "E"); g.px(21, 14, "E"); g.px(27, 14, "E")
    g.px(24, 17, "K"); g.px(23, 18, "K"); g.px(25, 18, "K")
    for y in range(21, 26):  # rahang
        g.line(19, y, 29, y, "b")
    for x in range(19, 30, 2):
        g.px(x, 21, "B"); g.px(x, 22, "K")
    for cx, d in [(7, 1), (41, -1)]:  # dua tangan tulang melayang
        for y in range(15, 21):
            g.line(cx - 4, y, cx + 4, y, "b")
        for i, fx in enumerate(range(cx - 4, cx + 5, 2)):
            g.line(fx, 21, fx, 26 + (i % 2), "B")
        g.line(cx + 4 * d, 21, cx + 6 * d, 18, "B")  # ibu jari
        for y in range(10, 15):
            g.px(cx - d, y, "n" if y % 2 else "B")
    return g


def o3_menara():
    g = Grid(32, 32)
    for x in range(5, 27):  # retakan dan debu di lantai
        g.px(x, 29, "D")
    for x in range(8, 24):
        g.px(x, 28, "P")
    g.line(4, 30, 9, 28, "K"); g.line(22, 28, 27, 30, "K")
    for i, (x, y) in enumerate([(13, 21), (11, 15), (14, 9), (12, 3)]):
        if i:
            g.line(x - 3, y + 6, x + 10, y + 5, "n")  # tulang melintang di antara tengkorak
        skull(g, x, y, eye="E" if i == 3 else "r", big=True)
    return g


def lantern(g, x, y):
    for j, row in enumerate([".m.", "mmm", "mwm", "myo", "mmm"]):
        for i, ch in enumerate(row):
            if ch != ".":
                g.px(x + i, y + j, ch)


def p1_pengumpul():
    g = Grid(32, 32)
    for y in range(8, 30):  # jubah tinggi melebar ke bawah
        half = 3 + (y - 8) * 0.35
        g.line(13 - half, y, 13 + half, y, "D" if y % 5 else "P")
    for x in range(6, 22, 3):
        g.px(x, 30, "D")  # ujung jubah compang-camping
    g.disc(13, 6, 4, "P")  # tudung
    g.disc(13, 7, 2.6, "K")
    g.px(12, 7, "E"); g.px(14, 7, "E")
    g.line(26, 29, 26, 3, "m")  # galah
    g.line(26, 3, 22, 3, "m"); g.line(22, 3, 22, 5, "M")  # kait
    g.line(15, 14, 25, 15, "B")  # lengan kerangka memegang galah
    g.px(25, 14, "B"); g.px(26, 15, "B")
    lantern(g, 21, 6)
    for (x, y) in [(27, 9), (27, 17)]:
        g.px(x, y - 1, "m")
        lantern(g, x - 1, y)
    lantern(g, 9, 18)  # lentera di pinggang
    return g


def p2_penghisap():
    g = Grid(32, 32)
    for cx, cy, r in [(16, 16, 7), (12, 19, 5), (20, 19, 5), (16, 11, 5), (11, 13, 3), (21, 13, 3)]:
        g.disc(cx, cy, r, "s")
    for cx, cy, r in [(15, 15, 4.5), (18, 18, 3)]:
        g.disc(cx, cy, r, "S")
    for ex in (13, 19):  # mata besar
        g.disc(ex, 15, 1.8, "K")
        g.px(ex, 15, "E"); g.px(ex, 16, "E")
    for ax, ay, bx, by in [(9, 14, 3, 5), (23, 14, 28, 5), (10, 21, 3, 27), (22, 21, 28, 26)]:
        g.line(ax, ay, bx, by, "s")  # lengan panjang
        g.disc(bx, by, 1.5, "T")  # tudung pemadam lilin
        g.px(bx, by, "t")
    for x, y in [(6, 10), (25, 10), (8, 25), (24, 23), (15, 4), (18, 28)]:
        g.px(x, y, "S")  # asap tersedot
    return g


def reaper(g, ox, body, dark, eye, edge):
    for y in range(9, 29):
        half = 2 + (y - 9) * 0.3
        g.line(ox + 7 - half, y, ox + 7 + half, y, body if y % 4 else dark)
    g.disc(ox + 7, 6, 3.5, body)
    g.disc(ox + 7, 7, 2.2, dark)
    g.px(ox + 6, 7, eye); g.px(ox + 8, 7, eye)
    g.line(ox + 12, 28, ox + 12, 4, edge[0])  # gagang sabit
    g.line(ox + 12, 4, ox + 4, 2, edge[1])  # bilah
    g.line(ox + 12, 5, ox + 6, 3, edge[2])


def p3_bayang_kembar():
    g = Grid(48, 32)
    reaper(g, 2, "h", "H", "q", ("h", "h", "H"))
    reaper(g, 31, "h", "H", "q", ("h", "h", "H"))
    reaper(g, 17, "P", "D", "E", ("m", "t", "w"))
    g.line(19, 14, 29, 15, "B")  # tangan yang asli memegang sabit
    return g


ASSETS = [
    ("o1_gumpalan_tulang", "O1 Gumpalan Tulang", o1_gumpalan),
    ("o2_tengkorak_agung", "O2 Tengkorak Penjaga Agung", o2_tengkorak_agung),
    ("o3_menara_tengkorak", "O3 Menara Tengkorak", o3_menara),
    ("p1_pengumpul_lentera", "P1 Pengumpul Lentera", p1_pengumpul),
    ("p2_penghisap_nyala", "P2 Penghisap Nyala", p2_penghisap),
    ("p3_bayang_kembar", "P3 Pemungut Bayang Kembar", p3_bayang_kembar),
]


def write(name, g):
    rows = g.rows()
    border = [(x, y) for y, r in enumerate(rows) for x, ch in enumerate(r)
              if ch != "." and (x in (0, g.w - 1) or y in (0, g.h - 1))]
    assert not border, f"{name}: piksel di tepi kanvas (butuh 1 px untuk garis luar) {border[:5]}"
    used = sorted({ch for r in rows for ch in r if ch != "."})
    spec = {
        "schema": "codeart2d.pixelspec.v1",
        "name": name,
        "canvas": [g.w, g.h],
        "palette": {c: PAL[c] for c in sorted(set(used) | {"K", "H", "h", "q"})},
        "outline": {"mode": "selout", "color": "K", "map": {"h": "H", "q": "H"}},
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
    images = []
    for name, label, fn in ASSETS:
        spec = write(name, fn())
        out = OUT / name
        subprocess.run([sys.executable, str(RENDER), "--spec", str(spec), "--output-dir", str(out),
                        "--preview-scale", "8"])
        # exit 4 = diterbitkan dengan QA fail (garis bertangga wajar untuk sketsa); selain 0/4 berarti gagal.
        if not out.exists():
            raise SystemExit(f"render {name} gagal")
        images.append((label, Image.open(next(out.rglob(f"frames/{name}.png"))).convert("RGBA")))

    scale, pad, label_h = 6, 16, 18
    cell_w = max(im.width for _, im in images) * scale + pad
    cell_h = max(im.height for _, im in images) * scale + pad + label_h
    sheet = Image.new("RGBA", (cell_w * 3 + pad, cell_h * 2 + pad), "#0E0A12")
    draw = ImageDraw.Draw(sheet)
    for i, (label, im) in enumerate(images):
        x0, y0 = pad + (i % 3) * cell_w, pad + (i // 3) * cell_h
        draw.text((x0, y0), label, fill="#FFCC66")
        big = im.resize((im.width * scale, im.height * scale), Image.NEAREST)
        sheet.alpha_composite(big, (x0, y0 + label_h))
        sheet.alpha_composite(im, (x0 + cell_w - pad - im.width, y0))  # ukuran asli 1x di pojok
    sheet.save(SHEET)
    print(f"[sheet] {SHEET}")


if __name__ == "__main__":
    main()
