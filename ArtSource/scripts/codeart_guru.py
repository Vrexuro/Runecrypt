"""Menulis PixelSpec sang guru ke ArtSource/codeart/ (render: export_codeart.py).

    python ArtSource/scripts/codeart_guru.py && python ArtSource/scripts/export_codeart.py guru

Satu keluarga dengan sang mage (make_sprites.py): tudung, ungu, dan lubang wajah yang sama; ciri khas guru = janggut
putih dan tongkat berlentera. Versi dirasuki memakai ciri yang sama, rusak. Sosok 64x64, jangkar di tengah.
"""
import json
import math

from codeart_m5b import OUT, Grid, write

PAL = {
    "k": "#1A1420", "n": "#0E0A14",                                                  # garis luar, rongga tudung
    "1": "#281F40", "2": "#342852", "3": "#544280", "4": "#6C579C", "R": "#9C86CC",  # jubah sang mage
    "5": "#15101E", "6": "#211A2E", "7": "#322944", "8": "#473A60", "P": "#966EC8",  # jubah dirasuki, tepi ungu
    "q": "#2E1E1C", "e": "#4A2E1F", "f": "#6A4028", "h": "#8C5A36",                  # baju dalam, kayu tongkat
    "g": "#6E5226", "G": "#B48A40", "Y": "#F0CC78",                                  # kuningan
    "W": "#EEE6D6", "V": "#BEB4B6", "v": "#857C8E", "u": "#544C60",                  # janggut
    "s": "#D29A72", "S": "#9C664C", "t": "#5E3C38",                                  # kulit
    "B": "#D6CCB6", "b": "#988C78", "x": "#5C5248",                                  # tulang
    "d": "#96461E", "o": "#FF8A3D", "y": "#FFCC66", "w": "#FFF0C8",                  # api
    "c": "#32466E", "C": "#6E8CBE", "D": "#BED2F0",                                  # api dingin
    "m": "#483E60", "M": "#6E6090",                                                  # asap
    "E": "#FF3A2E", "F": "#FFC4AA",                                                  # mata musuh
}
H = 64


def lerp(pts, y):
    for (y0, v0), (y1, v1) in zip(pts, pts[1:]):
        if y <= y1:
            return v0 + (v1 - v0) * max(0, y - y0) / (y1 - y0)
    return pts[-1][1]


def robe(g, cx, top, pts, folds, ramp, light=0.0):
    """Kain dari atas ke bawah. folds = posisi lipatan (-1..1 dari setengah lebar); ramp = gelap..terang; kiri lebih terang."""
    dark, low, mid, hi = ramp
    for y in range(top, int(pts[-1][0]) + 1):
        half = lerp(pts, y)
        for x in range(math.ceil(cx - half), math.floor(cx + half) + 1):
            u = (x - cx) / max(half, 1)
            c = hi if u < -0.72 + light else mid if u < 0.45 else low
            for f in folds:
                d = (u - f) * half
                if abs(d) < 0.6:
                    c = dark
                elif 0.6 <= d < 1.6 and u < 0.45:
                    c = hi
            g.put(x, y, c)


def line(g, pts, cs):
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = max(abs(x1 - x0), abs(y1 - y0), 1)
        for i in range(int(n) + 1):
            x, y = round(x0 + (x1 - x0) * i / n), round(y0 + (y1 - y0) * i / n)
            for j, c in enumerate(cs):
                g.put(x + j, y, c)


def rows(g, x, y, art):
    for j, r in enumerate(art):
        for i, c in enumerate(r):
            if c != ".":
                g.put(x + i, y + j, "." if c == "_" else c)


def spark(g, x, y, big):
    """Percik di tangan: bentuk sama dengan percik sang mage, sedikit lebih besar."""
    rows(g, x - 2, y - 3, [".....", "..o..", ".oyo.", "oywyo", ".oyo.", "..o.."] if not big else
         ["..o..", "..y..", ".oyo.", "oywyo", ".oyo.", "..o.."])


