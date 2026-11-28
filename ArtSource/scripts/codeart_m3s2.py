"""PixelSpec M3s2 Efek Skill (Docs/plans/2026-11-27-m3s2-efek-skill.md): tulis ArtSource/codeart/<nama>.pixelspec.json.

Gambar dibuat dengan kode (grid berpixel), palet api spec Efek Skill §5.1. Setelah ini jalankan
`python ArtSource/scripts/export_codeart.py` untuk merender lewat codeart2d (gratis, lokal) dan menyalin ke Assets.

    python ArtSource/scripts/codeart_m3s2.py            # semua aset
    python ArtSource/scripts/codeart_m3s2.py burn_icon  # satu aset
"""
import json
import math
import sys
from pathlib import Path

OUT = Path(__file__).resolve().parents[1] / "codeart"

# Palet api, asap, es, batu (spec §5.1). Satu huruf per warna.
PAL = {
    "W": "#FFFFFF", "w": "#FFF3B0", "h": "#FFE7A0", "y": "#FFD060", "o": "#FF9A3C", "e": "#FF7A2A",
    "r": "#FF5A1F", "R": "#B8301A", "k": "#5A1612", "m": "#2A0A08",
    "s": "#4A4048", "S": "#2A2428", "x": "#100A0C",
    "I": "#D6F2FF", "i": "#9FD3E6", "b": "#5A9FC0",
    "g": "#7A7080", "G": "#3A3442", "d": "#3A2A28",
}


class Grid:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.c = [["."] * w for _ in range(h)]

    def px(self, x, y, ch):
        x, y = int(round(x)), int(round(y))
        if 0 <= x < self.w and 0 <= y < self.h:
            self.c[y][x] = ch

    def disc(self, cx, cy, r, ch):
        for y in range(self.h):
            for x in range(self.w):
                if (x - cx) ** 2 + (y - cy) ** 2 <= r * r + 0.3:
                    self.c[y][x] = ch

    def line(self, x0, y0, x1, y1, ch):
        n = max(1, int(math.ceil(max(abs(x1 - x0), abs(y1 - y0)))))
        for i in range(n + 1):
            self.px(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n, ch)

    def ring(self, cx, cy, r, ch, ry=None, step=0.04, skip=None):
        ry = r if ry is None else ry
        a, i = 0.0, 0
        while a < math.tau:
            if skip is None or not skip(i):
                self.px(cx + math.cos(a) * r, cy + math.sin(a) * ry, ch)
            a += step
            i += 1

    def rows(self):
        return ["".join(r) for r in self.c]


def from_rows(rows):
    g = Grid(len(rows[0]), len(rows))
    g.c = [list(r) for r in rows]
    return g


