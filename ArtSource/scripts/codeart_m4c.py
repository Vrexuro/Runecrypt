"""Sprite final M4c (Docs/plans/2026-12-03-m4c-mini-boss.md Task 8–9): tulis ArtSource/codeart/<nama>.pixelspec.json.

Ossuarium Hidup dari konsep halus O1 (codeart_m4c_refine.py): 48x48, tiga lapisan (utuh, retak, inti terbuka),
pusing, runtuh, mata terpisah (unlit), dan serpih tulang. Lalu jalankan export_codeart.py (codeart2d, gratis, lokal).

    python ArtSource/scripts/codeart_m4c.py
"""
import json
import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from codeart_m3s2 import Grid  # noqa: E402
from codeart_m4c_refine import BIG_SKULL, LANTERN, SKULL, blob, stamp  # noqa: E402
from codeart_m4c_refine import PAL as BASE_PAL  # noqa: E402

# + biru gelap Nyala Dingin
PAL = dict(BASE_PAL, c="#22305A", C="#4A6AB0", j="#9FC4FF")

OUT = Path(__file__).resolve().parents[1] / "codeart"
EYE = {(22, 12), (27, 12)}  # piksel mata merah di BIG_SKULL yang ditaruh di (20, 8)


def ossuarium(stage, dy=0, dazed=False):
    """stage 0 utuh, 1 retak (lapisan luar rontok), 2 inti terbuka (inti menyala)."""
    g = Grid(48, 48)
    discs = [(24, 27, 16), (15, 31, 10), (33, 31, 10), (24, 18, 10)]
    if stage == 0:
        discs += [(12, 23, 6), (36, 23, 6)]
    shrink = -1.0 * stage
    blob(g, discs, "N", shrink, 0, dy)
    blob(g, discs, "n", shrink - 2, -1, dy - 1)
    blob(g, discs, "b", shrink - 5, -2, dy - 3)
    for cx, cy, r, a0, a1 in [(13, 33, 7, 150, 260), (35, 33, 7, 280, 390), (24, 40, 6, 200, 340)][: 3 - stage]:
        for a in range(a0, a1, 6):
            x, y = cx + math.cos(math.radians(a)) * r, cy + dy + math.sin(math.radians(a)) * r
            g.px(x, y + 1, "N")
            g.px(x, y, "B")
    for (x0, y0, x1, y1) in [(9, 38, 4, 43), (39, 38, 44, 43)][: 2 - min(stage, 1)]:
        g.line(x0, y0 + dy, x1, y1 + dy, "b")
        g.line(x0, y0 - 1 + dy, x1, y1 - 1 + dy, "B")
        stamp(g, x1 - 1, y1 - 1 + dy, ["BB", "bn"])
    skulls = [(8, 24), (35, 24), (10, 33), (33, 34), (18, 38), (26, 38)]
    for x, y in skulls[2 * stage:] if stage < 2 else skulls[4:]:
        stamp(g, x, y + dy, SKULL)
    core_r = 4.6 + stage * 1.2
    g.disc(24, 29 + dy, core_r, "k")
    if stage < 2:
        g.disc(24, 29 + dy, 3.2, "r")
        g.disc(24, 29 + dy, 1.9, "E")
        g.px(24, 29 + dy, "o")
    else:  # inti terbuka: bara menyala (sumber cahaya aturan di prefab)
        g.disc(24, 29 + dy, 4.2, "o")
        g.disc(24, 29 + dy, 2.8, "y")
        g.disc(24, 29 + dy, 1.4, "w")
    cracks = [(20, 26, 17, 23), (28, 32, 31, 35), (27, 25, 30, 22)]
    if stage >= 1:
        cracks += [(18, 30, 13, 28), (30, 29, 36, 30), (24, 22, 24, 19), (22, 34, 19, 38)]
    for (x0, y0, x1, y1) in cracks:
        g.line(x0, y0 + dy, x1, y1 + dy, "k")
    stamp(g, 20, 8 + dy, BIG_SKULL)
    for (x, y) in EYE:  # mata digambar terpisah (unlit), di tubuh hanya rongga
        g.px(x, y + dy, "k")
    if dazed:  # tengkorak berputar: bintik terang mengitari kepala
        for a in range(0, 360, 72):
            g.px(24 + 9 * math.cos(math.radians(a)), 6 + dy + 2.5 * math.sin(math.radians(a)), "y")
    return g


