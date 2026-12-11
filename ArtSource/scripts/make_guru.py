"""Sang Guru / THE FALLEN KEEPER (spec M5b §8): guru sang Pyromancer yang dirasuki Sang Pemadam,
menyerap sisa Ossuarium Hidup (pelindung tulang) dan Pemungut Sumbu (lentera mati). 64x64 = 4x4 petak.
Pemakaian: python make_guru.py <folder_output>   (Assets/Runecrypt/Art/Bosses)
Keluaran: guru_dark_0 (siluet cutscene), guru_0..3 (melayang), guru_eyes_0..3 (unlit), guru_free_0..1 (manusia berlutut),
guru_death_0..3, keeper_orb_0..1 (8x8)."""
import math
import os
import random
import sys
from PIL import Image

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)

W = H = 64
ROBE_DARK, ROBE, ROBE_MID = (22, 16, 30), (38, 30, 50), (58, 48, 74)
RIM = (150, 110, 200)                      # tepi ungu terang: siluet terbaca di gelap
EMBER_RIM = (255, 140, 60)                 # sisa api sang guru di tepi bawah jubah
VOID = (6, 4, 10)
BONE, BONE_DARK = (214, 204, 182), (140, 128, 110)
LANTERN, LANTERN_DARK = (92, 80, 60), (50, 42, 34)
DEAD_FLAME = (110, 140, 190)
SMOKE, SMOKE_LIGHT = (72, 62, 96), (110, 96, 140)
EYE, EYE_CORE = (255, 58, 46), (255, 196, 170)
SKIN, SKIN_DARK = (196, 140, 104), (140, 96, 70)
HAIR = (190, 186, 180)
CLOTH, CLOTH_DARK = (150, 64, 34), (98, 40, 24)
ORB, ORB_RIM, ORB_HOT = (44, 18, 60), (200, 140, 255), (255, 150, 80)
BOB = (0, 1, 2, 1)


def save(im, name):
    im.save(os.path.join(OUT, name + ".png"))


def put(px, x, y, c, a=255):
    if 0 <= x < W and 0 <= y < H:
        px[int(x), int(y)] = c + (a,)


def body(dy, rng, flat=None):
    """Jubah tinggi bertudung; flat=warna tunggal untuk siluet cutscene."""
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    px = im.load()
    top, bottom = 6 + dy, 60 + dy
    for y in range(top, min(bottom, H)):
        k = y - top
        if k < 14:
            half = 5 + 6 * math.sqrt(k / 14.0)
        elif k < 20:
            half = 11 + (k - 14) * 1.8
        else:
            half = 21 + (k - 20) * 0.2 + math.sin(k * 0.6 + dy) * 0.9
        for x in range(W):
            dx = abs(x + 0.5 - W / 2)
            if dx > half:
                continue
            if y > bottom - 8 and rng.random() < (y - (bottom - 8)) / 9.0:
                continue
            if flat:
                c = RIM if dx > half - 1 else flat
            else:
                c = ROBE_MID if dx < half * 0.3 else ROBE if dx < half * 0.75 else ROBE_DARK
                if k >= 14 and abs(dx - half * 0.5) < 0.6:
                    c = ROBE_DARK
                if dx > half - 1.2:
                    c = EMBER_RIM if y > bottom - 14 else RIM
            put(px, x, y, c)
    cx, cy = W / 2, top + 8                                   # lubang wajah
    for y in range(top + 2, top + 15):
        for x in range(int(cx - 7), int(cx + 7)):
            if ((x + 0.5 - cx) / 5.0) ** 2 + ((y + 0.5 - cy) / 5.6) ** 2 <= 1.0:
                put(px, x, y, VOID)
    if flat:
        return im
    for side in (-1, 1):                                      # pelindung bahu tulang (Ossuarium)
        sx = W / 2 + side * 15
        for i in range(4):
            for t in range(7):
                put(px, sx + side * (t * 0.8), top + 17 + i * 2 + t * 0.2, BONE if t < 5 else BONE_DARK)
    for i in range(4):                                        # tulang rusuk di dada
        y = top + 24 + i * 3
        for x in range(int(W / 2 - 7 + i), int(W / 2 + 7 - i)):
            put(px, x, y, BONE if abs(x - W / 2) > 1 else BONE_DARK)
    for x in range(int(W / 2 - 1), int(W / 2 + 1)):           # tulang dada
        for y in range(top + 23, top + 36):
            put(px, x, y, BONE_DARK)
    for j, lx in enumerate((W / 2 - 16, W / 2 + 13)):         # lentera mati di pinggang (Pemungut)
        ly = top + 36 + j * 3
        for y in range(int(ly) - 3, int(ly)):
            put(px, lx + 1, y, LANTERN_DARK)
        for y in range(int(ly), int(ly) + 6):
            for x in range(int(lx), int(lx) + 4):
                edge = x in (int(lx), int(lx) + 3) or y in (int(ly), int(ly) + 5)
                put(px, x, y, LANTERN if edge else DEAD_FLAME if y > ly + 2 else LANTERN_DARK)
    for side in (-1, 1):                                      # tangan asap Pemadam
        hx, hy = W / 2 + side * 24, top + 30
        for _ in range(110):
            a = rng.random() * math.tau
            r = math.sqrt(rng.random()) * 4.5
            put(px, hx + math.cos(a) * r, hy + math.sin(a) * r, SMOKE_LIGHT if r < 2.4 else SMOKE, 235)
        for j in range(3):
            for t in range(6 + j):
                put(px, hx + (j - 1) * 2 + math.sin(t * 0.9 + j) * 1.2, hy + 4 + t, SMOKE, 180)
    return im