# ---------- Manusia: berlutut, bertumpu pada tongkat ----------
def human(f, ember=True):
    g = Grid(H, H)
    b = f  # napas: tudung, janggut, dan tangan turun 1 px
    cx = 31
    # tongkat di belakang tangan kiri
    line(g, [(14, 27), (14, 58)], "hf")
    rows(g, 11, 22, ["..ffhh..", ".fh..hf.", ".h....f.", "......f.", ".....ff.", "...fff.."])
    rows(g, 9, 25, ["..g..", ".gGg.", "GYGGg", "GnnnG", "GnnnG", "GnnnG", "gGGGg", "..g.."])
    # jubah luar, melebar di lantai karena berlutut
    robe(g, cx, 40, [(40, 9), (45, 12.5), (51, 13.5), (55, 16), (58, 18.5)], (-0.62, 0.62, 0.86), "1234")
    # baju dalam
    for y in range(46, 58):
        for x in range(27 - (y > 52), 36 + (y > 52)):
            g.put(x, y, "q" if x in (27 - (y > 52), 35 + (y > 52)) else "e" if x > 32 or y > 55 else "f")
    for x in range(26, 37):
        g.put(x, 52, "G" if x < 32 else "g")
    rows(g, 30, 51, ["YGg", "GnG", "gGg"])
    for x in range(26, 37):
        g.put(x, 57, "g")
    # lengan kiri ke tongkat, lengan kanan terulur
    robe(g, 21, 42 + b, [(42 + b, 2.5), (46 + b, 4), (49 + b, 4.5)], (), "1234")
    rows(g, 12, 43 + b, ["..sss", ".sSsS", ".sSsS", "..SSS"])
    rows(g, 17, 43 + b, ["44433", "43332", "43332", "33322", "22222"])
    rows(g, 41, 43 + b, ["3333...", "333332.", "2333222", ".222221", "..1111."])
    rows(g, 46, 43 + b, ["..s.s", ".ssss", ".SSS."])
    # tudung: lengkung sama dengan sang mage
    robe(g, cx, 28 + b, [(28 + b, 2.5), (29 + b, 4.5), (30 + b, 6), (32 + b, 7.6), (35 + b, 8.6), (41 + b, 9.2), (43 + b, 8)], (), "1234")
    for y in range(31 + b, 43 + b):
        for x in range(24, 39):
            if ((x - cx) / 5.7) ** 2 + ((y - 37 - b) / 5.6) ** 2 <= 1:
                g.put(x, y, "n")
    rows(g, 25, 33 + b, [
        "...nttttttn..",
        "..nVVtSStVVn.",
        ".nVStSSsStSVn",
        ".nSSySSsySStn",
        ".nVSSSssSSVtn",
        ".VWVSSsSSVVvn",
        ".VWWVSSVWWVv.",
        ".VWWWWWWWVVv.",
        ".vWWVttVWWVv.",
        "..VWWWWWWVv..",
        "..VWWVWWVVv..",
        "..vWWVWWVvv..",
        "...VWWVWVv...",
        "...vWWVVvv...",
        "....VWVVv....",
        "....vWVv.....",
        ".....VVv.....",
        ".....vv......"])
    g.outline()
    if ember:  # tanpa percik: baranya sudah diserahkan
        spark(g, 49, 38 + b, f)
    return g


# ---------- Dirasuki ----------
BOB = (0, 1, 2, 1)


def noise(x, y, s=0):
    v = math.sin(x * 12.9898 + y * 78.233 + s * 37.7) * 43758.5453
    return v - math.floor(v)


def smoke(g, x, y, n, t, lean):
    """Asap Sang Pemadam: gumpalan yang mengecil ke atas."""
    for i in range(n):
        r = 3.0 * (1 - i / n) + 0.5
        px, py = x + lean * i * 1.3 + math.sin(i * 0.9 + t * math.pi / 2) * 1.4, y - i * 2
        for yy in range(int(py - r), int(py + r) + 1):
            for xx in range(int(px - r), int(px + r) + 1):
                if math.hypot(xx + 0.5 - px, yy + 0.5 - py) <= r and g.at(xx, yy) == ".":
                    g.put(xx, yy, "M" if xx < px - r * 0.2 and yy < py else "m")


