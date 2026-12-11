"""Latar layar judul (spec M5a §5): dinding makam gelap 480x270 dengan lengkung pintu, dua pilar, dan tulang di lantai.
Pemakaian: python make_title.py <folder_output>   (Assets/Runecrypt/Art/UI)
Logo RUNECRYPT memakai font piksel Batu di engine (bukan sprite), supaya sama dengan HUD."""
import os
import random
import sys
from PIL import Image

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
W, H = 480, 270
STONE = [(40, 34, 48), (46, 40, 56), (36, 30, 44), (52, 46, 62)]
MORTAR, VOID, FLOOR, FLOOR_DARK = (22, 18, 28), (8, 6, 12), (30, 26, 36), (20, 17, 26)
PILLAR, PILLAR_RIM, BONE = (58, 52, 70), (84, 76, 100), (150, 140, 120)

rng = random.Random(2701)
im = Image.new("RGBA", (W, H), MORTAR + (255,))
px = im.load()
floor_y = 205

# bata dinding: 16x8, baris berselang
for row in range(0, floor_y // 8 + 1):
    off = 8 if row % 2 else 0
    for col in range(-1, W // 16 + 1):
        c = rng.choice(STONE)
        x0, y0 = col * 16 + off, row * 8
        for y in range(y0, min(y0 + 7, floor_y)):
            for x in range(max(x0, 0), min(x0 + 15, W)):
                shade = c if (x - x0) > 0 and (y - y0) > 0 else tuple(v + 8 for v in c)  # tepi atas-kiri sedikit terang
                if rng.random() < 0.04:
                    shade = tuple(max(0, v - 10) for v in c)  # retak/noda
                px[x, y] = shade + (255,)

# lantai: ubin besar lebih gelap
for y in range(floor_y, H):
    for x in range(W):
        px[x, y] = (FLOOR if ((x // 24) + (y // 12)) % 2 else FLOOR_DARK) + (255,)

# lengkung pintu gelap di tengah
cx, top, half = W // 2, 70, 46
for y in range(top, floor_y):
    for x in range(cx - half, cx + half):
        dx = (x + 0.5 - cx) / half
        arch_top = top + (1 - (1 - dx * dx) ** 0.5) * 40 if abs(dx) < 1 else floor_y
        if y >= arch_top:
            edge = abs(dx) > 0.93 or y < arch_top + 2
            px[x, y] = (PILLAR_RIM if edge else VOID) + (255,)

# dua pilar
for pxl in (120, 344):
    for y in range(40, floor_y):
        for x in range(pxl, pxl + 16):
            rim = x in (pxl, pxl + 15)
            band = (y - 40) % 32 < 2
            px[x, y] = (PILLAR_RIM if rim or band else PILLAR) + (255,)

# tulang dan tengkorak kecil di lantai
for _ in range(18):
    x, y = rng.randrange(20, W - 20), rng.randrange(floor_y + 6, H - 6)
    if abs(x - cx) < 60:
        continue
    for dx in range(-3, 4):
        px[x + dx, y] = BONE + (255,)
    px[x - 4, y - 1] = px[x - 4, y + 1] = px[x + 4, y - 1] = px[x + 4, y + 1] = BONE + (255,)

im.save(os.path.join(OUT, "title_bg.png"))
print("title_bg.png ->", OUT)
