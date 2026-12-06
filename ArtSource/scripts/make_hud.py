"""Sprite HUD M4a (spec M4a §6.7): hati penuh/setengah/kosong 16x16, bingkai slot skill 24x24, piksel putih.

Pemakaian: python ArtSource/scripts/make_hud.py   (output ke Assets/Runecrypt/Art/UI/)
Palet GDD §7.1: merah mata #E0474C, ungu #544280, gelap #1A1420, jingga api #FF8A3D, kuning #FFCC66.
"""
from pathlib import Path

from PIL import Image

OUT = Path(__file__).resolve().parents[2] / "Assets/Runecrypt/Art/UI"
OUT.mkdir(parents=True, exist_ok=True)

RED, PURPLE, DARK, ORANGE, YELLOW = "#E0474C", "#544280", "#1A1420", "#FF8A3D", "#FFCC66"

# Hati 16x16: '#' garis gelap, 'x' isi, 'o' kilau.
HEART = [
    "................",
    "................",
    "...###....###...",
    "..#xxx#..#xxx#..",
    ".#xoxxx##xxxxx#.",
    ".#xoxxxxxxxxxx#.",
    ".#xxxxxxxxxxxx#.",
    ".#xxxxxxxxxxxx#.",
    "..#xxxxxxxxxx#..",
    "...#xxxxxxxx#...",
    "....#xxxxxx#....",
    ".....#xxxx#.....",
    "......#xx#......",
    ".......##.......",
    "................",
    "................",
]


def heart(fill_left, fill_right):
    img = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    for y, row in enumerate(HEART):
        for x, ch in enumerate(row):
            if ch == "#":
                img.putpixel((x, y), Image.new("RGB", (1, 1), DARK).getpixel((0, 0)) + (255,))
            elif ch in "xo":
                filled = fill_left if x < 8 else fill_right
                color = (YELLOW if ch == "o" else RED) if filled else PURPLE
                img.putpixel((x, y), Image.new("RGB", (1, 1), color).getpixel((0, 0)) + (255,))
    return img


def frame():
    img = Image.new("RGBA", (24, 24), (0, 0, 0, 0))
    dark = Image.new("RGB", (1, 1), DARK).getpixel((0, 0)) + (200,)
    edge = Image.new("RGB", (1, 1), ORANGE).getpixel((0, 0)) + (255,)
    for y in range(24):
        for x in range(24):
            border = x in (0, 23) or y in (0, 23)
            inner = x in (1, 22) or y in (1, 22)
            if border or inner:
                img.putpixel((x, y), edge if border else dark)
            else:
                img.putpixel((x, y), dark)
    for x, y in ((0, 0), (23, 0), (0, 23), (23, 23)):  # sudut tumpul
        img.putpixel((x, y), (0, 0, 0, 0))
    return img


# Pickup hati 8x8 (spec Pickup §5.2): garis gelap, tepi jingga, inti putih hangat; bukan merah mata musuh.
# Frame 1 = denyut: tepi kuning dan kilau di kiri atas.
WARM = "#FFE296"
PICKUP = [
    "........",
    ".##.##..",
    "#oo#oo#.",
    "#owwwo#.",
    "#owwwo#.",
    ".#owo#..",
    "..#o#...",
    "...#....",
]


def pickup_heart(pulse):
    img = Image.new("RGBA", (8, 8), (0, 0, 0, 0))
    for y, row in enumerate(PICKUP):
        for x, ch in enumerate(row):
            color = {"#": DARK, "o": YELLOW if pulse else ORANGE, "w": WARM}.get(ch)
            if color:
                img.putpixel((x, y), Image.new("RGB", (1, 1), color).getpixel((0, 0)) + (255,))
    if pulse:
        img.putpixel((1, 2), (255, 255, 255, 255))  # kilau
    return img


pickup_heart(False).save(OUT / "pickup_heart_0.png")
pickup_heart(True).save(OUT / "pickup_heart_1.png")
heart(True, True).save(OUT / "hud_heart_full.png")
heart(True, False).save(OUT / "hud_heart_half.png")
heart(False, False).save(OUT / "hud_heart_empty.png")
frame().save(OUT / "hud_slot_frame.png")
Image.new("RGBA", (4, 4), (255, 255, 255, 255)).save(OUT / "hud_pixel.png")
assert all((OUT / f).exists() for f in ("hud_heart_full.png", "hud_slot_frame.png", "hud_pixel.png"))
print("HUD sprites ->", OUT)
