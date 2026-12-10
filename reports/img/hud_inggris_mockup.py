"""Mockup HUD bahasa Inggris + font piksel (10 Des 2026). Tiga arah: A Rapi, B Relikui Makam, C Lentera Diegetik.
Digambar di resolusi acuan HUD 480x270 (1 px HUD = 1 px sprite), lalu diperbesar untuk dilihat.
Jalankan: python reports/img/hud_inggris_mockup.py  ->  reports/img/hud-inggris-perbandingan.png"""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
CAP, UI, SK = ROOT / "Captures", ROOT / "Assets/Runecrypt/Art/UI", ROOT / "Assets/Runecrypt/Art/Skills"
OUT = Path(__file__).with_name("hud-inggris-perbandingan.png")

def hx(h, a=255): h = h.lstrip("#"); return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)
INK, BONE, BONE_D, GOLD, GOLD_D, AMBER = hx("#07060B"), hx("#D9D1BD"), hx("#8F8678"), hx("#FFCC66"), hx("#B9874A"), hx("#F2C27A")
RED, ORANGE, PURPLE, SEEN, DIM = hx("#E0474C"), hx("#FF8A3D"), hx("#544280"), hx("#8C7AC0"), hx("#3A2F55")

# ---------- font piksel ----------
SMALL = {  # "Lilin" 3x5, huruf kapital + angka
 "A":".#."+"#.#"+"###"+"#.#"+"#.#","B":"##.#.###.#.###.","C":".###..#..#...##","D":"##.#.##.##.###.","E":"####..##.#..###",
 "F":"####..##.#..#..","G":".###..#.##.#.##","H":"#.##.####.##.##","I":"###.#..#..#.###","J":"..#..#..##.#.#.",
 "K":"#.##.###.#.##.#","L":"#..#..#..#..###","M":["#...#","##.##","#.#.#","#...#","#...#"],"N":"##.#.##.##.##.#","O":".#.#.##.##.#.#.",
 "P":"##.#.###.#..#..","Q":".#.#.##.###..##","R":"##.#.###.#.##.#","S":".###...#...###.","T":"###.#..#..#..#.",
 "U":"#.##.##.##.####","V":"#.##.##.##.#.#.","W":["#...#","#...#","#.#.#","##.##","#...#"],"X":"#.##.#.#.#.##.#","Y":"#.##.#.#..#..#.",
 "Z":"###..#.#.#..###","0":"####.##.##.####","1":".#.##..#..#.###","2":"##...#.#.#..###","3":"##...#.#...###.",
 "4":"#.##.####..#..#","5":"####..##...###.","6":".###..####.####","7":"###..#.#..#..#.","8":"####.#####.####",
 "9":"####.####..###.","/":"..#..#.#.#..#..","-":"......###......"," ":"...............","·":".......#.......",
 ".":".............#.","'":".#..#..........",
}

LOW = {  # Lilin huruf kecil: x-height 4, ascender 1, ekor 2
 "a":["...",".##","#.#","#.#",".##","...","..."],"b":["#..","##.","#.#","#.#","##.","...","..."],
 "c":["...",".##","#..","#..",".##","...","..."],"d":["..#",".##","#.#","#.#",".##","...","..."],
 "e":["...",".#.","###","#..",".##","...","..."],"f":[".##","#..","##.","#..","#..","...","..."],
 "g":["...",".##","#.#","#.#",".##","..#","##."],"h":["#..","##.","#.#","#.#","#.#","...","..."],
 "i":["#",".","#","#","#",".","."],"j":[".#","..",".#",".#",".#",".#","#."],
 "k":["#..","#.#","##.","##.","#.#","...","..."],"l":["#","#","#","#","#",".","."],
 "m":[".....","####.","#.#.#","#.#.#","#.#.#",".....","....."],"n":["...","##.","#.#","#.#","#.#","...","..."],
 "o":["...",".#.","#.#","#.#",".#.","...","..."],"p":["...","##.","#.#","#.#","##.","#..","#.."],
 "q":["...",".##","#.#","#.#",".##","..#","..#"],"r":["...","#.#","##.","#..","#..","...","..."],
 "s":["...",".##","#..","..#","##.","...","..."],"t":[".#.","###",".#.",".#.",".##","...","..."],
 "u":["...","#.#","#.#","#.#",".##","...","..."],"v":["...","#.#","#.#","#.#",".#.","...","..."],
 "w":[".....","#...#","#.#.#","#.#.#",".#.#.",".....","....."],"x":["...","#.#",".#.",".#.","#.#","...","..."],
 "y":["...","#.#","#.#","#.#",".##","..#","##."],"z":["...","###","..#","#..","###","...","..."],
 ",":[".",".",".",".","#","#","."],":":[".","#",".",".","#",".","."],"[":["##","#.","#.","#.","##","..",".."],
 "]":["##",".#",".#",".#","##","..",".."],
}

