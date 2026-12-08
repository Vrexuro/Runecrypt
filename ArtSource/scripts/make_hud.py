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


# Ikon Peta Lentera 5x5 (spec 2026-12-08 §5.3). Tengkorak dan bingkai segel putih, diwarnai lewat Image.color.
CHEST = ["01110", "11111", "10101", "11111", "11111"]
SKULL = ["01110", "11111", "10101", "01110", "01010"]
CROWN = ["10101", "10101", "11111", "11111", "01110"]


def icon(rows, color):
    img = Image.new("RGBA", (5, 5), (0, 0, 0, 0))
    rgb = Image.new("RGB", (1, 1), color).getpixel((0, 0))
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch == "1":
                img.putpixel((x, y), rgb + (255,))
    return img


def seal_frame(w, h):
    """Bingkai 1 px putus-putus selang-seling, putih."""
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    for x in range(w):
        for y in (0, h - 1):
            if (x + y) % 2 == 0:
                img.putpixel((x, y), (255, 255, 255, 255))
    for y in range(h):
        for x in (0, w - 1):
            if (x + y) % 2 == 0:
                img.putpixel((x, y), (255, 255, 255, 255))
    return img


def map_frame():
    """Bingkai 9-slice 3x3: tepi putih 1 px, tengah kosong (peta tanpa latar, spec 2026-12-09)."""
    img = Image.new("RGBA", (3, 3), (255, 255, 255, 255))
    img.putpixel((1, 1), (0, 0, 0, 0))
    return img


map_frame().save(OUT / "hud_map_frame.png")
icon(CHEST, YELLOW).save(OUT / "hud_map_chest.png")
icon(SKULL, "#FFFFFF").save(OUT / "hud_map_skull.png")
icon(CROWN, "#D9D1BD").save(OUT / "hud_map_crown.png")
seal_frame(12, 7).save(OUT / "hud_map_seal_s.png")
seal_frame(24, 15).save(OUT / "hud_map_seal_l.png")
pickup_heart(False).save(OUT / "pickup_heart_0.png")
pickup_heart(True).save(OUT / "pickup_heart_1.png")
heart(True, True).save(OUT / "hud_heart_full.png")
heart(True, False).save(OUT / "hud_heart_half.png")
heart(False, False).save(OUT / "hud_heart_empty.png")
frame().save(OUT / "hud_slot_frame.png")
Image.new("RGBA", (4, 4), (255, 255, 255, 255)).save(OUT / "hud_pixel.png")
assert all((OUT / f).exists() for f in ("hud_heart_full.png", "hud_slot_frame.png", "hud_pixel.png", "hud_map_chest.png",
                                       "hud_map_skull.png", "hud_map_crown.png", "hud_map_seal_s.png", "hud_map_seal_l.png", "hud_map_frame.png"))
print("HUD sprites ->", OUT)
