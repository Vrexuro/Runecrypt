"""Properti akhir run (spec M5b §5–§7, §12).
Pemakaian: python make_m5b_props.py <folder_output>   (Assets/Runecrypt/Art/Finale)
Keluaran: boss_chest_closed/open (16x16), curse_dim (8x8 ikon HUD), sealed_gate_0..1 (32x32, rune api berdenyut),
furnace_off, furnace_on_0..1 (24x24), door_gold (16x16 bingkai pintu ruang harta), door_veil_0..1 (16x16 tirai pintu boss)."""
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
STONE, STONE_DARK, STONE_LIGHT = (58, 54, 66), (36, 32, 42), (88, 82, 98)
RUNE, RUNE_HOT = (255, 120, 40), (255, 226, 150)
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


def chest(opened):
    im = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    px = im.load()
    rect(px, 2, 8, 13, 14, WOOD + (255,))                       # badan
    rect(px, 2, 13, 13, 14, WOOD_DARK + (255,))
    for x in (2, 13):
        rect(px, x, 8, x, 14, IRON + (255,))
    rect(px, 2, 10, 13, 10, GOLD + (255,))                      # sabuk emas
    if opened:
        rect(px, 3, 6, 12, 7, (20, 12, 10, 255))                # rongga gelap
        rect(px, 2, 2, 13, 5, WOOD_DARK + (255,))               # tutup terangkat
        rect(px, 2, 2, 13, 2, GOLD + (255,))
    else:
        rect(px, 2, 4, 13, 7, WOOD_LIGHT + (255,))              # tutup membulat
        rect(px, 3, 3, 12, 3, WOOD_LIGHT + (255,))
        rect(px, 2, 7, 13, 7, GOLD + (255,))
        rect(px, 7, 7, 8, 11, GOLD_LIGHT + (255,))              # gembok segel
        px[7, 9] = px[8, 9] = RUNE + (255,)
    outline(im)
    return im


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


def gate(frame):
    im = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    px = im.load()
    for y in range(2, 32):                                        # lengkung batu
        for x in range(4, 28):
            cx = x - 15.5
            if y < 10 and math.hypot(cx, (y - 10) * 1.2) > 12:
                continue
            inner = abs(cx) < 7 and y > 8
            px[x, y] = ((14, 8, 10) if inner else (STONE_LIGHT if (x + y) % 7 == 0 else STONE)) + (255,)
    pulse = RUNE_HOT if frame else RUNE
    for y in range(9, 31, 4):                                     # rune api di kedua tiang
        for x in (5, 25):
            px[x, y] = pulse + (255,)
            px[x + 1, y + 1] = RUNE + (255,)
    for x in range(11, 21, 3):                                    # rune di lengkung
        px[x, 5] = pulse + (255,)
    for y in range(12, 31):                                       # cahaya tipis dari celah
        px[15, y] = px[16, y] = ((70, 26, 12) if frame else (54, 20, 10)) + (255,)
    outline(im)
    return im


def furnace(lit, frame=0):
    im = Image.new("RGBA", (24, 24), (0, 0, 0, 0))
    px = im.load()
    rect(px, 3, 8, 20, 22, STONE + (255,))                        # badan tungku
    rect(px, 3, 21, 20, 22, STONE_DARK + (255,))
    rect(px, 2, 6, 21, 8, STONE_LIGHT + (255,))                   # bibir
    rect(px, 8, 12, 15, 19, (12, 8, 10, 255))                     # mulut tungku
    if lit:
        for y in range(12, 20):
            for x in range(8, 16):
                k = (y - 12) / 7.0
                flick = math.sin(x * 1.7 + frame * 2.1 + y) * 0.5 + 0.5
                if k + flick * 0.4 > 0.45:
                    px[x, y] = (EMBER_HOT if k > 0.7 else EMBER) + (255,)
        for x in range(6, 18, 3):                                 # lidah api di atas bibir
            h = 3 + ((x + frame) % 3)
            for y in range(6 - h, 6):
                px[x, y] = (EMBER if y > 6 - h + 1 else EMBER_HOT) + (255,)
    else:
        rect(px, 9, 18, 14, 19, (60, 56, 60, 255))                # abu
    outline(im)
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


save(chest(False), "boss_chest_closed")
save(chest(True), "boss_chest_open")
save(curse_icon(), "curse_dim")
for f in range(2):
    save(gate(f), f"sealed_gate_{f}")
    save(furnace(True, f), f"furnace_on_{f}")
    save(door_veil(f), f"door_veil_{f}")
save(furnace(False), "furnace_off")
save(door_gold(), "door_gold")
print("ok")