BIG = {  # "Batu" 5x7, untuk judul
 "A":[".###.","#...#","#...#","#####","#...#","#...#","#...#"],"C":[".###.","#...#","#....","#....","#....","#...#",".###."],
 "D":["####.","#...#","#...#","#...#","#...#","#...#","####."],"E":["#####","#....","#....","####.","#....","#....","#####"],
 "H":["#...#","#...#","#...#","#####","#...#","#...#","#...#"],"I":["#####","..#..","..#..","..#..","..#..","..#..","#####"],
 "L":["#....","#....","#....","#....","#....","#....","#####"],"M":["#...#","##.##","#.#.#","#.#.#","#...#","#...#","#...#"],
 "O":[".###.","#...#","#...#","#...#","#...#","#...#",".###."],"R":["####.","#...#","#...#","####.","#.#..","#..#.","#...#"],
 "S":[".####","#....","#....",".###.","....#","....#","####."],"T":["#####","..#..","..#..","..#..","..#..","..#..","..#.."],
 "V":["#...#","#...#","#...#","#...#","#...#",".#.#.","..#.."],"W":["#...#","#...#","#...#","#.#.#","#.#.#","##.##","#...#"],
 " ":["...","...","...","...","...","...","..."],
}

BIG.update({
 "B":["####.","#...#","#...#","####.","#...#","#...#","####."],"F":["#####","#....","#....","####.","#....","#....","#...."],
 "G":[".###.","#...#","#....","#.###","#...#","#...#",".###."],"J":["..###","...#.","...#.","...#.","...#.","#..#.",".##.."],
 "K":["#...#","#..#.","#.#..","##...","#.#..","#..#.","#...#"],"N":["#...#","##..#","#.#.#","#..##","#...#","#...#","#...#"],
 "P":["####.","#...#","#...#","####.","#....","#....","#...."],"Q":[".###.","#...#","#...#","#...#","#.#.#","#..#.",".##.#"],
 "U":["#...#","#...#","#...#","#...#","#...#","#...#",".###."],"X":["#...#","#...#",".#.#.","..#..",".#.#.","#...#","#...#"],
 "Y":["#...#","#...#",".#.#.","..#..","..#..","..#..","..#.."],"Z":["#####","....#","...#.","..#..",".#...","#....","#####"],
})

assert all(len(v) == 15 for v in SMALL.values() if isinstance(v, str)), [k for k, v in SMALL.items() if isinstance(v, str) and len(v) != 15]
assert all(len(r) == len(v[0]) for v in BIG.values() for r in v)

def glyph_rows(ch, big):
    if big: return BIG[ch]
    if ch in LOW: return LOW[ch]
    s = SMALL[ch]
    return s if isinstance(s, list) else [s[i*3:i*3+3] for i in range(5)]  # M dan W lebar 5

def text_w(s, big=False, scale=1): return sum((len(glyph_rows(c, big)[0]) + 1) * scale for c in s) - scale

