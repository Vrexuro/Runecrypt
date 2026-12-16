"""Properti akhir run (spec M5b §5–§7, §12).
Pemakaian: python make_m5b_props.py <folder_output>   (Assets/Runecrypt/Art/Finale)
Keluaran: curse_dim (8x8 ikon HUD),
door_gold (16x16 bingkai pintu ruang harta), door_veil_0..1 (16x16 tirai pintu boss)."""
import math
import os
import sys
from PIL import Image

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)

OUTLINE = (10, 8, 14)
WOOD, WOOD_DARK, WOOD_LIGHT = (70, 44, 34), (46, 28, 24), (98, 64, 46)
IRON, IRON_LIGHT = (62, 58, 72), (120, 112, 136)
GOLD, GOLD_LIGHT = (196, 150, 56), (255, 214, 110)
EMBER, EMBER_HOT = (255, 96, 32), (255, 200, 90)
CURSE, CURSE_LIGHT = (110, 70, 170), (190, 150, 240)
VEIL, VEIL_LIGHT = (24, 18, 32), (60, 50, 76)
EYE = (255, 58, 46)


def save(im, name):
    im.save(os.path.join(OUT, name + ".png"))


def rect(px, x0, y0, x1, y1, c):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            px[x, y] = c


def outline(im):
    px = im.load()
    w, h = im.size
    src = im.copy().load()
    for y in range(h):
        for x in range(w):
            if src[x, y][3] == 0 and any(0 <= x + dx < w and 0 <= y + dy < h and src[x + dx, y + dy][3] > 0
                                         for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                px[x, y] = OUTLINE + (255,)


def curse_icon():
    im = Image.new("RGBA", (8, 8), (0, 0, 0, 0))
    px = im.load()
    for y in range(8):
        for x in range(8):
            d = math.hypot(x - 3.5, y - 3.5)
            if d < 3.6:
                px[x, y] = (CURSE if d > 1.6 else CURSE_LIGHT) + (255,)
    for i in range(2, 6):                                         # garis miring: cahaya dipotong
        px[i, 7 - i] = OUTLINE + (255,)
    return im


def door_gold():
    im = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    px = im.load()
    for y in range(16):
        for x in range(16):
            edge = x < 2 or x > 13 or y < 2
            if edge:
                px[x, y] = (GOLD_LIGHT if (x + y) % 3 == 0 else GOLD) + (255,)  # sisik emas
    return im


def door_veil(frame):
    im = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    px = im.load()
    for y in range(16):
        for x in range(16):
            wave = math.sin(y * 0.6 + x * 0.9 + frame * 1.5)
            px[x, y] = (VEIL_LIGHT if wave > 0.6 else VEIL) + (255,)
    px[5, 6] = px[6, 6] = EYE + (255,)
    px[9, 6] = px[10, 6] = EYE + (255,)
    return im


save(curse_icon(), "curse_dim")
for f in range(2):
    save(door_veil(f), f"door_veil_{f}")
save(door_gold(), "door_gold")
print("ok")
