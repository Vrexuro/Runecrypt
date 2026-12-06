"""Sprite efek serangan mini boss (spike kemeriahan 3 Des 2026): putih/abu supaya bisa diwarnai di engine.

    python ArtSource/scripts/make_fx_miniboss.py Assets/Runecrypt/Art/Bosses

Pillow saja. Gaya pixel art: tepi keras, falloff bertingkat (tanpa anti-alias), PPU 16 lewat PixelArtImporter.
"""
import math
import random
import sys
from pathlib import Path

from PIL import Image

OUT = Path(sys.argv[1] if len(sys.argv) > 1 else "Assets/Runecrypt/Art/Bosses")
rng = random.Random(7)
WHITE = (255, 255, 255)
BONE = (232, 222, 200)
ASH = (150, 140, 130)


def canvas(n):
    return Image.new("RGBA", (n, n), (0, 0, 0, 0))


def put(im, x, y, rgb, a=255):
    if 0 <= x < im.width and 0 <= y < im.height:
        im.putpixel((int(x), int(y)), (*rgb, a))


def glow():
    """Cahaya lembut bertingkat 16x16 (inti terang, 4 cincin alpha)."""
    im = canvas(16)
    for y in range(16):
        for x in range(16):
            d = math.hypot(x - 7.5, y - 7.5) / 8
            if d < 1:
                put(im, x, y, WHITE, [255, 170, 95, 40][min(3, int(d * 4))])
    return [im]


def ring(n, r, width, rgb=WHITE, a=255, ticks=0):
    im = canvas(n)
    c = (n - 1) / 2
    for y in range(n):
        for x in range(n):
            d = math.hypot(x - c, y - c)
            if r - width <= d <= r:
                put(im, x, y, rgb, a)
    for k in range(ticks):  # guratan rune di luar cincin
        ang = 2 * math.pi * k / ticks
        for s in range(3):
            put(im, c + math.cos(ang) * (r + 2 + s), c + math.sin(ang) * (r + 2 + s), rgb, a)
    return im


def rune_ring():
    im = ring(48, 21, 1.2, ticks=12)
    inner = ring(48, 14, 1.0)
    im.alpha_composite(inner)
    for k in range(6):  # segitiga kecil di antara cincin
        ang = 2 * math.pi * k / 6
        cx, cy = 23.5 + math.cos(ang) * 17.5, 23.5 + math.sin(ang) * 17.5
        for dx, dy in ((0, 0), (1, 0), (0, 1), (-1, 0), (0, -1)):
            put(im, cx + dx, cy + dy, WHITE)
    return [im]


def shockwave():
    return [ring(48, r, w, a=a) for r, w, a in ((8, 3, 255), (14, 2.5, 230), (19, 2, 170), (23, 1.5, 100))]


def puff(n, frames, rgb, count):
    """Kepulan bertingkat: gumpal piksel menyebar dan memudar."""
    out = []
    blobs = [(rng.uniform(0, 2 * math.pi), rng.uniform(0.3, 1.0)) for _ in range(count)]
    c = (n - 1) / 2
    for f in range(frames):
        im = canvas(n)
        spread = (f + 1) / frames
        size = max(1, int(3 - f * 0.7))
        alpha = int(255 * (1 - f / (frames + 0.5)))
        for ang, sp in blobs:
            bx, by = c + math.cos(ang) * sp * spread * c, c + math.sin(ang) * sp * spread * c
            for dx in range(size):
                for dy in range(size):
                    put(im, bx + dx - size // 2, by + dy - size // 2, rgb, alpha)
        out.append(im)
    return out


def spark():
    out = []
    for f, length in enumerate((2, 3, 2)):
        im = canvas(8)
        for k in range(6):
            ang = 2 * math.pi * k / 6 + f * 0.3
            for s in range(f, f + length):
                put(im, 3.5 + math.cos(ang) * s, 3.5 + math.sin(ang) * s, WHITE, 255 - f * 70)
        out.append(im)
    return out


def debris():
    """Retakan lantai dan serpih tulang yang tertinggal sebentar setelah benturan."""
    im = canvas(32)
    for k in range(5):  # retakan bercabang dari pusat
        ang = 2 * math.pi * k / 5 + rng.uniform(-0.3, 0.3)
        x, y = 15.5, 15.5
        for _ in range(rng.randint(8, 13)):
            ang += rng.uniform(-0.4, 0.4)
            x, y = x + math.cos(ang), y + math.sin(ang)
            put(im, x, y, (40, 32, 30), 220)
    for _ in range(14):
        x, y = rng.uniform(3, 28), rng.uniform(3, 28)
        put(im, x, y, BONE)
        put(im, x + 1, y, ASH)
    return [im]


SETS = {"fx_glow": glow(), "fx_rune_ring": rune_ring(), "fx_shockwave": shockwave(),
        "fx_bone_burst": puff(16, 4, BONE, 10), "fx_dust": puff(32, 4, ASH, 18), "fx_spark": spark(),
        "fx_debris": debris()}

if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for name, frames in SETS.items():
        for i, im in enumerate(frames):
            im.save(OUT / f"{name}_{i}.png")
    print(", ".join(f"{k}×{len(v)}" for k, v in SETS.items()))