def draw_text(img, x, y, s, big=False, scale=1, top=BONE, bottom=None, ink=INK, shadow=True):
    """Huruf berlapis: tepi gelap 1 px (ink) + bayangan bawah, isi dua warna atas/bawah (efek pahatan)."""
    bottom = bottom or top
    pts = []
    cx = x
    for c in s:
        rows = glyph_rows(c, big)
        for r, row in enumerate(rows):
            col = top if r < (4 if big else 3) else bottom
            for k, v in enumerate(row):
                if v == "#":
                    for dy in range(scale):
                        for dx in range(scale): pts.append((cx + k*scale + dx, y + r*scale + dy, col))
        cx += (len(rows[0]) + 1) * scale
    px = img.load()
    W, H = img.size
    own = {(a, b) for a, b, _ in pts}
    if ink:
        for a, b, _ in pts:
            for dx, dy in ((1,0),(-1,0),(0,1),(0,-1),(1,1),(0,2) if shadow else (0,1)):
                q = (a+dx, b+dy)
                if q not in own and 0 <= q[0] < W and 0 <= q[1] < H: px[q] = ink
    for a, b, c in pts:
        if 0 <= a < W and 0 <= b < H: px[a, b] = c

# ---------- ornamen ----------
def rect(img, x, y, w, h, c): ImageDraw.Draw(img).rectangle([x, y, x+w-1, y+h-1], fill=c)

def candle(img, x, y, lit=True):
    rect(img, x-1, y+3, 5, 9, INK)               # tepi
    rect(img, x, y+4, 3, 7, BONE); rect(img, x+2, y+4, 1, 7, BONE_D)
    rect(img, x+1, y+3, 1, 1, INK)               # sumbu
    if lit:
        rect(img, x, y, 3, 3, ORANGE); rect(img, x+1, y-1, 1, 1, ORANGE); rect(img, x+1, y+1, 1, 2, GOLD)

SKULL = [".###.", "#####", "#.#.#", "#####", ".#.#."]
def skull(img, x, y, lit):
    px = img.load()
    body, eye = (BONE, RED) if lit else (DIM, INK)
    for r, row in enumerate(SKULL):
        for k, v in enumerate(row):
            px[x+k, y+r] = body if v == "#" else (eye if r == 2 and k in (1, 3) else px[x+k, y+r])
    for k in range(-1, 6): px[x+k, y-1] = INK if px[x+k, y-1][:3] != body[:3] else px[x+k, y-1]
    rect(img, x-1, y+5, 7, 1, INK)

def flourish(img, cx, y, half, color=GOLD_D):
    """Garis hias: wajik di tengah-tepi, garis 1 px bertepi gelap."""
    for side in (-1, 1):
        x0 = cx + side*8
        x1 = cx + side*(8 + half)
        a, b = sorted((x0, x1))
        rect(img, a, y-1, b-a+1, 3, INK); rect(img, a, y, b-a+1, 1, color)
        d = x1
        rect(img, d-2, y-2, 5, 5, INK); rect(img, d-1, y-1, 3, 3, color); img.load()[d, y] = GOLD

def lantern(img, x, y):
    """Lambang elemen pemain (api): lentera kecil 11x14."""
    rect(img, x+3, y, 5, 2, INK); rect(img, x+4, y, 3, 1, BONE_D)             # gantungan
    rect(img, x, y+2, 11, 12, INK)
    rect(img, x+1, y+3, 9, 1, BONE_D); rect(img, x+1, y+12, 9, 1, BONE_D)       # tutup dan alas
    rect(img, x+2, y+4, 7, 8, hx("#2A1A12"))
    rect(img, x+4, y+6, 3, 5, ORANGE); rect(img, x+5, y+5, 1, 1, ORANGE); rect(img, x+5, y+8, 1, 3, GOLD)
    rect(img, x+1, y+4, 1, 8, BONE_D); rect(img, x+9, y+4, 1, 8, BONE_D)

