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


ASSETS = {f.__name__: f for f in [burn_icon, ember_patch, hand_glow]}

if __name__ == "__main__":
    names = sys.argv[1:] or list(ASSETS)
    for n in names:
        ASSETS[n]()
