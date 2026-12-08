"""Mockup minimap & peta penuh Runecrypt, 3 arah. Digambar di resolusi acuan HUD (480x270), lalu diperbesar."""
import sys
from PIL import Image, ImageDraw, ImageFont

OUT = sys.argv[1]
H = lambda h: tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))
GOLD, PURPLE, RED, BONE = H("#FFCC66"), H("#544280"), H("#E0474C"), H("#D9D1BD")
BG, PLATE, PLATE_EDGE = H("#07060B"), H("#0E0C16"), H("#3A2F55")
AMBER, AMBER_HI, EMBER, DIM = H("#B9874A"), H("#F2C27A"), H("#E07A3A"), H("#8C7AC0")

# Lantai contoh: grid 7x7, pohon 14 ruang. (x, y), y ke atas.
ROOMS = {(3, 3): "S", (3, 4): "E", (3, 5): "E", (2, 5): "E", (1, 5): "T", (4, 3): "E", (5, 3): "E",
         (6, 3): "E", (6, 2): "E", (6, 1): "B", (3, 2): "E", (3, 1): "E", (2, 1): "E", (5, 4): "E"}
VISITED = {(3, 3), (3, 4), (3, 5), (2, 5), (4, 3), (5, 3), (3, 2)}
CLEARED = VISITED - {(5, 3)}
CURRENT = (5, 3)
NB = [(1, 0), (-1, 0), (0, 1), (0, -1)]


def state(c):
    if c == CURRENT: return "cur"
    if c in VISITED: return "vis"
    if any((c[0] + dx, c[1] + dy) in VISITED for dx, dy in NB): return "seen"
    return "hidden"


CHEST = ["01110", "11111", "10101", "11111"]
SKULL = ["01110", "11111", "10101", "01110", "01010"]
FLAME = ["010", "111", "111"]


def stamp(d, x, y, rows, col):
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch == "1": d.point((x + i, y + j), fill=col)