def fallen(f):
    g = Grid(H, H)
    b = BOB[f]
    cx = 33
    # jubah compang-camping: lidah kain bergantian panjang
    pts = [(21 + b, 8), (24 + b, 14), (29 + b, 17.5), (40 + b, 18.5), (50 + b, 21), (61, 23)]
    robe(g, cx, 21 + b, pts, (-0.78, -0.5, 0.36, 0.64, 0.86), "5678")
    for x in range(64):
        tongue = 52 + b + 4.5 * math.sin(x * 0.75 + 1) + 2.5 * math.sin(x * 1.9 + f * math.pi / 2)
        for y in range(int(tongue), 64):
            g.put(x, y, ".")
    # dada terbuka: bara terakhir sang guru di balik baju yang robek
    for y in range(34 + b, 52 + b):
        w = 4.5 - abs(y - 43 - b) * 0.18
        for x in range(64):
            if abs(x - cx) <= w:
                g.put(x, y, "n" if abs(x - cx) > w - 1.2 else "5")
    ember = "oyoo"[f]
    rows(g, 30, 44 + b, ["...d...", "..do...", "..dod..", ".d" + ember + "od..", "..d" + ember + "d..", "...od..", "...d...", "..d...."])
    # pundak tulang (Ossuarium) hanya di kanan: tengkorak retak dan serpih tulang
    rows(g, 42, 20 + b, [
        "...bBBBb...",
        "..BBBBBBb..",
        ".BBBBBBBBb.",
        ".BBBBnBBbb.",
        ".BnnBBnnbbx",
        ".BnnnBnnnbx",
        ".BBnBnBnbbx",
        ".xBBnnBBbx.",
        "..BBBBBbx..",
        "..nBnBnBx..",
        "..BbBbBbx..",
        "...x.x.x..."])
    rows(g, 51, 28 + b, ["....B", "...Bb", "B.Bbx", "BbBx.", "bBbx.", ".bx.."])
    # rantai kuningan menyilang
    for i in range(13):
        g.put(44 - i, 31 + b + int(i * 0.55 + 1.6 * math.sin(i / 12 * math.pi)), "G" if i % 2 else "g")
    # lengan kanan: lengan baju menggantung dan jari cakar asap
    robe(g, 50, 31 + b, [(31 + b, 3), (38 + b, 5), (43 + b, 6.5)], (0.2,), "5678")
    rows(g, 46, 43 + b, ["nnnnnnnnn", ".MmMmMmm.", ".M.Mm.Mm.", ".M.m..m..", "..m.m..m.", "....m...."])
    # tongkat: sama dengan versi manusia, lebih panjang, lenteranya menyala dingin
    line(g, [(10, 11 + b), (10, 60)], "hf")
    rows(g, 6, 3 + b, ["....ffhh..", "..fhh..hf.", ".fh.....f.", ".h......ff", ".......ff.", "...ffhff..", "...hh.....", "....hf....", "....hf...."])
    rows(g, 2, 8 + b, ["...g...", "..gGg..", ".gGGGg.", "GYGGGGg", "GcC" + ("Dc" if f % 2 else "Cc") + "cg", "GcDDCcg", "GCDDCcg", "GcCCccg", "gGGGGgg", "..gGg..", "...g..."])
    # lengan kiri mencengkeram tongkat
    robe(g, 19, 28 + b, [(28 + b, 3), (33 + b, 5.5), (38 + b, 6)], (-0.1,), "5678")
    rows(g, 7, 31 + b, ["..bBb..", ".BbBbB.", ".bBbBb.", "..b.b.."])
    # tudung: lengkung sang mage, ujungnya koyak
    robe(g, cx, 5 + b, [(5 + b, 3), (6 + b, 5.5), (8 + b, 8.5), (11 + b, 10.8), (16 + b, 12.2), (23 + b, 13), (27 + b, 11)], (), "5678")
    rows(g, 24, 8 + b, ["5....", "65...", ".5...", ".6..."])
    rows(g, 39, 7 + b, ["..5", ".56", ".5.", "56."])
    for y in range(8 + b, 27 + b):
        for x in range(20, 47):
            if ((x - cx) / 8.2) ** 2 + ((y - 17 - b) / 8.4) ** 2 <= 1:
                g.put(x, y, "n")
    # janggut yang sama, kusam dan kotor, keluar dari kegelapan
    rows(g, 26, 22 + b, [
        "..u.......u...",
        ".uv.u...u.vu..",
        ".uvvuu.uuvvu..",
        ".uvVvvuvvVvu..",
        "..vVVvvvVVvu..",
        "..vVvVvVvVvu..",
        "..uVvVvvvVu...",
        "...vVvVvvvu...",
        "...uVvvVvu....",
        "....vVvvvu....",
        "....uvVvu.....",
        ".....vVvu.....",
        ".....uvu......",
        "......vu......",
        "......u......."])
    g.outline()
    # tepi ungu di sisi kiri atas: siluet terbaca di gelap
    for y in range(H):
        for x in range(H):
            if g.at(x, y) == "k" and g.at(x + 1, y) in "5678" and y < 44 and x < 34 and (g.at(x - 1, y) == "." or g.at(x, y - 1) == "."):
                g.put(x, y, "P")
    for x, y, n, l in ((53, 26 + b, 8, 0.25), (21, 25 + b, 6, -0.3)):
        smoke(g, x, y, n, f, l)
    return g


def eyes(f):
    g = Grid(H, H)
    b = BOB[f]
    c = "F" if f % 2 == 0 else "E"
    rows(g, 28, 16 + b, ["EE......EE", "EE" + c + "....EEE", ".E" + c + "....E" + c + "."])
    return g


def dark():
    """Saat baru dirasuki: bentuk yang sama, ditelan gelap; tepi, janggut, dan lentera tetap terbaca."""
    g = fallen(0)
    to = dict(zip("5678" "BbxWVvu" "hf" "GYg" "mM" "yow", "n556" "vuuVvuu" "fe" "gGg" "mm" "ddo"))
    for y in range(H):
        for x in range(H):
            g.put(x, y, to.get(g.at(x, y), g.at(x, y)))
    return g


