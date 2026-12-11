"""Sprite Sang Pemadam (spec M5a §4): jubah raksasa 48x48 berwajah lubang gelap, mata merah, tangan asap.
Pemakaian: python make_pemadam.py <folder_output>   (Assets/Runecrypt/Art/Bosses)
Keluaran: pemadam_0..3 (melayang), pemadam_charge_0..1, pemadam_death_0..3, pemadam_eyes_0..3 (unlit, ikut naik-turun),
dark_orb_0..1 (proyektil kelam 8x8 bertepi terang)."""
import math
import os
import random
import sys
from PIL import Image

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)

ROBE_DARK, ROBE, ROBE_MID = (20, 16, 28), (34, 28, 44), (52, 44, 66)
RIM = (118, 104, 150)          # tepi terang supaya siluet terbaca di ruangan gelap
VOID = (6, 4, 10)
SMOKE, SMOKE_LIGHT = (72, 64, 92), (104, 96, 128)
EYE, EYE_CORE = (255, 58, 46), (255, 196, 170)
ORB, ORB_RIM = (40, 18, 60), (196, 150, 255)
W = H = 48
BOB = (0, 1, 2, 1)


def save(im, name):
    im.save(os.path.join(OUT, name + ".png"))


def robe(im, dy, rng, hands_up=False, glow=0):
    """Jubah: tudung di atas, melebar ke bawah, ujung compang-camping. dy = naik-turun."""
    px = im.load()
    top, bottom = 6 + dy, 44 + dy
    for y in range(top, min(bottom, H)):
        k = y - top
        if k < 12:   # tudung membulat
            half = 4 + 6 * math.sqrt(max(0.0, k / 12.0))
        elif k < 17:  # bahu melebar cepat
            half = 10 + (k - 12) * 1.6
        else:         # jubah turun melebar pelan, sedikit bergelombang
            half = 18 + (k - 17) * 0.22 + math.sin(k * 0.7 + dy) * 0.8
        for x in range(W):
            dx = abs(x + 0.5 - W / 2)
            if dx > half:
                continue
            if y > bottom - 6 and rng.random() < (y - (bottom - 6)) / 7.0:
                continue
            shade = ROBE_MID if dx < half * 0.3 else ROBE if dx < half * 0.75 else ROBE_DARK
            if k >= 12 and abs(dx - half * 0.55) < 0.6:  # lipatan jubah
                shade = ROBE_DARK
            if dx > half - 1.2:
                shade = RIM
            px[x, y] = shade + (255,)
    # lubang wajah di tudung (oval gelap)
    cx, cy = W / 2, top + 7
    for y in range(top + 2, top + 13):
        for x in range(int(cx - 6), int(cx + 6)):
            if ((x + 0.5 - cx) / 4.6) ** 2 + ((y + 0.5 - cy) / 5.0) ** 2 <= 1.0:
                px[x, y] = VOID + (255,)
    # tangan asap di kedua sisi: gumpalan padat dengan jari asap menjuntai
    for side in (-1, 1):
        hx = W / 2 + side * (21 if not hands_up else 17)
        hy = top + (22 if not hands_up else 8)
        for k in range(90):
            a = rng.random() * math.tau
            r = math.sqrt(rng.random()) * (4.0 if not hands_up else 5.0)
            x, y = int(hx + math.cos(a) * r), int(hy + math.sin(a) * r)
            if 0 <= x < W and 0 <= y < H:
                c = (170, 120, 230) if glow and r < 2.5 else SMOKE_LIGHT if r < 2.2 else SMOKE
                px[x, y] = c + (235,)
        for j in range(3):  # jari asap
            fx = hx + (j - 1) * 2
            for t in range(5 + j):
                y = int(hy + (4 if not hands_up else -4) * (1 if not hands_up else 1) + (t if not hands_up else -t))
                x = int(fx + math.sin(t * 0.9 + j) * 1.2)
                if 0 <= x < W and 0 <= y < H:
                    px[x, y] = SMOKE + (180,)

made = []
for f in range(4):
    rng = random.Random(500 + f)
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    robe(im, BOB[f], rng)
    save(im, f"pemadam_{f}")
    made.append(f"pemadam_{f}")

for f in range(2):
    rng = random.Random(600 + f)
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    robe(im, f, rng, hands_up=True, glow=1)
    save(im, f"pemadam_charge_{f}")
    made.append(f"pemadam_charge_{f}")

# Mata: dua titik merah di lubang wajah, ikut naik-turun tubuh (unlit di engine).
for f in range(4):
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    px = im.load()
    ey = 6 + BOB[f] + 7
    for ex in (W // 2 - 3, W // 2 + 2):
        for x, y, c in ((ex, ey, EYE), (ex + 1, ey, EYE), (ex, ey + 1, EYE), (ex + 1, ey + 1, EYE_CORE if f % 2 == 0 else EYE)):
            px[x, y] = c + (255,)
    save(im, f"pemadam_eyes_{f}")
    made.append(f"pemadam_eyes_{f}")

# Mati: jubah terurai jadi asap, piksel hilang makin banyak dan turun.
for f in range(4):
    rng = random.Random(700)
    base = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    robe(base, 0, rng)
    src = base.load()
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    px = im.load()
    keep = 1.0 - (f + 1) * 0.22
    rr = random.Random(800 + f)
    for y in range(H):
        for x in range(W):
            if src[x, y][3] == 0 or rr.random() > keep:
                continue
            ny = min(H - 1, y + f * 2)
            c = src[x, y][:3] if rr.random() < 0.7 else SMOKE
            px[x, ny] = c + (int(255 * keep),)
    save(im, f"pemadam_death_{f}")
    made.append(f"pemadam_death_{f}")

# Proyektil kelam 8x8: inti gelap, tepi ungu terang (terbaca di gelap).
for f in range(2):
    im = Image.new("RGBA", (8, 8), (0, 0, 0, 0))
    px = im.load()
    for y in range(8):
        for x in range(8):
            d = math.hypot(x + 0.5 - 4, y + 0.5 - 4)
            if d <= 3.6:
                px[x, y] = (ORB_RIM if d > 2.6 - f * 0.4 else ORB) + (255,)
    save(im, f"dark_orb_{f}")
    made.append(f"dark_orb_{f}")

print(f"{len(made)} sprite -> {OUT}")