def bracket(img, x, y, w, h):
    """Sudut tulang di empat pojok minimap."""
    for (cx, cy, sx, sy) in ((x, y, 1, 1), (x+w-1, y, -1, 1), (x, y+h-1, 1, -1), (x+w-1, y+h-1, -1, -1)):
        for i in range(6):
            for (a, b) in ((cx+sx*i, cy), (cx, cy+sy*i)):
                rect(img, a-1, b-1, 3, 3, INK)
        for i in range(6):
            img.load()[cx+sx*i, cy] = BONE; img.load()[cx, cy+sy*i] = BONE
        rect(img, cx+sx*5-(1 if sx<0 else 0), cy-1 if sy>0 else cy, 2, 2, BONE)

def minimap(img, x, y):
    cells = {(1, 0): "cur", (0, 0): "seen", (2, 0): "seen", (1, 1): "lit", (1, 2): "seen"}
    for (cx, cy), st in cells.items():
        px_, py_ = x + cx*15, y + cy*10
        rect(img, px_-1, py_-1, 14, 9, INK)
        edge = {"cur": GOLD, "lit": AMBER, "seen": SEEN}[st]
        rect(img, px_, py_, 12, 7, edge)
        if st == "seen": rect(img, px_+1, py_+1, 10, 5, (0, 0, 0, 0)); ImageDraw.Draw(img).rectangle([px_+1, py_+1, px_+10, py_+5], fill=None)
        else: rect(img, px_+1, py_+1, 10, 5, GOLD_D)
    for (a, b, horiz) in (((0, 0), (1, 0), 1), ((1, 0), (2, 0), 1), ((1, 0), (1, 1), 0), ((1, 1), (1, 2), 0)):
        if horiz: rect(img, x + a[0]*15 + 12, y + a[1]*10 + 2, 3, 2, SEEN)
        else: rect(img, x + a[0]*15 + 5, y + a[1]*10 + 7, 2, 3, SEEN)
    rect(img, x+15+4, y+2, 4, 4, BONE); rect(img, x+15+5, y+3, 2, 2, RED)

def hearts(img, x, y, n=3):
    h = Image.open(UI / "hud_heart_full.png").convert("RGBA")
    for i in range(n): img.alpha_composite(h, (x + i*17, y))