def icon(d, kind, x, y, w, h, alpha=1.0):
    rows, col = (CHEST, GOLD) if kind == "T" else (SKULL, RED) if kind == "B" else (None, None)
    if rows is None: return
    col = tuple(int(c * alpha) for c in col)
    stamp(d, x + (w - len(rows[0])) // 2, y + (h - len(rows)) // 2, rows, col)


def dashed(d, box, col):
    x0, y0, x1, y1 = box
    for x in range(x0, x1 + 1):
        if x % 2 == 0: d.point((x, y0), fill=col); d.point((x, y1), fill=col)
    for y in range(y0, y1 + 1):
        if y % 2 == 0: d.point((x0, y), fill=col); d.point((x1, y), fill=col)


def draw_map(d, ox, oy, cw, ch, gap, style, boss_known=False):
    """ox,oy = pojok kiri-atas grid 7x7. style: 'A' rapikan, 'B' lentera."""
    pos = lambda c: (ox + c[0] * (cw + gap), oy + (6 - c[1]) * (ch + gap))
    if style == "B":  # sambungan pintu antar ruang yang diketahui
        for c in ROOMS:
            for dx, dy in [(1, 0), (0, 1)]:
                n = (c[0] + dx, c[1] + dy)
                if n in ROOMS and state(c) != "hidden" and state(n) != "hidden" and (c in VISITED or n in VISITED):
                    x, y = pos(c)
                    lit = c in CLEARED and n in CLEARED
                    col = AMBER if lit else DIM
                    if dx: d.rectangle((x + cw, y + ch // 2 - 1, x + cw + gap - 1, y + ch // 2), fill=col)
                    else: d.rectangle((x + cw // 2 - 1, y - gap, x + cw // 2, y - 1), fill=col)
    for c, kind in ROOMS.items():
        s = state(c)
        if s == "hidden" and not (boss_known and kind == "B"): continue
        x, y = pos(c)
        box = (x, y, x + cw - 1, y + ch - 1)
        if style == "A":
            if s == "cur": d.rectangle(box, fill=GOLD)
            elif s == "vis": d.rectangle(box, fill=PURPLE, outline=H("#7A66B0"))
            else: dashed(d, box, H("#8C7AC0"))
            if kind in "TB" and s != "hidden": d.rectangle((x - 1, y - 1, x + cw, y + ch), outline=GOLD if kind == "T" else RED)
            icon(d, kind, x, y, cw, ch)
        else:
            if s == "hidden":  # boss: segel selalu diketahui, redup
                dashed(d, box, H("#6E2A30")); icon(d, kind, x, y, cw, ch, 0.55); continue
            if s == "cur":
                d.rectangle(box, fill=AMBER_HI if c in CLEARED else H("#3A2A1E"), outline=GOLD)
                d.rectangle((x + 1, y + 1, x + cw - 2, y + ch - 2), outline=EMBER)
            elif c in CLEARED: d.rectangle(box, fill=AMBER, outline=AMBER_HI)
            elif s == "vis": d.rectangle(box, fill=H("#1C1828"), outline=EMBER)
            else: d.rectangle(box, outline=DIM)
            icon(d, kind, x, y, cw, ch)
            if s == "cur": stamp(d, x + cw // 2 - 1, y + ch // 2 - 1, FLAME, BONE)


def plate(d, box):
    d.rectangle(box, fill=PLATE, outline=PLATE_EDGE)


def hud_bits(d):
    for i in range(3):
        d.rectangle((6 + i * 13, 5, 16 + i * 13, 14), fill=RED)


def scene(style, full):
    im = Image.new("RGB", (480, 270), BG)
    d = ImageDraw.Draw(im)
    # lantai gelap + lingkar cahaya pemain
    for r, col in [(70, H("#120F18")), (45, H("#1E1822")), (25, H("#2A2228"))]:
        d.ellipse((240 - r, 135 - r * 0.8, 240 + r, 135 + r * 0.8), fill=col)
    d.rectangle((236, 128, 244, 140), fill=H("#5A3A6A")); d.point((239, 132), fill=GOLD); d.point((241, 132), fill=GOLD)
    for ex, ey in [(150, 90), (330, 170), (360, 80)]:
        d.point((ex, ey), fill=RED); d.point((ex + 2, ey), fill=RED)
    hud_bits(d)
    if style == "A":
        cw, ch, gap = 10, 6, 1
        plate(d, (480 - 7 * 11 - 8, 2, 477, 2 + 7 * 7 + 4))
        draw_map(d, 480 - 7 * 11 - 5, 5, cw, ch, gap, "A")
    elif style == "B":
        cw, ch, gap = 9, 6, 3
        w, h = 7 * (cw + gap), 7 * (ch + gap)
        plate(d, (480 - w - 7, 2, 477, h + 6))
        draw_map(d, 480 - w - 3, 6, cw, ch, gap, "B", boss_known=True)
    else:  # C: minimap sama dengan A, peta penuh di menu jeda
        plate(d, (480 - 7 * 11 - 8, 2, 477, 2 + 7 * 7 + 4))
        draw_map(d, 480 - 7 * 11 - 5, 5, 10, 6, 1, "A")
    labels = []
    if full and style in "AB":
        ov = Image.new("RGB", im.size, (0, 0, 0))
        im = Image.blend(im, ov, 0.55 if style == "A" else 0.7)
        d = ImageDraw.Draw(im)
        cw, ch, gap = (26, 15, 3) if style == "A" else (24, 15, 8)
        w, h = 7 * (cw + gap), 7 * (ch + gap)
        ox, oy = 240 - w // 2, 135 - h // 2 - 6
        if style == "B": plate(d, (ox - 8, oy - 8, ox + w + 2, oy + h + 22))
        draw_map(d, ox, oy, cw, ch, gap, style, boss_known=(style == "B"))
        labels.append(((ox, oy + h + 6), "Tahan TAB / View  ·  game tetap jalan" if style == "A"
                       else "Ruang 5/10  ·  Lepas TAB / View untuk menutup"))
    if full and style == "C":
        d.rectangle((0, 0, 479, 269), fill=H("#0B0910"))
        d.rectangle((20, 18, 459, 251), outline=PLATE_EDGE)
        draw_map(d, 40, 40, 26, 15, 4, "B", boss_known=True)
        d.rectangle((300, 40, 440, 200), fill=PLATE, outline=PLATE_EDGE)
        labels += [((40, 22), "JEDA  ·  PETA MAKAM"), ((310, 46), "Legenda"),
                   ((310, 64), "Terang = bersih"), ((310, 80), "Bara = belum bersih"),
                   ((310, 96), "Garis = terlihat"), ((310, 112), "Peti = harta"), ((310, 128), "Tengkorak = segel"),
                   ((310, 180), "M / Select: tutup")]
    return im, labels


def main():
    S = 2
    font = ImageFont.load_default(size=14)
    titles = {"A": "A. Rapikan gaya Isaac", "B": "B. Peta Lentera (rekomendasi)", "C": "C. Peta di layar jeda"}
    cols = []
    for st in "ABC":
        tiles = []
        for full in (False, True):
            im, labels = scene(st, full)
            im = im.resize((480 * S, 270 * S), Image.NEAREST)
            d = ImageDraw.Draw(im)
            for (x, y), t in labels: d.text((x * S, y * S), t, fill=BONE, font=font)
            tiles.append(im)
        cols.append((titles[st], tiles))
    pad, head = 16, 34
    W = 3 * 480 * S + 4 * pad
    Hh = head + 2 * 270 * S + 3 * pad + 20
    sheet = Image.new("RGB", (W, Hh), H("#1A1726"))
    d = ImageDraw.Draw(sheet)
    big = ImageFont.load_default(size=20)
    for i, (t, tiles) in enumerate(cols):
        x = pad + i * (480 * S + pad)
        d.text((x, 8), t, fill=GOLD, font=big)
        for j, tile in enumerate(tiles):
            y = head + pad + j * (270 * S + pad)
            sheet.paste(tile, (x, y))
            d.text((x + 6, y + 6 + 30), ["minimap (main)", "peta penuh"][j], fill=H("#8C7AC0"), font=font)
    sheet.save(OUT)
    # perbesar pojok minimap B saja untuk detail
    im, _ = scene("B", False)
    im.crop((380, 0, 480, 70)).resize((600, 420), Image.NEAREST).save(OUT.replace(".png", "_B_zoom.png"))


main()
