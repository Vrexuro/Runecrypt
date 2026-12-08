"""Mockup perbandingan latar peta: solid (sekarang), tanpa latar, dan latar tipis. Di atas screenshot Play Mode asli.

Pemakaian: python -I reports/img/peta_transparan_mockup.py <screenshot.png> <out.png>
Mata musuh di bawah peta ditambahkan untuk ilustrasi.
"""
import sys
from PIL import Image, ImageDraw, ImageFont

SRC, OUT = sys.argv[1], sys.argv[2]
S = 2  # piksel acuan HUD 480x270 -> 960x540
H = lambda h, a=255: tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (a,)
PLATE, EDGE, SEEN, LIT, LIT_E, GOLD, RED, BONE, DIM, INK = (H("#0E0C16"), H("#3A2F55"), H("#8C7AC0"), H("#B9874A"),
    H("#F2C27A"), H("#FFCC66"), H("#E0474C"), H("#D9D1BD"), H("#6E2A30"), H("#07060B"))
ROOMS = {(3, 3): "cur", (3, 4): "seen", (3, 2): "seen", (4, 3): "treasure", (4, 1): "boss"}
CHEST = ["01110", "11111", "10101", "11111", "11111"]
SKULL = ["01110", "11111", "10101", "01110", "01010"]


def base():
    im = Image.open(SRC).convert("RGB")
    d = ImageDraw.Draw(im)
    w, h = im.size
    patch = im.crop((int(w * 0.40), int(h * 0.02), int(w * 0.65), int(h * 0.33))).resize((w - int(w * 0.75), int(h * 0.33)))
    im.paste(patch, (int(w * 0.75), 0))  # tutup minimap lama dengan potongan lantai gelap dari screenshot yang sama
    return im.resize((480 * S, 270 * S), Image.LANCZOS).convert("RGBA")


def eyes(d, pts):
    for x, y in pts:
        d.ellipse(((x - 3) * S, (y - 3) * S, (x + 7) * S, (y + 5) * S), fill=RED[:3] + (45,))  # pendar
        for dx in (0, 3):
            d.rectangle(((x + dx) * S, y * S, (x + dx + 2) * S - 1, (y + 2) * S - 1), fill=RED)


def rect(d, x, y, w, h, col):
    d.rectangle((x * S, y * S, (x + w) * S - 1, (y + h) * S - 1), fill=col)


def stamp(d, x, y, rows, col):
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch == "1": rect(d, x + i, y + j, 1, 1, col)