def slot(img, x, y, icon, key, name, cd=0.0):
    img.alpha_composite(Image.open(UI / "hud_slot_frame.png").convert("RGBA"), (x, y))
    ic = Image.open(SK / icon).convert("RGBA").resize((16, 16), Image.NEAREST)
    img.alpha_composite(ic, (x+4, y+4))
    if cd: rect(img, x+2, y+2, 20, int(20*cd), (8, 6, 12, 170))
    # kunci di wajik kecil di pojok kiri atas slot
    rect(img, x-3, y-3, 9, 9, INK); rect(img, x-2, y-2, 7, 7, DIM)
    draw_text(img, x, y-1, key, top=GOLD, ink=None)
    draw_text(img, x + 12 - text_w(name)//2, y+27, name, top=BONE, bottom=BONE_D)  # rata tengah di bawah slot (user 10 Des)

def xp_wick(img, x, y, w, t):
    rect(img, x-1, y-1, w+2, 5, INK); rect(img, x, y, w, 3, DIM)
    f = int(w*t); rect(img, x, y, f, 3, GOLD_D); rect(img, x, y, f, 1, AMBER)
    rect(img, x+f-1, y-2, 3, 3, ORANGE); img.load()[x+f, y-3] = GOLD          # bara di ujung sumbu

def relic_row(img, x, y):
    for i, c in enumerate((hx("#7FC8F0"), ORANGE, hx("#B48CFF"))):
        rect(img, x + i*11 - 1, y-1, 10, 10, INK); rect(img, x + i*11, y, 8, 8, DIM)
        rect(img, x + i*11 + 2, y+2, 4, 4, c); img.load()[x + i*11 + 2, y+2] = BONE

# ---------- panel ----------
def base(name):
    im = Image.open(CAP / name).convert("RGBA")
    return im.resize((480, 270), Image.NEAREST)

def panel_a():
    im = base("hud_bersih_terang.png")
    hearts(im, 6, 5); draw_text(im, 7, 24, "ROOM 3/10")
    minimap(im, 434, 6)
    slot(im, 10, 230, "skill_disc_0.png", "Q", "EMBER DISC"); slot(im, 70, 230, "skill_bow_0.png", "E", "CINDER BOW", 0.5)
    t = "WAVE"; draw_text(im, 240 - text_w(t, True)//2, 40, t, big=True, top=GOLD, bottom=GOLD_D)
    t = "2 OF 3"; draw_text(im, 240 - text_w(t)//2, 50, t)
    draw_text(im, 476 - text_w("3MWW-Q7MF"), 262, "3MWW-Q7MF", top=PURPLE, ink=None)
    return im

def panel_b(room_card):
    im = base("hud_bersih_musuh.png" if room_card else "hud_bersih_terang.png")
    lantern(im, 5, 4); hearts(im, 20, 3)
    xp_wick(im, 21, 22, 48, 0.62); draw_text(im, 72, 21, "LV 2", top=AMBER, bottom=GOLD_D)
    relic_row(im, 21, 31)
    bracket(im, 427, 3, 50, 35); minimap(im, 432, 7)
    t = "ROOM 3/10"; draw_text(im, 452 - text_w(t)//2, 41, t)  # rata tengah di bawah minimap (user 10 Des)
    slot(im, 12, 228, "skill_disc_0.png", "Q", "EMBER DISC"); slot(im, 72, 228, "skill_bow_0.png", "E", "CINDER BOW", 0.5)
    draw_text(im, 476 - text_w("3MWW-Q7MF"), 262, "3MWW-Q7MF", top=DIM, ink=None)
    if room_card:
        t = "ROOM III"; w = text_w(t, True, 2)
        draw_text(im, 240 - w//2, 36, t, big=True, scale=2, top=AMBER, bottom=GOLD_D)
        flourish(im, 240, 56, w//2 + 2)
        candle(im, 240 - w//2 - 30, 38); candle(im, 240 + w//2 + 27, 38)
        s = "GALLERY OF GRAVES"; draw_text(im, 240 - text_w(s)//2, 62, s, top=BONE, bottom=BONE_D)
    else:
        t = "WAVE II"; w = text_w(t, True, 2)
        draw_text(im, 240 - w//2, 36, t, big=True, scale=2, top=GOLD, bottom=GOLD_D)
        for i in range(3): skull(im, 240 - 14 + i*10, 56, i < 2)
    return im

def panel_c():
    im = base("hud_bersih_musuh.png")
    for i in range(3): candle(im, 10 + i*8, 8, lit=i < 2)          # nyawa = lilin
    t = "WAVE II"; draw_text(im, 240 - text_w(t, True)//2, 14, t, big=True, top=GOLD, bottom=GOLD_D)
    for i in range(3): skull(im, 240 - 14 + i*10, 25, i < 2)
    minimap(im, 434, 6)
    for i, ic in enumerate(("skill_disc_0.png", "skill_bow_0.png")):
        x = 212 + i*36; y = 236
        ImageDraw.Draw(im).ellipse([x-1, y-1, x+20, y+20], fill=INK); ImageDraw.Draw(im).ellipse([x, y, x+19, y+19], fill=DIM)
        im.alpha_composite(Image.open(SK / ic).convert("RGBA").resize((16, 16), Image.NEAREST), (x+2, y+2))
        draw_text(im, x+8, y+22, "QE"[i], top=GOLD)
    return im

def labelled(im, title, scale=2):
    big = im.resize((im.width*scale, im.height*scale), Image.NEAREST).convert("RGB")
    out = Image.new("RGB", (big.width, big.height + 34), (20, 18, 28))
    out.paste(big, (0, 34))
    try: f = ImageFont.truetype("arial.ttf", 18)
    except OSError: f = ImageFont.load_default()
    ImageDraw.Draw(out).text((10, 7), title, fill=(235, 225, 205), font=f)
    return out

def zoom_strip():
    im = Image.new("RGBA", (240, 70), hx("#141018"))
    t = "ROOM III"; w = text_w(t, True, 2)
    draw_text(im, 120 - w//2, 6, t, big=True, scale=2, top=AMBER, bottom=GOLD_D)
    flourish(im, 120, 26, w//2 + 2); candle(im, 120 - w//2 - 30, 8); candle(im, 120 + w//2 + 27, 8)
    s = "GALLERY OF GRAVES"; draw_text(im, 120 - text_w(s)//2, 32, s, top=BONE, bottom=BONE_D)
    t = "CLEARED"; draw_text(im, 120 - text_w(t, True)//2, 50, t, big=True, top=AMBER, bottom=GOLD_D)
    for side in (-1, 1): candle(im, 120 + side*30 - 1, 49)
    return im

# ---------- contoh akhir B (10 Des 2026) ----------
LANTERN = [  # 12x16; b tulang, d tulang gelap, g kaca gelap, o jingga, y kuning
 "....dddd....","....d..d....","..bbbbbbbb..",".dddddddddd.",".b.gggggg.b.",".b.gg.ogg.b.",".b.g.oyog.b.",
 ".b.goyyog.b.",".b.goyyyo.b.",".b.gooyoo.b.",".b.ggoogg.b.",".b.gggggg.b.",".dddddddddd.","..bbbbbbbb..","...dddddd...","............"]
def sprite(img, x, y, rows, pal):
    px = img.load(); pts = [(x+k, y+r, pal[v]) for r, row in enumerate(rows) for k, v in enumerate(row) if v in pal]
    own = {(a, b) for a, b, _ in pts}
    for a, b, _ in pts:
        for dx, dy in ((1,0),(-1,0),(0,1),(0,-1)):
            if (a+dx, b+dy) not in own: px[a+dx, b+dy] = INK
    for a, b, c in pts: px[a, b] = c

def lantern2(img, x, y):
    sprite(img, x, y, LANTERN, {"b": BONE, "d": BONE_D, "g": hx("#2A1A12"), "o": ORANGE, "y": GOLD})

def top_left(img, x0=0):
    lantern2(img, 4, 3); hearts(img, 20, 3)
    xp_wick(img, 21, 22, 48, 0.62); draw_text(img, 72, 21, "LV 2", top=AMBER, bottom=GOLD_D)
    relic_row(img, 21, 31)

def hud_b(im, faded=False):
    if faded:
        layer = Image.new("RGBA", im.size, (0, 0, 0, 0)); top_left(layer)
        a = layer.split()[3].point(lambda v: int(v * 0.4)); layer.putalpha(a); im.alpha_composite(layer)
    else: top_left(im)
    bracket(im, 427, 3, 50, 35); minimap(im, 432, 7)
    t = "ROOM 3/10"; draw_text(im, 452 - text_w(t)//2, 41, t)
    slot(im, 12, 228, "skill_disc_0.png", "Q", "EMBER DISC"); slot(im, 72, 228, "skill_bow_0.png", "E", "CINDER BOW", 0.5)
    draw_text(im, 476 - text_w("3MWW-Q7MF"), 262, "3MWW-Q7MF", top=DIM, ink=None)

def room_card(im, cx, y):
    t = "ROOM III"; w = text_w(t, True, 2)
    draw_text(im, cx - w//2, y, t, big=True, scale=2, top=AMBER, bottom=GOLD_D)
    flourish(im, cx, y + 20, w//2 + 2); candle(im, cx - w//2 - 30, y + 2); candle(im, cx + w//2 + 27, y + 2)
    s_ = "GALLERY OF GRAVES"; draw_text(im, cx - text_w(s_)//2, y + 26, s_, top=BONE, bottom=BONE_D)

def wave_banner(im, cx, y):
    t = "WAVE II"; w = text_w(t, True, 2)
    draw_text(im, cx - w//2, y, t, big=True, scale=2, top=GOLD, bottom=GOLD_D)
    for i in range(3): skull(im, cx - 14 + i*10, y + 20, i < 2)

def cleared(im, cx, y):
    t = "CLEARED"; draw_text(im, cx - text_w(t, True)//2, y, t, big=True, top=AMBER, bottom=GOLD_D)
    for side in (-1, 1): candle(im, cx + side*30 - 1, y - 1)

def item_card(im, x, y):
    w, h = 104, 44
    rect(im, x-1, y-1, w+2, h+2, INK); rect(im, x, y, w, h, hx("#0E0C16", 235)); rect(im, x, y, w, 1, ORANGE)
    draw_text(im, x+5, y+5, "EMBER DISC", big=True, top=AMBER, bottom=GOLD_D)
    draw_text(im, x+5, y+15, "SKILL", top=SEEN)
    draw_text(im, x+5, y+23, "throw a burning disc that", top=BONE, bottom=BONE_D)
    draw_text(im, x+5, y+31, "returns to your hand", top=BONE, bottom=BONE_D)
    draw_text(im, x+w-5-text_w("[F] TAKE"), y+h-7, "[F] TAKE", top=GOLD)

def wall_writing(im, cx, y):
    for i, line in enumerate(("Muridku, kalau kau membaca ini,", "baramu masih hidup.")):
        draw_text(im, cx - text_w(line)//2, y + i*9, line, top=hx("#FFE296"), bottom=AMBER)

def final_sheet():
    a = base("hud_bersih_musuh.png"); hud_b(a); room_card(a, 240, 36)
    b = base("hud_bersih_terang.png")
    pl = b.crop((228, 186, 252, 214)); b.alpha_composite(pl, (26, 2))   # pemain berjalan ke bawah HUD kiri atas
    hud_b(b, faded=True); wave_banner(b, 240, 36)
    z = Image.new("RGBA", (320, 112), hx("#141018"))
    room_card(z, 80, 6); wave_banner(z, 80, 52); cleared(z, 80, 92)
    item_card(z, 196, 6); wall_writing(z, 248, 72)
    draw_text(z, 248 - text_w("TULISAN DINDING:")//2, 60, "TULISAN DINDING:", top=DIM, ink=None)
    panels = [labelled(a, "Masuk ruangan baru: kartu ROOM III + nama ruangan, lilin menyala (ruang gelap, musuh bermata merah)"),
              labelled(b, "Gelombang dimulai di ruang terang; HUD kiri atas memudar 40% karena pemain di belakangnya"),
              labelled(z, "Zoom 3x: kartu ruangan, WAVE II, CLEARED, kartu item (huruf kecil Lilin), tulisan dinding", 3)]
    W = max(p.width for p in panels); H = sum(p.height for p in panels) + 8*len(panels)
    sheet = Image.new("RGB", (W, H), (12, 10, 16)); yy = 0
    for p in panels: sheet.paste(p, (0, yy)); yy += p.height + 8
    out = OUT.with_name("hud-relikui-makam.png"); sheet.save(out); print("->", out, sheet.size)

if __name__ == "__main__":
    final_sheet()
    panels = [labelled(panel_a(), "A. Rapi: tata letak lama, hanya font piksel dan tepi gelap"),
              labelled(panel_b(True), "B. Relikui Makam (rekomendasi): kartu masuk ruangan, lentera, sumbu XP, relic, sudut tulang"),
              labelled(panel_b(False), "B. Relikui Makam: banner gelombang di ruangan terang, tengkorak penanda"),
              labelled(panel_c(), "C. Lentera Diegetik: nyawa berupa lilin, skill di tengah bawah, tanpa angka ruang"),
              labelled(zoom_strip(), "Zoom 4x: kartu masuk ruangan dan CLEARED (font Batu 5x7 dan Lilin 3x5)", 4)]
    W = max(p.width for p in panels); H = sum(p.height for p in panels) + 8*len(panels)
    sheet = Image.new("RGB", (W, H), (12, 10, 16)); y = 0
    for p in panels: sheet.paste(p, (0, y)); y += p.height + 8
    sheet.save(OUT); print("->", OUT, sheet.size)