def eyes(dy, f):
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    px = im.load()
    ey = 6 + dy + 8
    for ex in (W // 2 - 4, W // 2 + 2):
        for x, y, c in ((ex, ey, EYE), (ex + 1, ey, EYE), (ex, ey + 1, EYE), (ex + 1, ey + 1, EYE_CORE if f % 2 == 0 else EYE)):
            put(px, x, y, c)
    return im


def freed(f):
    """Sang guru bebas: manusia tua berlutut, jubah jingga lusuh (ending)."""
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    px = im.load()
    base = 58
    for y in range(base - 14, base):                          # jubah berlutut
        half = 6 + (y - (base - 14)) * 0.55
        for x in range(W):
            dx = abs(x + 0.5 - W / 2)
            if dx <= half:
                put(px, x, y, CLOTH_DARK if dx > half - 1.5 else CLOTH)
    for y in range(base - 24, base - 14):                     # badan sedikit membungkuk
        for x in range(int(W / 2 - 5), int(W / 2 + 5)):
            put(px, x + (y - (base - 24)) // 6, y, CLOTH)
    hx, hy = W / 2 + 1, base - 29 + f                          # kepala menunduk, naik sedikit di frame 1
    for y in range(int(hy) - 4, int(hy) + 4):
        for x in range(int(hx) - 4, int(hx) + 4):
            if (x + 0.5 - hx) ** 2 + (y + 0.5 - hy) ** 2 <= 14:
                put(px, x, y, HAIR if y < hy - 1 else SKIN if x < hx + 2 else SKIN_DARK)
    for side in (-1, 1):                                      # tangan di lutut
        put(px, W / 2 + side * 6, base - 12, SKIN)
        put(px, W / 2 + side * 6, base - 11, SKIN_DARK)
    return im


made = []
im = body(0, random.Random(900), flat=(12, 9, 16))
save(im, "guru_dark_0")
made.append("guru_dark_0")
for f in range(4):
    save(body(BOB[f], random.Random(910 + f)), f"guru_{f}")
    save(eyes(BOB[f], f), f"guru_eyes_{f}")
    made += [f"guru_{f}", f"guru_eyes_{f}"]
for f in range(2):
    save(freed(f), f"guru_free_{f}")
    made.append(f"guru_free_{f}")
for f in range(4):                                            # mati: asap terurai, sisa api naik
    src = body(0, random.Random(920)).load()
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    px = im.load()
    keep = 1.0 - (f + 1) * 0.22
    rr = random.Random(930 + f)
    for y in range(H):
        for x in range(W):
            if src[x, y][3] == 0 or rr.random() > keep:
                continue
            c = src[x, y][:3] if rr.random() < 0.7 else (SMOKE if rr.random() < 0.6 else EMBER_RIM)
            put(px, x, min(H - 1, y + f * 2), c, int(255 * keep))
    save(im, f"guru_death_{f}")
    made.append(f"guru_death_{f}")
for f in range(2):                                            # bola penjaga 8x8: inti ungu, cincin bara
    im = Image.new("RGBA", (8, 8), (0, 0, 0, 0))
    px = im.load()
    for y in range(8):
        for x in range(8):
            d = math.hypot(x + 0.5 - 4, y + 0.5 - 4)
            if d <= 3.6:
                px[x, y] = (ORB_HOT if d > 3.0 - f * 0.3 else ORB_RIM if d > 2.2 else ORB) + (255,)
    save(im, f"keeper_orb_{f}")
    made.append(f"keeper_orb_{f}")
print(f"{len(made)} sprite -> {OUT}")