def death(f):
    """Asapnya terlepas dari luar ke dalam; bara di dada bertahan paling lama."""
    src, g = fallen(0), Grid(H, H)
    for y in range(H):
        for x in range(H):
            c = src.at(x, y)
            if c == ".":
                continue
            d = math.hypot((x - 33) / 24, (y - 40) / 34) + 0.45 * noise(x // 3, y // 3, 1) + 0.12 * noise(x, y, 2)
            edge = 1.22 - f * 0.27
            if d < edge - 0.13:
                g.put(x, y, c)
            elif d < edge:
                g.put(x, y, "o" if noise(x, y, 3) < 0.45 else "d")
            elif d < edge + 0.3 and noise(x // 2, y // 2, 4) < 0.5:
                g.put(x + (x > 33) * 2 - 1, y - 2 - f * 2, "mM"[noise(x, y, 5) < 0.3])
    return g


# ---------- Potret dialog 40x40: wajah yang sama dengan human(), dilihat lebih dekat ----------
def portrait():
    g = Grid(40, 40)
    for y in range(40):
        for x in range(40):
            g.put(x, y, "n" if math.hypot(x - 19, y - 17) > 21 else "5")
    cx = 19
    # bahu, lalu tudung; lengkungnya sama dengan sang mage
    robe(g, cx, 29, [(29, 12), (33, 17), (39, 20)], (-0.7, 0.62), "1234")
    robe(g, cx, 1, [(1, 3), (3, 8), (6, 11.5), (11, 14.5), (19, 15.6), (28, 15.4), (33, 13)], (), "1234")
    for y in range(5, 36):
        for x in range(40):
            if ((x - cx) / 11.2) ** 2 + ((y - 19) / 13.5) ** 2 <= 1:
                g.put(x, y, "n")
    for x in range(8, 31):  # tepi kain tudung yang menangkap cahaya bara
        y = 19 - 13.5 * math.sqrt(max(0, 1 - ((x - cx) / 11.8) ** 2))
        if x < 22:
            g.put(x, round(y) - 1, "R")
    rows(g, 10, 10, [
        "......ttttttt......",
        "....ttSSSSSSStt....",
        "...tSSsssssSSStt...",
        "..tSssssssssSSSt...",
        "..tWWWWsssSVVVVt...",
        ".tVWWWWWsSVVVVVvt..",
        ".tvVVtttsSttvvvSt..",
        ".tSStkykSSkyktSSt..",
        ".tSsStttsSSttSSSt..",
        ".tsssSSssSSSSsSSt..",
        ".VWsstSsssStSSSVv..",
        ".VWWSSSSsStSSSVVv..",
        ".VWWWSWWWWWVSVVVv..",
        ".VWWWWWWWWWWVVVVv..",
        ".VWWVVttttttVVVvv..",
        ".VWWWWVtttVVVVVvv..",
        "..VWWWWWWWWVVVvv...",
        "..VWWVWWWVWVVVvv...",
        "..vVWWVWWVWVVvv....",
        "...VWWVWWVVVVvv....",
        "...vVWWVWVWVvv.....",
        "....VWWVWVVVvv.....",
        "....vVWWVVVvv......",
        ".....VWWVVVvv......",
        ".....vVWVVvv.......",
        "......VWVVv........",
        "......vVVvv........",
        ".......VVv.........",
        ".......vVv.........",
        "........v.........."])
    return g


def lane():
    """Petak lajur seruduk 24x28, diulang sepanjang lajur: tiga jejak cakar asap yang menunjuk ke arah lari (kanan)."""
    g = Grid(24, 28)
    for y in range(28):
        for x in range(24):
            d = abs(y - 13.5)
            if d < 11.5 or (d < 13 and (x + y) % 2):
                g.put(x, y, "5" if noise(x // 2, y // 2, 7) < 0.8 else "6")
    for x0, c, t in ((0, "8", 3), (12, "P", 2)):
        for y in range(3, 25):
            d = abs(y - 13.5)
            for i in range(t):
                g.put((x0 + 9 + i - int(d * 0.8)) % 24, y, c)
    return g


SPECS = {
    "guru_free": [human(0), human(1)],
    "guru": [fallen(f) for f in range(4)],
    "guru_eyes": [eyes(f) for f in range(4)],
    "guru_dark": [dark()],
    "guru_death": [death(f) for f in range(4)],
    "guru_spent": [human(0, False)],
    "guru_portrait": [portrait()],
    "dark_lane": [lane()],
}

if __name__ == "__main__":
    for name, frames in SPECS.items():
        (OUT / f"{name}.pixelspec.json").write_text(json.dumps(write(name, frames, [frames[0].w // 2, frames[0].h // 2], PAL), indent=1), encoding="utf-8")
        print(name, len(frames), "frame")
