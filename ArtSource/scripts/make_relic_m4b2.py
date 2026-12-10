"""Sprite relic M4b-2a: petak api jejak dash (Sayap Jelaga) dan tengkorak yang mengorbit (Tengkorak Pijar).
Pemakaian: python make_relic_m4b2.py <folder_output>   (misalnya Assets/Runecrypt/Art/Juice)
Palet sama dengan make_juice_sprites.py: bara jingga/kuning, tulang, abu."""
import os
import random
import sys
from PIL import Image

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)

EMBER, EMBER_HOT, CORE = (255, 138, 61), (255, 204, 102), (255, 240, 200)
EMBER_DEEP = (190, 70, 40)
BONE, BONE_SHADOW = (217, 209, 189), (150, 140, 120)
ASH_DARK = (52, 48, 56)


def save(im, name):
    im.save(os.path.join(OUT, name + ".png"))
    return name


made = []

# Petak api 16x16, 4 frame: lidah api rendah di atas bara hangus. Puncak lidah bergeser tiap frame.
rng = random.Random(1302)
for f in range(4):
    im = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    # bara hangus di dasar (elips 12x3)
    for x in range(2, 14):
        for y in range(12, 15):
            dx, dy = (x - 7.5) / 6.0, (y - 13) / 1.6
            if dx * dx + dy * dy <= 1.0:
                im.putpixel((x, y), (EMBER_DEEP if rng.random() < 0.55 else ASH_DARK) + (255,))
    # tiga lidah api, tinggi berubah per frame
    for i, base_x in enumerate((4, 7, 10)):
        h = 4 + (f + i * 2) % 4 + (1 if i == 1 else 0)
        for k in range(h):
            y = 12 - k
            w = 2 if k < h - 2 else 1
            sway = 1 if (f + i + k) % 5 == 0 else 0
            for dx in range(w):
                x = base_x + dx + sway
                color = CORE if k < 1 else EMBER_HOT if k < h // 2 else EMBER
                im.putpixel((x, y), color + (255,))
    made.append(save(im, f"fire_patch_{f}"))

# Tengkorak pijar 12x12, 2 frame: tengkorak tulang dengan rongga mata menyala dan lidah api di ubun-ubun.
SKULL = [
    "....####....",
    "...######...",
    "..########..",
    "..#oo##oo#..",
    "..#oo##oo#..",
    "..########..",
    "...##..##...",
    "...######...",
    "....#.#.#...",
    "............",
    "............",
    "............",
]
for f in range(2):
    im = Image.new("RGBA", (12, 12), (0, 0, 0, 0))
    for y, row in enumerate(SKULL):
        for x, ch in enumerate(row):
            if ch == "#":
                shade = BONE_SHADOW if x >= 8 or y >= 6 else BONE
                im.putpixel((x, y + 2), shade + (255,))
            elif ch == "o":
                im.putpixel((x, y + 2), (CORE if f == 0 else EMBER_HOT) + (255,))
    # lidah api di atas kepala
    flame = [(5, 1), (6, 1), (6, 0)] if f == 0 else [(5, 1), (6, 1), (5, 0)]
    for (x, y) in flame:
        im.putpixel((x, y), EMBER + (255,))
    im.putpixel((5 + f, 2), EMBER_HOT + (255,))
    made.append(save(im, f"ember_skull_{f}"))

SIZES = {"fire_patch_": (16, 16), "ember_skull_": (12, 12)}
for n in made:
    key = next(k for k in SIZES if n.startswith(k))
    assert Image.open(os.path.join(OUT, n + ".png")).size == SIZES[key], n
assert sum(n.startswith("fire_patch_") for n in made) == 4
print("\n".join(made))
