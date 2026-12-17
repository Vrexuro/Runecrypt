"""Gambar cutscene peti (M5c-2): celah peti menyala, peti bergigi (Mimik), asap kutukan, dan sinar hadiah.
Peti dasarnya dibaca dari boss_chest_0.png supaya bentuknya selalu sama dengan peti di ruangan."""
import math
from pathlib import Path
from PIL import Image

OUT = Path(__file__).resolve().parents[2] / "Assets/Runecrypt/Art/Finale"
K = (0x1A, 0x14, 0x20, 255)
hx = lambda s, a=255: tuple(int(s[i:i + 2], 16) for i in (1, 3, 5)) + (a,)
peti = Image.open(OUT / "boss_chest_0.png").convert("RGBA")


def celah(kuat):
    """Cahaya pucat merembes dari sambungan tutup (baris 16)."""
    im = peti.copy()
    for x in range(3, 29):
        if 12 <= x <= 17:  # gembok menutupi celah
            continue
        im.putpixel((x, 16), hx("#FFF0C8" if kuat else "#F0CC78"))
        for y, c in ((15, "#FFCC66"), (17, "#C8843C")) if kuat else ((17, "#96461E"),):
            if im.getpixel((x, y))[:3] != K[:3] and (kuat or x % 2):
                im.putpixel((x, y), hx(c))
    if kuat:
        for x in (6, 10, 20, 24):
            im.putpixel((x, 14), hx("#F0CC78"))
    return im


def mimik(buka):
    """buka = tinggi mulut dalam piksel; 0 = tertutup, hanya matanya yang menyala."""
    im = Image.new("RGBA", (32, 32))
    im.alpha_composite(peti.crop((0, 16, 32, 32)), (0, 16))
    for y in range(16 - buka, 18):  # rongga mulut
        for x in range(3, 29):
            im.putpixel((x, y), K if x in (3, 28) else hx("#0C080E"))
    if buka:
        for x in range(9, 20):  # lidah menjulur melewati bibir bawah
            h = 16 - round(buka * .35) + abs(x - 14) // 4
            for y in range(h, 19 if 11 <= x <= 17 else 17):
                im.putpixel((x, y), hx("#B43A46" if y == h else "#7C2230"))
    im.alpha_composite(peti.crop((0, 5, 32, 16)), (0, 5 - min(buka, 5)))
    tutup = 16 - min(buka, 5)
    for i, x in enumerate(range(5, 27, 3)):  # taring atas dan bawah berselang
        n = min(buka // 2, 3) if buka else 0
        for d in range(n):
            for w in range(2 if d < n - 1 else 1):
                im.putpixel((x + w, tutup + d), hx("#E8E0D0" if w == 0 else "#A89C8C"))
                im.putpixel((min(27, x + 1 + w), 17 - d), hx("#E8E0D0" if w == 0 else "#A89C8C"))
    ey = tutup - 5
    for x in (9, 20):  # mata merah di muka tutup
        for dx, dy, c in ((0, 0, "#FF3A40"), (1, 0, "#FF3A40"), (2, 1, "#FF3A40"), (0, 1, "#FFB0A0"), (1, 1, "#FF6A5A")):
            px = x + (dx if x == 9 else 2 - dx)
            im.putpixel((px, ey + dy), hx(c))
        for dx in range(3):
            im.putpixel((x + dx, ey - 1), K)
            im.putpixel((x + dx, ey + 2), hx("#5A1A20"))
    return im


def asap(tahap):
    """Asap hitam menyembur dari mulut peti, 48x48, terbuka ke atas."""
    n, tinggi, tebal = ((8, 14, 6.5), (14, 27, 8.5), (16, 34, 8.0))[tahap]
    gumpal = []
    for i in range(n):  # satu kepulan berliku yang membesar ke atas, ditambah benjolan kecil di sisinya
        u = i / (n - 1)
        x = 24 + math.sin(u * 5.2 + tahap * .9) * 5.5 * u
        c = tebal * (.5 + .75 * math.sin(math.pi * min(1, u * .8 + .08))) * (1 - .3 * u * (tahap == 2))
        gumpal.append((x, 41 - tinggi * u, c))
        if i % 3 == 1:
            gumpal.append((x + (-1) ** i * c * .9, 41 - tinggi * u + 1, c * .55))
    im = Image.new("RGBA", (48, 48))
    isi = lambda x, y: sum(max(0, 1 - ((x - a) ** 2 + (y - b) ** 2) / (c * c)) for a, b, c in gumpal)
    for y in range(48):
        for x in range(48):
            f = isi(x, y)
            if f <= .12:
                continue
            tepi = isi(x - 1, y - 1) <= .12
            c = "#6C579C" if tepi else "#1A1420" if f > .75 else "#2E2448" if f > .4 else "#42346A"
            if tahap == 2 and f < .4 and (x + y) % 2:  # menipis
                continue
            im.putpixel((x, y), hx(c))
    for dx in (-4, 3):  # sepasang mata sesaat di puncak asap
        if tahap == 1:
            for k in range(2):
                im.putpixel((25 + dx + k, 22), hx("#FF3A40"))
    return im


def sinar():
    """Bola cahaya emas berisi hadiah yang melayang keluar dari peti."""
    im = Image.new("RGBA", (16, 16))
    for y in range(16):
        for x in range(16):
            dx, dy = abs(x - 7.5), abs(y - 7.5)
            d = math.hypot(dx, dy)
            if d < 2.2: c = "#FFF8E0"
            elif d < 3.6: c = "#FFE08A"
            elif d < 4.8: c = "#F0A83C"
            elif min(dx, dy) < 1 and d < 7.6: c = "#FFE08A"
            else: continue
            im.putpixel((x, y), hx(c))
    return im


if __name__ == "__main__":
    semua = {"boss_chest_glow_0": celah(False), "boss_chest_glow_1": celah(True), "boss_chest_mimic_0": mimik(0), "boss_chest_mimic_1": mimik(4),
             "boss_chest_mimic_2": mimik(9), "curse_smoke_0": asap(0), "curse_smoke_1": asap(1), "curse_smoke_2": asap(2), "chest_gift_0": sinar()}
    for nama, im in semua.items():
        im.save(OUT / (nama + ".png"))
    import sys
    if len(sys.argv) > 1:
        Z = Image.new("RGB", (1900, 300), "#241c30"); x = 4
        for im in semua.values():
            j = im.resize((im.width * 5, im.height * 5), 0); Z.paste(j, (x, 4), j); x += j.width + 6
        Z.save(sys.argv[1])
    print(len(semua), "gambar")
