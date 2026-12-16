"""Menulis PixelSpec properti Ruang Terdalam ke ArtSource/codeart/ (render: export_codeart.py).

    python ArtSource/scripts/codeart_m5b.py && python ArtSource/scripts/export_codeart.py furnace

Palet = kit makam (make_crypt_kit.py), cahaya dari kiri atas. furnace: f0 mati, f1..f4 menyala, 40x40 = 2,5 petak.
"""
import json
import math
from pathlib import Path

OUT = Path(__file__).resolve().parents[1] / "codeart"
PAL = {
    "k": "#1A1420", "n": "#0C080E",                                  # garis luar, rongga
    "1": "#282430", "2": "#3E3A48", "3": "#545060", "4": "#6E6A7A", "R": "#A8A2B2",  # batu
    "i": "#34303A", "I": "#4E4A56",                                  # besi
    "a": "#464448", "A": "#6E6A66",                                  # abu
    "m": "#283828", "M": "#384C32",                                  # lumut
    "d": "#96461E", "o": "#FF8A3D", "y": "#FFCC66", "w": "#FFF0C8",  # api
    "q": "#2A1A16", "e": "#4A2E1F", "f": "#6A4028", "h": "#8C5A36",  # kayu (sekeluarga dengan Mimik)
    "g": "#6E5226", "G": "#B48A40", "Y": "#F0CC78",                  # kuningan kusam
    "b": "#6E422A", "B": "#A8603A",                                  # batu terkena cahaya api
}


