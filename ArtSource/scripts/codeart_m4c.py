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
from codeart_m4c_refine import BIG_SKULL, PAL, SKULL, blob, stamp  # noqa: E402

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


def main():
    write("ossuarium_idle", [ossuarium(0), ossuarium(0, dy=1)])
    write("ossuarium_cracked", [ossuarium(1), ossuarium(1, dy=1)])
    write("ossuarium_core", [ossuarium(2), ossuarium(2, dy=1)])
    write("ossuarium_daze", [ossuarium(1, dazed=True)])
    base = ossuarium(2)
    write("ossuarium_death", [squash(base, k) for k in (0.75, 0.5, 0.28)], fps=8, loop=False)
    eyes_only("ossuarium_eyes", [eyes(), eyes(dy=1)])
    write("bone_shard", [bone_shard()])


if __name__ == "__main__":
    main()