def write(name, frames, fps=10, loop=True, anchor=None):
    frames = [f.rows() if isinstance(f, Grid) else f for f in frames]
    h, w = len(frames[0]), len(frames[0][0])
    assert all(len(f) == h and all(len(r) == w for r in f) for f in frames), name
    used = sorted({ch for f in frames for r in f for ch in r if ch != "."})
    missing = [c for c in used if c not in PAL]
    assert not missing, f"{name}: warna tidak ada di palet {missing}"
    n = len(frames)
    spec = {
        "schema": "codeart2d.pixelspec.v1",
        "name": name,
        "canvas": [w, h],
        "anchor_px": anchor or [w // 2, h // 2],
        "palette": {c: PAL[c] for c in used},
        "poses": {f"f{i}": f for i, f in enumerate(frames)},
        "layers": [{"name": "art", "z": 0, "origin": [0, 0], "rows": "f0"}],
        "frames": [{"name": f"f{i}", "layers": {"art": {"rows": f"f{i}", "dy": 0}}} for i in range(n)],
        "clips": {"loop": {"frames": [f"f{i}" for i in range(n)], "duration_ms": [round(1000 / fps)] * n, "loop": loop}},
    }
    (OUT / f"{name}.pixelspec.json").write_text(json.dumps(spec, indent=1), encoding="utf-8")
    print(f"[spec] {name}: {w}x{h}, {n} frame")


# ---------- Task 2: infrastruktur ----------
def burn_icon():
    # Nyala kecil di atas kepala musuh yang Terbakar, 3 frame berkedip.
    write("burn_icon", [
        ["..y..", "..o..", ".yoy.", ".ory.", "rRoRr", ".RkR."],
        [".y...", "..oy.", ".yo..", ".oyr.", "rRoRr", ".RkR."],
        ["...y.", ".yo..", "..oy.", ".roy.", "rRoRr", ".RkR."],
    ], fps=10)


def ember_patch():
    # Bara di lantai (EmberPatch): 2 frame berkedip, sisa di lantai.
    write("ember_patch", [
        [".rwr.", "RoyoR", ".kRk."],
        [".ryr.", "RyoyR", ".kRk."],
    ], fps=6)


def hand_glow():
    write("hand_glow", [["wy", "yo"]], fps=1, loop=False)


# ---------- Task 3: Bintang Runtuh ----------
def skill_star():
    g = Grid(16, 16)
    for i in range(9):  # ekor api dari kanan atas
        ch = "w" if i < 2 else "y" if i < 4 else "o" if i < 6 else "r"
        g.px(6 + i, 9 - i, ch)
        if i > 1:
            g.px(6 + i, 10 - i, "R" if i > 5 else "o")
    g.disc(5, 10, 3, "k")
    g.disc(5, 10, 2.2, "d")
    g.px(4, 9, "e"); g.px(6, 11, "e"); g.px(5, 10, "y")
    g.px(3, 12, "R"); g.px(7, 8, "w")
    write("skill_star", [g])


def star_mark():
    # Tanda sasaran radius 2 tile (64 px): cincin luar putus-putus, cincin dalam berlawanan, 4 panah menyempit,
    # tanda X. 4 frame = hitung mundur 0,6 dtk (makin terang).
    frames = []
    for f in range(4):
        g = Grid(64, 64)
        outer = "r" if f < 2 else ("y" if f == 2 else "w")
        g.ring(31.5, 31.5, 30, outer, step=0.035, skip=lambda i, f=f: (i + f * 3) % 6 >= 4)
        g.ring(31.5, 31.5, 20, "o", step=0.05, skip=lambda i, f=f: (i - f * 2) % 3 == 0)
        d = 27 - f * 4
        for q in range(4):
            a = q * math.pi / 2 + math.pi / 4
            # chevron: ujung menunjuk ke tengah, dua sayap ke luar
            tx, ty = 31.5 + math.cos(a) * d, 31.5 + math.sin(a) * d
            for s in (-1, 1):
                wa = a + s * 0.7
                for j in range(5):
                    g.px(tx + math.cos(wa) * j, ty + math.sin(wa) * j, outer)
                    g.px(tx + math.cos(wa) * j + math.cos(a), ty + math.sin(wa) * j + math.sin(a), "o")
        g.line(28, 28, 35, 35, outer)
        g.line(28, 35, 35, 28, outer)
        frames.append(g)
    write("star_mark", frames, fps=7, loop=False)


def meteor():
    frames = []
    for f in range(2):
        g = Grid(12, 12)
        g.disc(5.5, 5.5, 5, "r")
        g.disc(5.5, 5.5, 4, "o")
        g.disc(5.5, 5.5, 3, "d")
        g.px(4, 5, "e"); g.px(6, 4, "y" if f else "e"); g.px(5, 7, "e"); g.px(7, 6, "k")
        g.px(8, 8, "w"); g.px(9, 9, "y")  # sisi depan (arah jatuh) paling panas
        if f:
            g.px(2, 3, "y"); g.px(9, 2, "o")
        frames.append(g)
    write("meteor", frames, fps=12)


def crater():
    # f0: dengan genangan lahar, f1: sudah padam. Sisa di lantai (order 1).
    frames = []
    for f in range(2):
        g = Grid(30, 24)
        for y in range(24):
            for x in range(30):
                e = ((x - 14.5) / 13.5) ** 2 + ((y - 11.5) / 10.5) ** 2
                if e <= 1:
                    g.c[y][x] = "g" if e > 0.82 else "G" if e > 0.66 else "x"
        for a in range(7):  # retakan
            ang = a * math.tau / 7 + 0.3
            for j in range(4, 13):
                g.px(14.5 + math.cos(ang) * j, 11.5 + math.sin(ang) * j * 0.75, "S")
        if f == 0:
            for y in range(24):
                for x in range(30):
                    e = ((x - 14.5) / 6.5) ** 2 + ((y - 11.5) / 4.5) ** 2
                    if e <= 1:
                        g.c[y][x] = "y" if e < 0.25 else "o" if e < 0.6 else "R"
            g.px(13, 11, "w")
        frames.append(g)
    write("crater", frames, fps=1, loop=False)


def star_shock():
    g = Grid(72, 72)
    g.ring(35.5, 35.5, 34, "W", step=0.02, skip=lambda i: i % 9 == 8)
    g.ring(35.5, 35.5, 33, "y", step=0.025)
    write("star_shock", [g], fps=1, loop=False)


def star_shadow():
    g = Grid(24, 14)
    for y in range(14):
        for x in range(24):
            if ((x - 11.5) / 11.5) ** 2 + ((y - 6.5) / 6.5) ** 2 <= 1:
                g.c[y][x] = "x"
    write("star_shadow", [g], fps=1, loop=False)


# ---------- Task 4: Cakram Bara ----------
def _disc(g, cx, cy, rot, blade_len=5.5):
    for i in range(3):  # tiga mata pisau melengkung
        a = rot + i * math.tau / 3
        for j in range(4, int(blade_len * 3) + 1):
            r = j / 3
            bend = (r - 2) * 0.25
            if r < blade_len - 1:  # badan pisau lebih tebal di pangkal
                w = 0.5 / max(r, 1)
                g.px(cx + math.cos(a + bend - w) * r, cy + math.sin(a + bend - w) * r, "o")
                g.px(cx + math.cos(a + bend + w) * r, cy + math.sin(a + bend + w) * r, "o")
            ch = "w" if r >= blade_len - 1.5 else "y"
            g.px(cx + math.cos(a + bend) * r, cy + math.sin(a + bend) * r, ch)
    g.disc(cx, cy, 3.2, "k")
    g.disc(cx, cy, 2.4, "e")
    g.disc(cx, cy, 1.3, "y")
    g.px(cx, cy, "W")


def skill_disc():
    g = Grid(16, 16)
    _disc(g, 7.5, 7.5, 0.4, 7)
    write("skill_disc", [g])


def cinder_disc():
    frames = []
    for f in range(4):
        g = Grid(13, 13)
        _disc(g, 6, 6, f * (math.tau / 3) / 4)
        frames.append(g)
    write("cinder_disc", frames, fps=24)


# ---------- Task 5: Busur Arang ----------
def ember_bow():
    # Menghadap kanan: busur bara melengkung, tali ditarik ke kiri, panah api memanjang dan makin terang per tahap.
    frames = []
    for stage in range(3):
        g = Grid(20, 16)
        cx, cy = 12, 7.5
        pull = 2 + stage * 2
        nock = (cx - 3 - pull, cy)
        g.line(cx - 3, cy - 7, nock[0], nock[1], "h")
        g.line(cx - 3, cy + 7, nock[0], nock[1], "h")
        for i in range(-7, 8):
            bend = (i * i) / 49 * 3
            x = cx - bend
            outer = "R" if abs(i) <= 1 else "e" if abs(i) <= 4 else "o"
            inner = "o" if abs(i) <= 1 else "y" if abs(i) <= 5 else "w"
            g.px(x + 1, cy + i, outer)
            g.px(x, cy + i, inner)
        g.px(cx + 1, cy, "k")  # pegangan
        length = 9 + stage * 2
        shaft = ["R", "o", "y"][stage]
        for j in range(length):
            g.px(nock[0] + j, cy, "k" if j < 2 else shaft)
        tip = nock[0] + length
        g.px(tip, cy, "w"); g.px(tip - 1, cy - 1, "w"); g.px(tip - 1, cy + 1, "w")
        if stage == 2:
            g.px(tip + 1, cy, "W")
        frames.append(g)
    write("ember_bow", frames, fps=1, loop=False)


def charge_pips():
    frames = []
    for n in range(5):
        g = Grid(13, 4)
        for p in range(3):
            x0 = p * 4
            for y in range(4):
                for x in range(x0, x0 + 5):
                    if g.c[y][x] == ".":
                        g.c[y][x] = "m"
            fill = "W" if n == 4 else ("o" if p < n else "d")
            for y in (1, 2):
                for x in range(x0 + 1, x0 + 4):
                    g.c[y][x] = fill
        frames.append(g)
    write("charge_pips", frames, fps=1, loop=False)


def arrow_stuck():
    write("arrow_stuck", [["..........", "kddddddRow", ".........."]], fps=1, loop=False)


# ---------- Task 6: Sabit Bara ----------
def scythe_sweep():
    # Sapuan -100° -> +100° relatif arah bidik (kanan), radius 28 px (~1,8 tile), 5 frame ease-out.
    # Lapisan: tepi depan putih, inti kuning, tepi luar merah tua, ekor menipis.
    frames = []
    a0, a1, r = math.radians(-100), math.radians(100), 28
    for f in range(5):
        k = (f + 1) / 5
        lead = a0 + (a1 - a0) * (1 - (1 - k) ** 3)
        tail = max(a0, lead - math.radians(97))
        g = Grid(64, 64)
        cx = cy = 31.5
        a = tail
        while a <= lead + 1e-6:
            u = (a - tail) / max(1e-6, lead - tail)
            layers = [(r + 3, "k", u > 0.3), (r + 2, "R", u > 0.2), (r + 1, "r", True), (r, "o", True),
                      (r - 1, "y", u > 0.15), (r - 2, "W" if u > 0.75 else "w", u > 0.4), (r - 4, "o", u > 0.6)]
            for rr, ch, on in layers:
                if on:
                    g.px(cx + math.cos(a) * rr, cy - math.sin(a) * rr, ch)
            a += 0.012
        for rr in range(r - 6, r + 4):  # tepi depan
            g.px(cx + math.cos(lead) * rr, cy - math.sin(lead) * rr, "W")
        frames.append(g)
    write("scythe_sweep", frames, fps=38, loop=False)


def slash_x():
    frames = []
    for f in range(3):
        g = Grid(15, 15)
        L = 7 - f * 2
        for i in range(-L, L + 1):
            g.px(7 + i + 1, 7 + i, "o"); g.px(7 + i + 1, 7 - i, "o")
            g.px(7 + i, 7 + i, "W"); g.px(7 + i, 7 - i, "W")
        frames.append(g)
    write("slash_x", frames, fps=16, loop=False)


def ice_tink():
    frames = []
    for f in range(2):
        g = Grid(11, 11)
        L = 5 - f * 2
        for i in range(-L, L + 1):
            ch = "W" if abs(i) < 2 else "I" if abs(i) < 4 else "i"
            g.px(5 + i, 5, ch); g.px(5, 5 + i, ch)
        g.px(4, 4, "i"); g.px(6, 6, "i"); g.px(4, 6, "i"); g.px(6, 4, "i")
        frames.append(g)
    write("ice_tink", frames, fps=10, loop=False)


# ---------- Task 7: Kobaran ----------
BLAZE_R = 40  # radius Kobaran 2,5 tile = 40 px; kanvas 96


def blaze_tongues():
    # Cincin 52 lidah api menghadap keluar (pangkal putih-kuning, ujung merah), 3 frame berkedip.
    frames = []
    for f in range(3):
        g = Grid(96, 96)
        c = 47.5
        for i in range(52):
            a = i / 52 * math.tau
            length = 3 + ((i * 37 + f * 11) % 5)
            for j in range(length + 1):
                rr = BLAZE_R - 2 + j
                ch = "w" if j == 0 else "y" if j < 2 else "o" if j < 4 else "r" if j < 5 else "R"
                g.px(c + math.cos(a) * rr, c - math.sin(a) * rr, ch)
        g.ring(c, c, BLAZE_R - 3, "o", step=0.02, skip=lambda i: i % 3 == 0)
        frames.append(g)
    write("blaze_tongues", frames, fps=24)


def blaze_shock():
    g = Grid(96, 96)
    g.ring(47.5, 47.5, BLAZE_R + 3, "W", step=0.012, skip=lambda i: i % 5 == 4)
    write("blaze_shock", [g], fps=1, loop=False)


def blaze_scorch():
    g = Grid(96, 96)
    for y in range(96):
        for x in range(96):
            d = math.hypot(x - 47.5, y - 47.5)
            if abs(d - BLAZE_R) <= 2.5:
                g.c[y][x] = "x" if abs(d - BLAZE_R) <= 1.5 else "S"
    write("blaze_scorch", [g], fps=1, loop=False)


# ---------- Task 10: Naga Timur ----------
_HEAD_OPEN = [
    "...hh.......",
    "....eh......",
    "..kkkkkk....",
    ".kooyyookkk.",
    "koowWoooooook"[:12],
    "kooyyyoooook",
    ".kooRRww.w..",
    "..kkRoooook.",
    "....kkkkk...",
]
_HEAD_SHUT = _HEAD_OPEN[:6] + [".kooRRwwwwk.", "..kkRoooook.", "....kkkkk..."]


def dragon_head():
    # Menghadap kanan: tanduk ke belakang, mata putih panas, rahang terbuka bergigi (frame 0) / tertutup (frame 1).
    write("dragon_head", [_HEAD_OPEN, _HEAD_SHUT], fps=6)


def dragon_seg():
    # 4 ukuran ruas (radius 3 / 2,5 / 2 / 1,5), kuning dekat kepala -> merah tua di ekor, perut terang di bawah.
    frames = []
    for r, body, belly in ((3, "e", "y"), (2.5, "o", "y"), (2, "r", "o"), (1.5, "R", "r")):
        g = Grid(7, 7)
        g.disc(3, 3, r + 1, "k")
        g.disc(3, 3, r, body)
        g.px(3, 3 + max(1, int(r)) - 1, belly)
        g.px(3, 3 - max(1, int(r)) + 1, "R" if body != "R" else "k")  # sisik gelap di punggung
        if r >= 2:  # duri api di punggung (atas sprite = sisi kiri arah gerak)
            g.px(3, 0, "y")
            g.px(2, 1, "o")
        frames.append(g)
    write("dragon_seg", frames, fps=1, loop=False)


def dragon_leg():
    write("dragon_leg", [
        ["..y..", "..y..", ".yoy.", "w.y.w", "..w.."],
        ["..y..", ".y...", ".yoy.", "w.y..", "...ww"],
    ], fps=8)


def dragon_tail():
    # Jumbai api tiga cabang menghadap kiri (ekor), berkedip.
    frames = []
    for f in range(3):
        g = Grid(8, 7)
        for k, dy in enumerate((-2, 0, 2)):
            L = 4 + ((k + f) % 3)
            for j in range(L):
                ch = "y" if j < 1 else "o" if j < 3 else "r"
                g.px(7 - j, 3 + dy * j / max(1, L - 1), ch)
        frames.append(g)
    write("dragon_tail", frames, fps=10)


def target_mark():
    frames = []
    for f in range(2):
        g = Grid(18, 20)
        o = f  # berdenyut keluar
        for cx, cy, sx, sy in ((o, o, 1, 1), (17 - o, o, -1, 1), (o, 19 - o, 1, -1), (17 - o, 19 - o, -1, -1)):
            for j in range(3):
                g.px(cx + sx * j, cy, "y")
                g.px(cx, cy + sy * j, "y")
        frames.append(g)
    write("target_mark", frames, fps=8)


def skill_dragon():
    g = Grid(16, 16)
    pts = [(3 + i, 11 - 3 * math.sin(i / 2.2)) for i in range(9)]
    for i, (x, y) in enumerate(reversed(pts)):
        g.disc(x, y, 1.6 if i > 4 else 2, "k")
    for i, (x, y) in enumerate(reversed(pts)):
        g.disc(x, y, 0.9 if i > 4 else 1.3, "R" if i < 3 else "o" if i < 6 else "y")
    g.px(12, 5, "W"); g.px(13, 6, "w"); g.px(11, 3, "h"); g.px(10, 2, "h")
    write("skill_dragon", [g])


ASSETS = {f.__name__: f for f in [dragon_head, dragon_seg, dragon_leg, dragon_tail, target_mark, skill_dragon,
                                   blaze_tongues, blaze_shock, blaze_scorch,
                                   burn_icon, ember_patch, hand_glow,
                                   skill_star, star_mark, meteor, crater, star_shock, star_shadow,
                                   skill_disc, cinder_disc,
                                   ember_bow, charge_pips, arrow_stuck,
                                   scythe_sweep, slash_x, ice_tink]}

if __name__ == "__main__":
    names = sys.argv[1:] or list(ASSETS)
    for n in names:
        ASSETS[n]()