def eyes(dy=0, dim=False):
    g = Grid(48, 48)
    for (x, y) in EYE:
        g.px(x, y + dy, "r" if dim else "E")
        if not dim:
            g.px(x, y - 1 + dy, "e")
    return g


def squash(src, k):
    """Tubuh runtuh: baris dipadatkan ke bawah (k = sisa tinggi), inti meredup."""
    rows = src.rows()
    h = len(rows)
    filled = [y for y, r in enumerate(rows) if r.strip(".")]
    top, bottom = filled[0], filled[-1]
    new_h = max(2, round((bottom - top + 1) * k))
    g = Grid(48, h)
    for j in range(new_h):
        sy = top + int(j / new_h * (bottom - top + 1))
        y = bottom - new_h + 1 + j
        g.c[y] = [{"o": "r", "y": "r", "w": "o"}.get(ch, ch) for ch in rows[sy]]
    return g


def bone_shard():
    g = Grid(8, 8)
    g.line(1, 5, 5, 2, "b")
    g.line(2, 5, 6, 2, "B")
    g.px(6, 1, "B"); g.px(1, 6, "n")
    return g


def write(name, frames, fps=6, loop=True):
    frames = [f.rows() for f in frames]
    h, w = len(frames[0]), len(frames[0][0])
    for f in frames:
        edge = [(x, y) for y, r in enumerate(f) for x, ch in enumerate(r) if ch != "." and (x in (0, w - 1) or y in (0, h - 1))]
        assert not edge, f"{name}: piksel di tepi kanvas {edge[:4]}"
    used = sorted({ch for f in frames for r in f for ch in r if ch != "."} | {"K"})
    n = len(frames)
    spec = {
        "schema": "codeart2d.pixelspec.v1",
        "name": name,
        "canvas": [w, h],
        "anchor_px": [w // 2, h // 2],
        "palette": {c: PAL[c] for c in used},
        "outline": {"mode": "solid", "color": "K"},
        "poses": {f"f{i}": f for i, f in enumerate(frames)},
        "layers": [{"name": "art", "z": 0, "origin": [0, 0], "rows": "f0"}],
        "frames": [{"name": f"f{i}", "layers": {"art": {"rows": f"f{i}", "dy": 0}}} for i in range(n)],
        "clips": {"loop": {"frames": [f"f{i}" for i in range(n)], "duration_ms": [round(1000 / fps)] * n, "loop": loop}},
    }
    (OUT / f"{name}.pixelspec.json").write_text(json.dumps(spec, indent=1), encoding="utf-8")
    print(f"[spec] {name}: {w}x{h}, {n} frame")


def eyes_only(name, frames):
    """Mata tanpa garis luar (overlay unlit di atas tubuh)."""
    write(name, frames)
    path = OUT / f"{name}.pixelspec.json"
    spec = json.loads(path.read_text(encoding="utf-8"))
    spec.pop("outline")
    spec["palette"].pop("K", None)
    path.write_text(json.dumps(spec, indent=1), encoding="utf-8")


# ---------- Pemungut Sumbu (konsep halus P1) ----------
P_EYE = {(18, 12), (22, 12)}
# Titik gantung lentera di kanvas (kiri atas sprite lentera 5x6); prefab menaruh anak lentera di sini.
LANTERN_AT = [(40, 11), (38, 24), (13, 28)]


def pemungut(lean=0, swing=False, eyes_px="k"):
    g = Grid(48, 48)
    cx = 19 + lean
    for y in range(15, 44):
        half = 4 + (y - 15) * 0.42
        x0, x1 = round(cx - half), round(cx + half)
        for x in range(x0, x1 + 1):
            u = (x - x0) / max(1, x1 - x0)
            g.px(x, y, "Q" if 0.15 < u < 0.3 else "P" if u < 0.6 else "D")
        g.px(x1, y, "U")
    for k in range(4):
        g.line(cx - 2 + k * 3, 22, cx - 6 + k * 4.5, 42, "D")
    for x in range(2, 40):
        if x % 4 in (0, 1):
            g.px(x, 43, ".")
    g.line(cx - 7, 26, cx + 7, 26, "m")
    g.disc(cx, 11, 6, "P")
    g.disc(cx - 1, 9, 3.5, "Q")
    g.px(cx - 1, 4, "P"); g.px(cx, 4, "P")
    g.disc(cx + 1, 12, 3.6, "k")
    for (x, y) in P_EYE:
        g.px(x + lean, y, eyes_px)
    for i in range(3):
        g.line(cx + 4, 19 + i, cx + 12, 21 + i, "D" if i == 2 else "P")
    stamp(g, 32, 19, ["Bb.", "BBb", ".bn"])
    for y in range(4, 45):
        g.px(35, y, "m"); g.px(34, y, "M")
    g.line(35, 3, 41, 3, "T"); g.line(42, 4, 42, 8, "T")
    for y in range(9, 11):
        g.px(42, y, "t")
    g.line(36, 22, 40, 22, "T")
    g.px(40, 23, "t")
    g.px(cx - 4 - lean, 27, "t")
    if swing:  # jejak sapuan galah
        for a in range(-50, 60, 4):
            r = 13
            g.px(34 + r * math.cos(math.radians(a)) * 0.6, 24 + r * math.sin(math.radians(a)), "B")
    return g


def pemungut_eyes():
    g = Grid(48, 48)
    for (x, y) in P_EYE:
        g.px(x, y, "E")
    g.px(18, 11, "e")
    return g


def lantern(flicker):
    g = Grid(8, 8)
    rows = [r.replace("o", "y") if flicker else r for r in LANTERN]
    stamp(g, 1, 1, rows)
    return g


def free_flame(f):
    g = Grid(8, 8)
    g.disc(4, 4.5, 1.9, "r")
    g.disc(4, 4.5, 1.2, "o")
    g.px(4, 4, "y"); g.px(4, 2, "o"); g.px(3 + f, 1 + f, "y" if f else "o")
    return g


def cold_flame(f):
    g = Grid(16, 16)
    r = 2.5 + f * 1.8
    g.disc(8, 8, r + 0.8, "c")
    g.disc(8, 8, r, "C")
    g.disc(8, 8, max(1.0, r - 2), "j")
    return g


def ring(size, r, ch, thick=1.2, a0=0, a1=360):
    g = Grid(size, size)
    c = size / 2 - 0.5
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            a = math.degrees(math.atan2(c - y, x - c))
            if r - thick <= d <= r and (a1 - a0 >= 360 or a0 <= a <= a1):
                g.px(x, y, ch)
    return g


def unoutlined(name, frames):
    eyes_only(name, frames)


def main_pemungut():
    write("pemungut_idle", [pemungut(), pemungut(lean=1)], fps=3)
    write("pemungut_swing", [pemungut(lean=-1), pemungut(lean=1, swing=True)], fps=8)
    base = pemungut()
    write("pemungut_death", [squash(base, k) for k in (0.7, 0.45, 0.25)], fps=8, loop=False)
    unoutlined("pemungut_eyes", [pemungut_eyes()])
    write("lantern", [lantern(0), lantern(1)], fps=5)
    write("free_flame", [free_flame(0), free_flame(1)], fps=5)
    write("cold_flame", [cold_flame(i) for i in range(3)], fps=10, loop=False)
    # Telegraph: busur ayunan 120° radius 1,8 tile (29 px) dan lingkaran Nyala Dingin radius 1,5 tile (24 px)
    unoutlined("swing_arc", [ring(64, 29, "w", 27, -60, 60)])  # irisan penuh, transparansi diatur renderer
    unoutlined("cold_mark", [ring(52, 24, "j", 1.5)])


def main():
    write("ossuarium_idle", [ossuarium(0), ossuarium(0, dy=1)])
    write("ossuarium_cracked", [ossuarium(1), ossuarium(1, dy=1)])
    write("ossuarium_core", [ossuarium(2), ossuarium(2, dy=1)])
    write("ossuarium_daze", [ossuarium(1, dazed=True)])
    base = ossuarium(2)
    write("ossuarium_death", [squash(base, k) for k in (0.75, 0.5, 0.28)], fps=8, loop=False)
    eyes_only("ossuarium_eyes", [eyes(), eyes(dy=1)])
    write("bone_shard", [bone_shard()])
    main_pemungut()


if __name__ == "__main__":
    main()
