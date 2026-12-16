"""Bola penjaga Sang Guru (spec M5b §8), 8x8: keeper_orb_0..1. Sosok gurunya sendiri: codeart_guru.py.
Pemakaian: python make_guru.py <folder_output>   (Assets/Runecrypt/Art/Bosses)"""
import math
import os
import sys
from PIL import Image

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
ORB, ORB_RIM, ORB_HOT = (44, 18, 60), (200, 140, 255), (255, 150, 80)

for f in range(2):                                            # bola penjaga 8x8: inti ungu, cincin bara
    im = Image.new("RGBA", (8, 8), (0, 0, 0, 0))
    px = im.load()
    for y in range(8):
        for x in range(8):
            d = math.hypot(x + 0.5 - 4, y + 0.5 - 4)
            if d <= 3.6:
                px[x, y] = (ORB_HOT if d > 3.0 - f * 0.3 else ORB_RIM if d > 2.2 else ORB) + (255,)
    im.save(os.path.join(OUT, f"keeper_orb_{f}.png"))