class Grid:
    def __init__(self, w, h):
        self.w, self.h, self.g = w, h, [["."] * w for _ in range(h)]

    def put(self, x, y, c):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.g[y][x] = c

    def at(self, x, y):
        return self.g[y][x] if 0 <= x < self.w and 0 <= y < self.h else "."

    def outline(self):
        edge = [(x, y) for y in range(self.h) for x in range(self.w) if self.g[y][x] == "."
                and any(self.at(x + a, y + b) not in ".k" for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
        for x, y in edge:
            self.put(x, y, "k")

    def rows(self):
        return ["".join(r) for r in self.g]


def write(name, frames, anchor):
    w, h = frames[0].w, frames[0].h
    used = {c for f in frames for r in f.rows() for c in r}
    spec = {
        "schema": "codeart2d.pixelspec.v1", "name": name, "canvas": [w, h], "anchor_px": anchor,
        "palette": {k: v for k, v in PAL.items() if k in used},
        "layers": [{"name": "art", "z": 0, "origin": [0, 0], "rows": frames[0].rows()}],
        "poses": {f"f{i}": f.rows() for i, f in enumerate(frames)},
        "frames": [{"name": f"f{i}", "layers": {"art": {"rows": f"f{i}", "dy": 0}}} for i in range(len(frames))],
    }
    return spec


# ---------- Tungku ----------
CX = 19.5


def inside_arch(x, y, grow=0.0):
    """Mulut lengkung: lebar 14, dasar baris 33, lengkung berpusat di baris 27."""
    dx = abs(x - CX)
    if y > 33:
        return False
    return dx <= 7 + grow if y >= 27 else dx * dx + (y - 27) ** 2 <= (7.2 + grow) ** 2


def brick(g, x, y, left, right, course, top):
    """Bata 7x3 dengan nat 1 px; sisi kiri atas terang, kanan gelap."""
    row = (y - top) // course
    off = 0 if row % 2 else 4
    fx, fy = (x + off) % 8, (y - top) % course
    if fy == course - 1 or fx == 7:
        return "1"
    tone = (x // 8 * 5 + row * 3 + off) % 5
    c = "3" if fy == 0 else "2"
    if tone == 0 and fy == 0:
        c = "4"
    if x > right - 5:
        c = "2" if c in "34" else "1"
    return c


def furnace(lit, t=0):
    g = Grid(40, 40)
    # badan bata
    for y in range(18, 35):
        for x in range(5, 35):
            g.put(x, y, brick(g, x, y, 5, 34, 4, 19))
    # bahu miring menuju cerobong
    for y in range(10, 18):
        half = 6.5 + (y - 10) * 1.1
        for x in range(40):
            if abs(x - CX) <= half:
                g.put(x, y, brick(g, x, y, int(CX - half), int(CX + half), 4, 10))
        g.put(int(CX - half + .5), y, "4")
    # leher dan bibir cerobong, lubangnya terlihat dari atas
    for y in range(5, 10):
        for x in range(14, 26):
            g.put(x, y, "4" if x == 14 else "1" if x > 22 or y == 9 else "2" if y % 4 else "3")
    for x in range(12, 28):
        g.put(x, 1, "R" if 13 < x < 24 else "4")
        for y in (2, 3):
            g.put(x, y, "3" if x < 24 else "2")
        g.put(x, 4, "2" if x < 24 else "1")
        g.put(x, 5, "1")
    for x in range(15, 25):
        g.put(x, 2, "n")
        g.put(x, 3, "n" if 15 < x < 24 else "1")
    # ambang batu (mantel)
    for x in range(3, 37):
        g.put(x, 17, "R" if x < 30 else "4")
        g.put(x, 18, "4" if x < 30 else "3")
        g.put(x, 19, "3" if x < 30 else "2")
        g.put(x, 20, "1")
    for x in (11, 20, 28):
        g.put(x, 18, "2"); g.put(x, 19, "1")
    # batu lengkung, satu balok per ~22 derajat
    for y in range(17, 35):
        for x in range(8, 32):
            if inside_arch(x, y, 3.2) and not inside_arch(x, y):
                if y >= 27:
                    seam = y in (30, 34)
                else:
                    a = math.degrees(math.atan2(27 - y, x - CX))
                    seam = int(a / 25.7) != int(math.degrees(math.atan2(27 - y, x + 1 - CX)) / 25.7)
                inner = inside_arch(x, y, 1.0)
                c = "1" if seam else "2" if inner else "3" if x > CX else "4"
                if lit and inner and not seam:
                    c = "B" if y > 24 else "b"
                if y > 20 or not 3 <= x <= 36:
                    g.put(x, y, c)
    # batu kunci dengan rune api
    for y in range(16, 23):
        for x in range(17, 23):
            if y < 22 or 17 < x < 22:
                g.put(x, y, "R" if y == 16 else "1" if x in (17, 22) or y == 22 else "3")
    rune = "y" if lit else "d"
    for x, y in ((19, 17), (20, 18), (19, 18), (18, 19), (19, 20), (20, 20), (21, 19)):
        g.put(x, y, rune if (x, y) != (19, 17) or not lit else "w")
    g.put(19, 19, "o" if lit else "1"); g.put(20, 19, "o" if lit else "1")
    # rongga
    for y in range(18, 34):
        for x in range(8, 32):
            if inside_arch(x, y) and y > 22 or (inside_arch(x, y) and not 17 <= x <= 22):
                g.put(x, y, "n")
    if lit:
        for x in range(13, 27):
            reach = 8.2 - abs(x - CX) * 0.62 + 1.9 * math.sin(x * 1.35 + t * math.pi / 2) + 1.1 * math.sin(x * .7 - t * math.pi)
            for y in range(22, 33):
                k = (32 - y) / max(reach, 1)
                if inside_arch(x, y) and k <= 1 and g.at(x, y) == "n":
                    g.put(x, y, "w" if k < .28 and abs(x - CX) < 4 else "y" if k < .55 else "o" if k < .85 else "d")
    # kayu dan abu di dasar rongga
    for x in range(13, 27):
        g.put(x, 33, ("o" if (x + t) % 3 else "y") if lit else ("A" if x % 4 == 1 else "a"))
        if not lit and abs(x - CX) < 5:
            g.put(x, 32, "a" if x % 3 else "A")
    if not lit:
        for x, y in ((16, 31), (17, 31), (18, 30), (21, 31), (22, 30), (23, 30)):
            g.put(x, y, "i")
        g.put(19, 31, "a"); g.put(20, 31, "a")
    # jeruji besi
    for x in range(13, 27, 3):
        g.put(x, 33, "i"); g.put(x, 32, "I")
    # alas: muka atas terang, muka depan gelap, lebih lebar dari badan
    for x in range(2, 38):
        g.put(x, 34, "4" if x < 31 else "3")
        g.put(x, 35, "3")
        g.put(x, 36, "2")
        g.put(x, 37, "1" if x % 9 == 4 else "2" if x < 30 else "1")
        g.put(x, 38, "1")
    for x in (9, 18, 27, 34):
        g.put(x, 36, "1")
    if lit:  # cahaya jatuh di muka atas alas
        for x in range(11, 29):
            g.put(x, 34, "y" if 14 < x < 25 else "B")
            g.put(x, 35, "B" if 13 < x < 26 else "b")
    else:  # abu tumpah
        for x, y in ((15, 34), (16, 34), (17, 35), (18, 34), (21, 35), (22, 34), (24, 34), (19, 35)):
            g.put(x, y, "a")
    # jelaga di atas lengkung, retak, lumut, dan pecahan supaya tepinya tidak lurus
    for x, y in ((14, 21), (15, 21), (24, 21), (25, 21)):
        g.put(x, y, "1")
    for x, y in ((30, 22), (30, 23), (31, 24), (30, 25), (31, 26)):
        g.put(x, y, "k")
    for x, y, c in ((5, 33, "M"), (6, 33, "m"), (5, 32, "m"), (3, 35, "M"), (4, 35, "m"), (3, 36, "m"), (33, 33, "m"), (34, 35, "M"),
                    (35, 35, "m"), (7, 16, "."), (3, 17, "."), (36, 17, "4"), (2, 34, ".")):
        g.put(x, y, c)
    for x, y, c in ((0, 37, "3"), (0, 38, "1"), (1, 38, "2"), (38, 38, "2"), (39, 38, "1"), (38, 37, "3")):
        g.put(x, y, c)
    g.outline()
    return g


def furnace_top():
    """Cerobong dan bahu (baris 0-15) sebagai sprite depan: menutupi karakter yang berdiri di belakang tungku."""
    g = furnace(False)
    for y in range(16, 40):
        g.g[y] = ["."] * 40
    return g


def shadow(w, h, cx, half, top):
    """Bayangan tapak: elips pipih pekat di kaki benda, tepinya berselang; transparansi diatur SpriteRenderer."""
    g = Grid(w, h)
    for y in range(h):
        for x in range(w):
            r = ((x - cx) / half) ** 2 + ((y - top) / (h - 1 - top)) ** 2
            if r < .72:
                g.put(x, y, "n")
            elif r < 1 and (x + y) % 2:
                g.put(x, y, "n")
    return g


# ---------- Peti boss ----------
def wood(x, y, dark, mid, light):
    """Papan mendatar 4 baris: tepi atas terang, nat gelap, serat acak-tetap."""
    r = y % 4
    if r == 3:
        return dark
    if (x * 7 + (y // 4) * 11) % 13 == 0:
        return dark
    return light if r == 0 else mid


def strap(g, x0, y0, y1, knots):
    """Pita besi tegak 3 px: kiri terang, kanan gelap, paku keling."""
    for y in range(y0, y1 + 1):
        for i, c in enumerate("421"):
            g.put(x0 + i, y, c)
    for y in knots:
        g.put(x0 + 1, y, "R")


def chest_body(g):
    """Badan x 5..26, y 17..27: lebih sempit dan lebih gelap daripada tutup, berkaki besi."""
    for y in range(17, 28):
        for x in range(5, 27):
            g.put(x, y, wood(x, y + 2, "q", "e", "f") if x < 24 else wood(x, y + 2, "q", "q", "e"))
    for x in range(5, 27):  # sabuk kuningan bawah
        g.put(x, 26, "G" if x < 20 else "g")
        g.put(x, 27, "g")
    strap(g, 8, 18, 27, (20, 24))
    strap(g, 21, 18, 27, (20, 24))
    for x0 in (4, 25):  # siku sudut dan kaki
        for y in range(24, 30):
            for i, c in enumerate("321"):
                g.put(x0 + i, y, c)


def chest_base(g):
    for x, y, c in ((7, 28, "q"), (12, 28, "q"), (2, 29, "2"), (3, 29, "1"), (29, 29, "1"), (4, 29, "m"), (5, 28, "M"), (27, 28, "m"), (28, 29, "M")):
        g.put(x, y, c)


def chest_closed():
    g = Grid(32, 32)
    chest_body(g)
    # tutup cembung x 3..28, y 6..16; makin ke atas makin sempit
    inset = {6: 4, 7: 2, 8: 1}
    for y in range(6, 16):
        a, b = 3 + inset.get(y, 0), 28 - inset.get(y, 0)
        for x in range(a, b + 1):
            c = "R" if y == 6 and x < 22 else wood(x, y + 1, "e", "f", "h")
            if x > 23 and c in "fh":
                c = "e" if c == "f" else "f"
            g.put(x, y, c)
    for x in range(3, 29):
        g.put(x, 14, "Y" if 5 < x < 12 else "G" if x < 21 else "g")
        g.put(x, 15, "g")
        g.put(x, 16, "q")
    strap(g, 8, 7, 15, (9, 13))
    strap(g, 21, 7, 15, (9, 13))
    g.put(8, 6, "R"); g.put(9, 6, "R"); g.put(10, 6, "4"); g.put(21, 6, "4"); g.put(22, 6, "4"); g.put(23, 6, "2")
    for x0 in (3, 26):  # siku sudut tutup
        for y in range(12, 16):
            for i, c in enumerate("431" if x0 == 3 else "321"):
                g.put(x0 + i, y, c)
    # gembok segel: perisai kuningan dengan rune api
    rows = ("GYYYYG", "YGGGGg", "YGdoGg", "YGooGg", "YGodGg", "gGGGGg", ".gggg.")
    for j, r in enumerate(rows):
        for i, c in enumerate(r):
            if c != ".":
                g.put(13 + i, 13 + j, c)
    chest_base(g)
    g.outline()
    return g


def chest_open():
    g = Grid(32, 32)
    chest_body(g)
    # sisi dalam tutup yang rebah ke belakang
    for y in range(2, 12):
        a, b = (6, 25) if y == 2 else (4, 27)
        for x in range(a, b + 1):
            edge = y in (2, 3) or x in (a, b)
            g.put(x, y, ("R" if y == 2 and x < 20 else "G" if x < 20 else "g") if edge else "q" if y % 4 else "n")
    for x0 in (8, 21):
        for y in range(4, 12):
            g.put(x0 + 1, y, "1"); g.put(x0 + 2, y, "i")
    # rongga dan bibir depan
    for y in range(12, 17):
        for x in range(4, 28):
            g.put(x, y, "n")
    for x in range(4, 28):
        g.put(x, 16, "Y" if 5 < x < 12 else "G" if x < 21 else "g")
        g.put(x, 17, "g")
    for y in range(12, 17):
        for x, c in ((3, "4"), (4, "3"), (27, "2"), (28, "1")):
            g.put(x, y, c)
    # bara segel yang baru pecah, tersisa di dasar rongga
    for x in range(8, 24):
        g.put(x, 15, "d" if (x * 5) % 7 < 4 else "b")
    for x in (11, 14, 15, 19):
        g.put(x, 15, "o")
    for x, y, c in ((14, 18, "g"), (15, 18, "G"), (16, 18, "g"), (14, 19, "1"), (15, 19, "n"), (16, 19, "1"), (17, 18, "g")):
        g.put(x, y, c)
    chest_base(g)
    g.outline()
    return g


SPECS = {"furnace": write("furnace", [furnace(False)] + [furnace(True, t) for t in range(4)], [20, 39]),
         "furnace_shadow": write("furnace_shadow", [shadow(52, 14, 26.5, 25, 5)], [26, 7]),
         "boss_chest": write("boss_chest", [chest_closed(), chest_open()], [16, 30]),
         "boss_chest_shadow": write("boss_chest_shadow", [shadow(38, 10, 19.5, 18, 4)], [19, 5]),
         "furnace_top": write("furnace_top", [furnace_top()], [20, 39])}

if __name__ == "__main__":
    for name, spec in SPECS.items():
        (OUT / f"{name}.pixelspec.json").write_text(json.dumps(spec, indent=1), encoding="utf-8")
        print(name, spec["canvas"], len(spec["poses"]), "pose")
