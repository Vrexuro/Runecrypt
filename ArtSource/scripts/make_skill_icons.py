"""Lima ikon skill 16x16 (spec Pickup §5.7) dari konsep terpilih di ArtSource/concepts/skill_icons/.

Pemakaian: python ArtSource/scripts/make_skill_icons.py
Menimpa Assets/Runecrypt/Art/Skills/skill_{disc,scythe,bow,star,dragon}_0.png (nama tetap, referensi aset aman).

Dirapikan sebagai satu set:
- gradasi api sama untuk semua ikon: jingga #FF8A3D -> kuning #FFCC66 -> putih hangat #FFE296;
- garis luar 1 px #1A1420: piksel transparan yang menyentuh isi berwarna menjadi garis, dan isi di tepi gambar
  juga menjadi garis, jadi tepi luar setiap bentuk selalu gelap;
- merah mata musuh #E0474C tidak dipakai (jejak cakram/meteor jadi jingga, mulut naga jadi ungu gelap).
Cahaya dari kiri atas mengikuti konsep (kilau kuning/putih di sisi kiri atas tiap bentuk).
"""
from pathlib import Path

from PIL import Image

OUT = Path(__file__).resolve().parents[2] / "Assets/Runecrypt/Art/Skills"

PALETTE = {
    "#": "#1A1420",  # garis
    "a": "#FF8A3D",  # api jingga
    "b": "#FFCC66",  # api kuning
    "c": "#FFE296",  # putih hangat (kilau)
    "e": "#D9D1BD",  # tulang / tali busur
    "f": "#544280",  # ungu gelap (kayu busur, mulut naga)
}

# Grid dari konsep (huruf d = merah lama sudah diganti).
ICONS = {
    # Cakram Bara B: cakram miring melesat dengan jejak putar.
    "disc": [
        "................",
        "................",
        "................",
        "................",
        ".........##.....",
        ".########bb###..",
        "#aaaaabbbbbbbb#.",
        "#####bbbccccbbb#",
        "aaaaaabbccccbbb#",
        "######bbbbbbbb#.",
        ".#aaaa###bb###..",
        "..####...##.....",
        "................",
        "................",
        "................",
        "................",
    ],
    # Sabit Bara A: bulan sabit api menghadap kanan dengan serpih tulang/es.
    "scythe": [
        "................",
        "....######......",
        "...#aaaaab#...#.",
        "....####abb#.#e#",
        "........#bbc#.#.",
        "........#bbcc#.#",
        ".........#bcc##e",
        ".........#bcc#.#",
        ".........#bcc#..",
        ".........#bcc#..",
        "........#bbcc#..",
        "........#bbc#.#.",
        "....####abb#.#e#",
        "...#aaaaab#...#.",
        "....######......",
        "................",
    ],
    # Busur Arang B: busur ditarik (tali V) dengan panah mendatar menyala.
    "bow": [
        "................",
        ".........#......",
        "........#f#.....",
        ".......#f#e#....",
        "......#f#.#e#...",
        ".....#ff#.#e#...",
        ".....#f#...#e##.",
        "...##f######e#b#",
        "..#aaaaaaaaaacab",
        "...##f######e#b#",
        ".....#f#...#e##.",
        ".....#ff#.#e#...",
        "......#f#.#e#...",
        ".......#f#e#....",
        "........#f#.....",
        ".........#......",
    ],
    # Bintang Runtuh A: meteor jatuh diagonal ke target putus-putus.
    "star": [
        "............#aa#",
        "...........#aba#",
        "..........#aba#.",
        ".........#aba#..",
        "........#aba#...",
        ".....###aba#....",
        "....#bbbba#.....",
        "...#bbcbb#......",
        "...#bcccb#......",
        "...#bbcbb#......",
        "....#bbb#.......",
        ".....###........",
        ".#.........#....",
        "#a##.#.#.##a#...",
        ".##a#a#a#a##....",
        "...#.#.#.#......",
    ],
    # Naga Timur H: siluet naga tribal, kepala ke kanan, rahang bertaring terbuka, tanduk, surai berduri, tubuh C.
    "dragon": [
        ".#a#.#.#e#......",
        "#aa##a##ee##....",
        "aaa#aa#aaaaa#...",
        "#aaaaaaabbaaa##.",
        ".#aaaaabbcaaaaa#",
        "#aaabaaaaaaaaaaa",
        "aaabaaaaaafffff#",
        "#aabaaaaafcfcf#.",
        ".#abaaa#aaaaaaa#",
        ".#abaa#.#######.",
        "#aabaa#.........",
        "#aaabaa##...#...",
        ".#aaabbaa###a#..",
        "..#aaaabbbaaa#..",
        "...##aaaaaaa#...",
        ".....#######....",
    ],
}


def outlined(rows):
    """Tepi luar setiap bentuk jadi garis #: isi di tepi gambar diganti, celah yang menyentuh isi diisi garis."""
    g = [list(r) for r in rows]
    h, w = len(g), len(g[0])

    def color(x, y):
        return 0 <= x < w and 0 <= y < h and g[y][x] not in ".#"

    for y in range(h):
        for x in range(w):
            if g[y][x] not in ".#" and (x in (0, w - 1) or y in (0, h - 1)):
                g[y][x] = "#"
    grow = [(x, y) for y in range(h) for x in range(w)
            if g[y][x] == "." and any(color(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
    for x, y in grow:
        g[y][x] = "#"
    return ["".join(r) for r in g]


def render(rows):
    assert len(rows) == 16 and all(len(r) == 16 for r in rows), rows
    img = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch != ".":
                rgb = Image.new("RGB", (1, 1), PALETTE[ch]).getpixel((0, 0))
                img.putpixel((x, y), rgb + (255,))
    return img


def check(name, img):
    px = img.load()
    for y in range(16):
        for x in range(16):
            if px[x, y][3] == 0:
                continue
            edge = any(not (0 <= x + dx < 16 and 0 <= y + dy < 16) or px[x + dx, y + dy][3] == 0
                       for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            assert not edge or px[x, y][:3] == (0x1A, 0x14, 0x20), f"{name}: tepi ({x},{y}) bukan garis"
            assert px[x, y][:3] != (0xE0, 0x47, 0x4C), f"{name}: merah mata musuh"


if __name__ == "__main__":
    for name, rows in ICONS.items():
        img = render(outlined(rows))
        check(name, img)
        img.save(OUT / f"skill_{name}_0.png")
        print(f"[ikon] skill_{name}_0.png")