def draw_map(d, ox, oy, cw, ch, gap, ink):
    """ox, oy = pojok kiri atas grid 7x7 (acuan px). ink = garis gelap 1 px di luar kotak (untuk varian transparan)."""
    pos = lambda c: (ox + c[0] * (cw + gap), oy + (6 - c[1]) * (ch + gap))
    for a, b in [((3, 3), (3, 4)), ((3, 3), (3, 2)), ((3, 3), (4, 3))]:
        (x0, y0), (x1, y1) = pos(a), pos(b)
        if y0 == y1:
            if ink: rect(d, x0 + cw, y0 + ch // 2 - 2, gap, 4, INK)
            rect(d, x0 + cw, y0 + ch // 2 - 1, gap, 2, SEEN)
        else:
            top = min(y0, y1) + ch
            if ink: rect(d, x0 + cw // 2 - 2, top, 4, gap, INK)
            rect(d, x0 + cw // 2 - 1, top, 2, gap, SEEN)
    for c, kind in ROOMS.items():
        x, y = pos(c)
        if ink: rect(d, x - 1, y - 1, cw + 2, ch + 2, INK)
        if kind == "boss":
            for i in range(cw):
                for j in (0, ch - 1):
                    if (i + j) % 2 == 0: rect(d, x + i, y + j, 1, 1, DIM)
            for j in range(ch):
                for i in (0, cw - 1):
                    if (i + j) % 2 == 0: rect(d, x + i, y + j, 1, 1, DIM)
            stamp(d, x + (cw - 5) // 2, y + (ch - 5) // 2, SKULL, RED[:3] + (150,))
            continue
        frame = GOLD if kind == "cur" else SEEN
        rect(d, x, y, cw, ch, frame)
        inner = LIT if kind == "cur" else (INK if ink else PLATE)
        if ink and kind != "cur": inner = (0, 0, 0, 0)
        d.rectangle(((x + 1) * S, (y + 1) * S, (x + cw - 1) * S - 1, (y + ch - 1) * S - 1), fill=inner)
        if kind == "treasure": stamp(d, x + (cw - 5) // 2, y + (ch - 5) // 2, CHEST, GOLD)
        if kind == "cur":
            px, py = x + cw // 2 - 2, y + ch // 2 - 2
            rect(d, px, py, 4, 4, BONE); rect(d, px + 1, py + 1, 2, 2, RED)


def tile(variant, full):
    im = base()
    over = Image.new("RGBA", im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(over)
    if not full:
        x0, y0, w, h = 480 - 4 - 113, 4, 113, 74
        eyes(d, [(400, 30), (440, 55), (420, 66)])  # musuh di balik minimap
        im = Image.alpha_composite(im, over)
        over = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(over)
        if variant == "solid": rect(d, x0, y0, w, h, EDGE); rect(d, x0 + 1, y0 + 1, w - 2, h - 2, PLATE)
        if variant == "tipis": rect(d, x0, y0, w, h, EDGE[:3] + (160,)); rect(d, x0 + 1, y0 + 1, w - 2, h - 2, PLATE[:3] + (110,))
        im = Image.alpha_composite(im, over)
        over = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(over)
        draw_map(d, x0 + 4, y0 + 4, 12, 7, 3, ink=variant != "solid")
    else:
        eyes(d, [(200, 110), (300, 150), (250, 175), (330, 95)])  # musuh di balik peta penuh
        im = Image.alpha_composite(im, over)
        over = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(over)
        cw, ch, gap = 24, 15, 8
        gw, gh = 7 * (cw + gap) - gap, 7 * (ch + gap) - gap
        ox, oy = 240 - gw // 2, 135 - gh // 2 + 8
        if variant == "solid":
            rect(d, 0, 0, 480, 270, (0, 0, 0, 178))
            rect(d, ox - 9, oy - 11, gw + 18, gh + 38, EDGE); rect(d, ox - 8, oy - 10, gw + 16, gh + 36, PLATE)
        elif variant == "tipis":
            rect(d, 0, 0, 480, 270, (0, 0, 0, 70))
        im = Image.alpha_composite(im, over)
        over = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(over)
        draw_map(d, ox, oy, cw, ch, gap, ink=variant != "solid")
    return Image.alpha_composite(im, over).convert("RGB")


titles = {"solid": "1. Sekarang: latar solid", "tanpa": "2. Tanpa latar (gaya Diablo II)", "tipis": "3. Latar tipis tembus pandang"}
pad, head = 16, 40
sheet = Image.new("RGB", (3 * 480 * S + 4 * pad, head + 2 * 270 * S + 3 * pad + 30), (26, 23, 38))
d = ImageDraw.Draw(sheet)
big, small = ImageFont.load_default(size=24), ImageFont.load_default(size=16)
for i, v in enumerate(titles):
    x = pad + i * (480 * S + pad)
    d.text((x, 10), titles[v], fill=GOLD[:3], font=big)
    for j, full in enumerate((False, True)):
        y = head + pad + j * (270 * S + pad)
        sheet.paste(tile(v, full), (x, y))
        d.text((x + 8, y + 120), ["minimap", "peta penuh (Tab ditahan)"][j], fill=SEEN[:3], font=small)
d.text((pad, sheet.height - 26), "Mockup di atas screenshot Play Mode; mata merah musuh di balik peta ditambahkan untuk ilustrasi.", fill=BONE[:3], font=small)
sheet.save(OUT)
print(OUT)
