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

# ---------- ornamen Relikui Makam (spec HUD Inggris 2026-12-10 §8) ----------
ORN = {"k": "#07060B", "b": "#D9D1BD", "d": "#8F8678", "g": "#B9874A", "G": "#FFCC66", "o": "#FF8A3D",
       "y": "#FFCC66", "r": "#E0474C", "p": "#544280", "m": "#3A2F55", "w": "#2A1A12"}


def hexa(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)


def grid(rows, pal=ORN, outline=False):
    """Sprite dari baris karakter. outline=True: konten disisipkan 1 px dan dikelilingi tepi gelap."""
    pad = 1 if outline else 0
    img = Image.new("RGBA", (len(rows[0]) + 2 * pad, len(rows) + 2 * pad), (0, 0, 0, 0))
    px = img.load()
    filled = {(k + pad, r + pad) for r, row in enumerate(rows) for k, v in enumerate(row) if v in pal}
    if outline:
        for (a, b) in filled:
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                if (a + dx, b + dy) not in filled: px[a + dx, b + dy] = hexa(pal["k"])
    for r, row in enumerate(rows):
        for k, v in enumerate(row):
            if v in pal: px[k + pad, r + pad] = hexa(pal[v])
    return img


LANTERN_BODY = ["...dddd...", ".bbbbbbbb.", "dddddddddd", "bwwwwwwwwb", "bwwwoowwwb", "bwwoyyowwb", "bwoyyyyowb",
                "bwoyyyyowb", "bwwoyyowwb", "bwwwoowwwb", "bwwwwwwwwb", "dddddddddd", ".bbbbbbbb.", "..dddddd.."]
LANTERN_FLICKER = {4: "bwwwwowwwb", 5: "bwwwoyowwb", 6: "bwwoyyyowb"}  # frame 2: api condong

CANDLE_BODY = ["kkkkk"] + ["kbbdk"] * 7 + ["kkkkk"]
CANDLE_FLAMES = [
    [".....", ".....", ".....", "..k.."],
    ["..o..", ".ooo.", ".oyo.", ".oyo."],
    [".....", "..o..", ".ooo.", ".oyo."],
]

SKULL_PIP = [".bbb.", "bbbbb", "brbrb", "bbbbb", ".b.b."]

FLOURISH = ["..k.......k..",  # 13x5, 9-slice border kiri/kanan 5: wajik di kedua ujung, garis 1 px di tengah
            ".kgkkkkkkkgk.",
            "kgGgggggggGgk",
            ".kgkkkkkkkgk.",
            "..k.......k.."]

KEY_DIAMOND = ["....k....", "...kpk...", "..kpppk..", ".kpppppk.", "kpppppppk", ".kpppppk.", "..kpppk..", "...kpk...", "....k...."]


def lantern_frame(flicker):
    rows = list(LANTERN_BODY)
    if flicker:
        for i, row in LANTERN_FLICKER.items(): rows[i] = row
    return grid(rows, outline=True)


def skull_pip(lit):
    pal = dict(ORN)
    if not lit: pal.update({"b": "#3A2F55", "r": "#07060B"})
    return grid(SKULL_PIP, pal, outline=True)


lantern_frame(False).save(OUT / "hud_lantern_fire_0.png")
lantern_frame(True).save(OUT / "hud_lantern_fire_1.png")
grid(["kkkkkk", "kbbbbk", "kbkkkk", "kbk...", "kbk...", "kkk..."]).save(OUT / "hud_bracket.png")
for i, flame in enumerate(CANDLE_FLAMES): grid(flame + CANDLE_BODY).save(OUT / f"hud_candle_{i}.png")
skull_pip(True).save(OUT / "hud_skull_pip_0.png")
skull_pip(False).save(OUT / "hud_skull_pip_1.png")
grid(FLOURISH).save(OUT / "hud_flourish.png")
grid(KEY_DIAMOND).save(OUT / "hud_key_diamond.png")

# M4b-1 (spec §5.7): bar XP sumbu 48x3. Kosong = sumbu gelap; menyala = bara, dipotong Image.fillAmount horizontal.
grid(["k" * 48, "k" + "w" * 46 + "k", "k" * 48]).save(OUT / "hud_xp_wick_empty.png")
grid(["k" + "og" * 23 + "k", "k" + "yo" * 23 + "k", "k" * 48]).save(OUT / "hud_xp_wick_lit.png")
