"""Musik Runecrypt: tujuh lagu berlapis (desain 2026-12-16-m5c1-audio-design.md §4).

    python ArtSource/scripts/make_music.py ArtSource/cc0_raw Assets/Runecrypt/Audio/Music
    python ArtSource/scripts/make_music.py --check Assets/Runecrypt/Audio/Music
    python ArtSource/scripts/make_music.py --preview Assets/Runecrypt/Audio/Music ArtSource/prototype/music_preview

Lagu orisinal, D Phrygian, motif sang guru D-Eb-A. Dimainkan rekaman instrumen CC0 (VSCO-2-CE dan VCSL, Versilian
Studios) ditambah dengung dan paduan suara sintesis. Satu berkas per lapisan; semua lapisan satu lagu sama panjang.
"""
import sys
from pathlib import Path

import numpy as np
from scipy.ndimage import maximum_filter1d, uniform_filter1d

import make_music_samples as ms
from make_music_samples import SR, Recorded, Stem, choir_loop, env, lowpass, lufs, read, rng, tab_loop, write

PHRYGIAN, MAJOR = {2, 3, 5, 7, 9, 10, 0}, {2, 4, 6, 7, 9, 11, 1}
# nama: bpm, birama, keras campuran penuh, lapisan, tangga nada (None = kunci sengaja berpindah)
SONGS = {
    "title": (60, 16, -24, ["main"], PHRYGIAN),
    "crypt": (120, 32, -19, ["explore_a", "explore_b", "explore_c", "drums", "strings"], PHRYGIAN),
    "guardian": (120, 32, -18, ["base", "phase"], PHRYGIAN),
    "extinguisher": (132, 32, -17, ["base", "cello", "organ", "theme", "heart"], None),
    "keeper": (80, 16, -18, ["base", "cello", "drums", "theme"], PHRYGIAN),
    "dawn": (72, 12, -18, ["main"], MAJOR),
    "fallen": (40, 1, -20, ["main"], PHRYGIAN),  # 6 dtk
}
EXPLORE = -24
samples = lambda song: round(SONGS[song][1] * 4 * 60 / SONGS[song][0] * SR)


# ---------- pemeriksaan ----------
def key_share(x, scale):
    p = np.abs(np.fft.rfft(x.mean(0))) ** 2
    f = np.fft.rfftfreq(x.shape[1], 1 / SR)
    use = (f > 60) & (f < 1000)
    pc = np.round(69 + 12 * np.log2(f[use] / 440)).astype(int) % 12
    return p[use][np.isin(pc, list(scale))].sum() / p[use].sum()


def check(folder):
    bad, total = [], 0
    for song, (_, _, target, layers, scale) in SONGS.items():
        files = {k: Path(folder) / f"{song}_{k}.ogg" for k in layers}
        lost = [p.name for p in files.values() if not p.exists()]
        if lost:
            bad.append(f"{song}: tidak ada {lost}")
            continue
        total += sum(p.stat().st_size for p in files.values())
        x = {k: read(p) for k, p in files.items()}
        n = samples(song)
        wrong = {k: v.shape[1] for k, v in x.items() if v.shape[1] != n}
        if wrong:
            bad.append(f"{song}: panjang {wrong}, seharusnya {n}")
            continue
        explore = [k for k in layers if k.startswith("explore")]
        mixes = {k: sum(v for j, v in x.items() if j == k or j not in explore) for k in explore} or {"penuh": sum(x.values())}
        for k, m in mixes.items():
            peak, loud = np.abs(m).max(), lufs(m)
            # gendang tidak bernada murni, jadi kunci dinilai tanpa lapisan "drums"
            share = key_share(m - x.get("drums", 0), scale) if scale else 1
            print(f"{song:13s} {k:10s} {n / SR:5.1f} dtk {loud:6.1f} LUFS puncak {peak:.2f} kunci {share:.0%}")
            # sambungan masuk dan keluar loop tidak boleh lebih tajam dari isi lagunya
            jump, inside = np.abs(m[:, 0] - m[:, -1]).max(), np.abs(np.diff(m)).max()
            for fail, why in ((peak >= .95, f"puncak {peak:.2f}"), (share < .82, f"kunci {share:.0%}"),
                              (jump > inside, f"sambungan {jump:.3f} > {inside:.3f}"),
                              (abs(loud - target) > (.5 if k in ("penuh", "explore_a") else 1), f"keras {loud:.1f}, seharusnya {target}")):
                if fail:
                    bad.append(f"{song}/{k}: {why}")
        for k in explore:
            if abs(lufs(x[k]) - EXPLORE) > .5:
                bad.append(f"{song}/{k}: eksplorasi {lufs(x[k]):.1f} LUFS")
    print(f"total {total / 1e6:.1f} MB")
    if total > 25e6:
        bad.append("melebihi 25 MB")
    assert not bad, "\n" + "\n".join(bad)


# ---------- alat susun ----------
def drone(s, notes, wet=.1):
    """notes: (nada, volume, gelombang naik-turun per loop)."""
    t = np.arange(s.n) / s.n
    for m, g, cyc in notes:
        s.add(0, tab_loop(m, s.n) * (.7 + .3 * np.sin(2 * np.pi * cyc * t + m)), g, human=0, wet=wet)


def voices(s, notes, cyc):
    t = np.arange(s.n) / s.n
    for m, g in notes:
        s.add(0, choir_loop(m, s.n) * (.5 - .5 * np.cos(2 * np.pi * cyc * t)), g, human=0, wet=.6)


def choir(s, b, chords, g):
    """Paduan suara yang berganti akor; tiap akor masuk dan keluar pelan."""
    for at, d, notes in chords:
        n = int((d * b + 2) * SR)
        for i, m in enumerate(notes):
            s.add(at * b, choir_loop(m, n) * env(n, 2, 2.5), g, (i - 1) * .4, .6, 0)


def chords(s, o, b, rows, v=.34, g=.62, a=1.6, wet=.5):
    for at, d, notes in rows:
        for i, m in enumerate(notes):
            s.add(at * b + i * .12, o.sus(m, d * b, v, a), g, (i - 1) * .35, wet, .03)


def bells(s, o, b, rows, g=.55, pan=.25):
    for at, m, v in rows:
        s.add(at * b, o.bell(m, v), g, pan, .8, .02)


def organ(s, o, b, rows, v=.7):
    for at, d, notes in rows:
        for i, m in enumerate(notes):
            s.add(at * b, o.organ(m, d * b, v), .5 if m < 48 else .34, (i - 2) * .2, .3, .004)


def melody(s, o, b, rows, v, octaves=((0, .75, .3), (-12, .7, -.3)), a=.06, trem=False):
    for at, m, d in rows:
        for up, g, p in octaves:
            x = o.trem(m + up, d * b, v) if trem else o.sus(m + up, d * b, v, a)
            s.add(at * b, x, g, p, .42, .008)


# ---------- lagu ----------
def title(o):
    s, b = Stem(64), 1.
    drone(s, ((26, .5, 3), (38, .5, 5), (45, .2, 2)))
    rows = [(0, 12, (50, 57, 62)), (12, 8, (51, 58, 63)), (20, 12, (50, 57, 65)), (32, 8, (46, 53, 62)),
            (40, 8, (48, 55, 63)), (48, 8, (45, 52, 60)), (56, 8, (50, 57, 62))]
    choir(s, b, rows, .30)
    chords(s, o, b, rows[2:], .3, .45)
    bells(s, o, b, [(2, 74, .8), (4, 75, .7), (6, 69, .8), (14, 70, .5), (22, 74, .8), (24, 75, .7), (26, 69, .8), (28, 65, .5),
                    (34, 74, .7), (36, 77, .6), (38, 75, .7), (42, 72, .6), (50, 69, .6), (56, 62, .9), (58, 63, .7), (60, 57, .9)])
    melody(s, o, b, ((32, 62, 4), (36, 65, 4), (40, 63, 6), (46, 60, 2), (48, 57, 8)), .42, ((0, .55, .2),), .8)
    return {"main": s.mix()}


def explore_a(o):
    s, b = Stem(64), .5
    drone(s, ((26, .55, 4), (38, .6, 6), (45, .22, 10)))
    voices(s, ((50, .30), (57, .22)), 4)
    chords(s, o, b, [(0, 16, (50, 57, 65)), (16, 16, (51, 58, 67)), (32, 16, (50, 57, 62, 65)), (48, 8, (48, 55, 63)), (56, 8, (45, 51, 57, 63)),
                     (64, 16, (46, 53, 62)), (80, 16, (48, 55, 63)), (96, 16, (43, 50, 58, 62)), (112, 8, (51, 58, 67)), (120, 8, (45, 52, 57, 60))])
    bells(s, o, b, [(4, 74, .8), (8, 75, .6), (12, 69, .7), (36, 74, .7), (40, 75, .6), (44, 69, .65), (54, 70, .5),
                    (70, 77, .6), (76, 74, .5), (86, 75, .6), (92, 72, .5), (104, 70, .5), (116, 67, .5), (122, 69, .7)])
    return s.mix()


def explore_b(o):
    """Tanpa lonceng: viola berjalan sendiri di atas dengung."""
    s, b = Stem(64), .5
    drone(s, ((26, .55, 3), (38, .55, 5)))
    voices(s, ((45, .26), (53, .14)), 3)
    chords(s, o, b, [(0, 32, (38, 45)), (32, 16, (39, 46)), (48, 16, (38, 45)), (64, 32, (43, 50)), (96, 16, (39, 46)), (112, 16, (45, 52))], .3, .5)
    melody(s, o, b, ((8, 62, 6), (14, 63, 6), (20, 57, 10), (34, 58, 4), (38, 60, 4), (42, 58, 4), (46, 57, 10), (68, 67, 6), (74, 65, 4),
                     (78, 62, 8), (92, 63, 4), (96, 65, 4), (100, 63, 6), (106, 58, 5), (112, 57, 12)), .42, ((0, .85, .25),), .7)
    return s.mix()


def explore_c(o):
    """Paling kosong: dengung, paduan suara, dan lonceng rendah yang jarang."""
    s, b = Stem(64), .5
    drone(s, ((26, .7, 3), (38, .45, 4), (33, .2, 5)))
    choir(s, b, [(0, 24, (50, 57)), (32, 24, (51, 58)), (64, 24, (45, 53)), (96, 24, (48, 55))], .30)
    bells(s, o, b, ((6, 50, .9), (38, 51, .8), (60, 45, .9), (70, 50, .8), (102, 48, .7), (118, 45, .9)), .7, 0)
    return s.mix()


OSTI_A, OSTI_B = (38, 38, 45, 38, 39, 38, 45, 44), (38, 38, 45, 38, 39, 38, 36, 38)


def drums(s, o, b, bars, hits, fill, frame, every=2, g=.62):
    for bar in range(bars):
        t = bar * 4 * b
        for p, v in (fill if bar % 4 == 3 else hits):
            s.add(t + p * b, o.drum("big", v + rng.normal(0, .04)), g, -.1, .3, .004)
        for p, v in frame:
            s.add(t + p * b, o.drum("frame", max(.1, v + rng.normal(0, .04))), .7, .4, .3, .004)
        if bar % every == 0:
            s.add(t, o.drum("bass", .9), .6, 0, .25, .004)


def ostinato(s, o, b, bar, notes, step, accent, g=.62):
    for i, m in enumerate(notes):
        v = (.88 if i in accent else .53) + rng.normal(0, .04)
        s.add((bar * 4 + i * step) * b, o.spic(m, v), g, -.25, .2, .005)
        if i in accent:
            s.add((bar * 4 + i * step) * b, o.spic(m - 12, v), g * .85, .1, .14, .005)


FILL = [(0, 1), (1, .6), (2, .75), (2.5, .7), (3, .85), (3.25, .65), (3.5, .9), (3.75, .75)]


def crypt(o):
    b = .5
    d, g = Stem(64), Stem(64)
    drums(d, o, b, 32, [(0, 1), (1.5, .65), (2.5, .8), (3.5, .5)], FILL, [(.5, .3), (1, .65), (1.75, .3), (2.25, .3), (3, .65)])
    roots = [0] * 16 + [5, 5, 0, 0, 5, 5, 0, 0, 1, 1, 0, 0, 5, 5, 0, 0]
    for bar, r in enumerate(roots):
        notes = OSTI_A if bar % 2 == 0 else OSTI_B
        if r == 5:
            notes = (43, 43, 50, 43, 45, 43, 50, 46)
        elif r == 1:
            notes = (39, 39, 46, 39, 41, 39, 46, 43)
        ostinato(g, o, b, bar, [m if m != 44 else 43 for m in notes], .5, (0, 3, 6))
    melody(g, o, b, ((16, 62, 4), (20, 63, 6), (26, 57, 6), (48, 65, 4), (52, 63, 4), (56, 57, 8)), .6, ((0, .6, .35), (-12, .6, -.35)), trem=True)
    melody(g, o, b, ((64, 67, 8), (72, 65, 8), (80, 70, 6), (86, 69, 10), (96, 67, 4), (100, 70, 4), (104, 65, 8), (112, 62, 4), (116, 63, 4),
                     (120, 57, 8)), .7, ((0, .6, .35), (-12, .55, -.35)), trem=True)
    return {"explore_a": explore_a(o), "explore_b": explore_b(o), "explore_c": explore_c(o), "drums": d.mix() * 1.8, "strings": g.mix()}


def guardian(o):
    """Penjaga: langkah berat tiga ketuk di atas empat, pedal organ rendah."""
    b = .5
    s, p = Stem(64), Stem(64)
    roots = [38] * 8 + [39] * 4 + [38] * 4 + [43] * 4 + [39] * 4 + [46] * 2 + [45] * 2 + [38] * 4
    drone(s, ((26, .35, 4),))
    for bar, r in enumerate(roots):
        fifth = r + 7
        ostinato(s, o, b, bar, (r, r, r, fifth, r, r, {38: 39, 39: 41, 43: 45, 46: 45, 45: 46}[r], fifth), .5, (0, 3, 6), .66)
        if bar % 2 == 0:
            s.add(bar * 4 * b, o.organ(r if r < 43 else r - 12, 8 * b, .7), .42, 0, .3, .004)
    drums(s, o, b, 32, [(0, 1), (1.5, .85), (3, .9)], [(0, 1), (1.5, .85), (2, .7), (2.5, .8), (3, .95), (3.5, .9)], [(1, .6), (2.5, .35), (3, .6)], g=.7)
    melody(s, o, b, ((0, 50, 6), (6, 51, 6), (12, 45, 4), (16, 50, 6), (22, 53, 6), (28, 51, 4), (64, 55, 6), (70, 58, 6), (76, 57, 4),
                     (80, 55, 8), (112, 50, 6), (118, 51, 6), (124, 45, 4)), .7, ((0, .75, .15),), .05)
    for bar in range(32):
        for i in range(16):
            p.add((bar * 4 + i * .25) * b, o.drum("frame", .6 if i % 4 == 2 else .28), .6, .4, .2, .004)
    melody(p, o, b, ((0, 62, 6), (6, 63, 6), (12, 69, 4), (16, 74, 8), (24, 70, 8), (32, 67, 8), (40, 70, 8), (48, 74, 4), (52, 75, 4), (56, 69, 8),
                     (64, 70, 8), (72, 74, 8), (80, 75, 8), (88, 70, 8), (96, 74, 8), (104, 72, 8), (112, 74, 4), (116, 75, 4), (120, 69, 8)), .8, trem=True)
    for bar in range(0, 32, 4):
        p.add(bar * 4 * b, o.bell(50, .9), .6, .2, .5)
    p.add(124 * b, o.roll(4 * b, 1), .5, 0, .2)
    return {"base": s.mix(), "phase": p.mix()}


def extinguisher(o):
    b = 60 / 132
    L = {k: Stem(samples("extinguisher") / SR) for k in ("base", "cello", "organ", "theme", "heart")}
    roots = [38] * 4 + [39] * 2 + [44] * 2 + [38] * 4 + [46] * 2 + [45] * 2 + [43] * 4 + [39] * 4 + [46] * 2 + [44] * 2 + [45] * 4
    drone(L["base"], ((26, .5, 4), (38, .4, 6)))
    organ(L["organ"], o, b, [(0, 16, (26, 38, 57, 62, 65)), (16, 8, (27, 39, 58, 63, 67)), (24, 8, (32, 44, 60, 63, 68)), (32, 16, (26, 38, 57, 62, 65)),
                             (48, 8, (34, 46, 58, 62, 65)), (56, 8, (33, 45, 57, 61, 64)), (64, 16, (31, 43, 58, 62, 67)), (80, 16, (27, 39, 58, 63, 67)),
                             (96, 8, (34, 46, 58, 62, 65)), (104, 8, (32, 44, 60, 63, 68)), (112, 16, (33, 45, 57, 61, 67))])
    for bar, r in enumerate(roots):
        ostinato(L["cello"], o, b, bar, [r + k for k in (0, 0, 0, 0, 0, 0, 12, 0, 0, 0, 0, 0, 1, 0, 7, 0)], .25, (0, 6, 12), .6)
        for i in range(16):
            L["base"].add((bar * 4 + i * .25) * b, o.drum("frame", (.62 if i % 4 == 2 else .25) + rng.normal(0, .03)), .55, .4, .22, .004)
    drums(L["base"], o, b, 32, [(0, 1), (1.5, .9), (3, .95)], [(0, 1), (1, .7), (1.5, .9), (2, .75), (2.5, .85), (3, 1), (3.25, .8), (3.5, .9), (3.75, 1)], [], 1, .72)
    melody(L["theme"], o, b, ((0, 62, 6), (6, 63, 6), (12, 57, 4), (16, 67, 6), (22, 63, 2), (24, 68, 4), (28, 63, 4), (32, 74, 6), (38, 75, 6), (44, 69, 4),
                              (48, 77, 4), (52, 74, 4), (56, 73, 4), (60, 76, 4), (64, 74, 6), (70, 70, 6), (76, 67, 4), (80, 75, 6), (86, 70, 6), (92, 67, 4),
                              (96, 77, 4), (100, 74, 4), (104, 75, 4), (108, 72, 4), (112, 69, 4), (116, 73, 4), (120, 76, 4), (124, 79, 4)), .9)
    for bar in range(0, 32, 4):
        L["theme"].add(bar * 4 * b, o.bell(62 if roots[bar] in (38, 43, 46) else 63 if roots[bar] == 39 else 57, .9), .6, .2, .5)
    L["theme"].add(0, o.gong(1), .7, 0, .3)
    L["theme"].add(60 * b, o.roll(4 * b, 1), .6, 0, .2)
    L["theme"].add(124 * b, o.roll(4 * b, 1), .6, 0, .2)
    for beat in range(0, 128, 2):
        for at, v in ((0, 1), (.6, .7)):
            L["heart"].add((beat + at) * b, lowpass(o.drum("bass", v), 160), 1.1, 0, .1, 0)
    return {k: s.mix() * (1.5 if k == "base" else 1) for k, s in L.items()}


def keeper(o):
    """Sang guru: pelan dan sedih. Motifnya utuh di dasar, lalu patah (A menjadi Ab) di lapisan tema."""
    b = .75
    L = {k: Stem(48) for k in ("base", "cello", "drums", "theme")}
    rows = [(0, 8, (50, 57, 62, 65)), (8, 8, (46, 53, 62)), (16, 8, (43, 50, 58, 62)), (24, 8, (45, 52, 57, 60)),
            (32, 8, (50, 57, 62, 65)), (40, 8, (51, 58, 63, 67)), (48, 8, (48, 55, 60, 63)), (56, 8, (45, 52, 57, 60))]
    drone(L["base"], ((26, .35, 4), (38, .3, 6)))
    chords(L["base"], o, b, rows, .42, .6, .8)
    choir(L["base"], b, [(a, d, n[-2:]) for a, d, n in rows], .26)
    bells(L["base"], o, b, ((0, 74, .8), (2, 75, .7), (4, 69, .8), (18, 70, .6), (22, 74, .5), (32, 74, .8), (34, 75, .7), (36, 69, .8), (50, 72, .5), (58, 69, .7)))
    bass = [38, 38, 46, 46, 43, 43, 45, 45, 38, 38, 39, 39, 36, 36, 45, 45]
    for bar, r in enumerate(bass):
        third = {38: 41, 46: 50, 43: 46, 45: 48, 39: 43, 36: 39}[r]
        ostinato(L["cello"], o, b, bar, (r, r + 7, r + 12, r + 7, third + 12, r + 7, r + 12, r + 7), .5, (0, 4), .55)
    melody(L["cello"], o, b, ((0, 50, 4), (4, 53, 4), (8, 50, 4), (12, 46, 4), (16, 46, 4), (20, 50, 4), (24, 52, 4), (28, 48, 4),
                              (32, 53, 4), (36, 57, 4), (40, 55, 4), (44, 51, 4), (48, 51, 4), (52, 48, 4), (56, 45, 8)), .65, ((0, .7, -.2),), .3)
    drums(L["drums"], o, b, 16, [(0, 1), (2.5, .7), (3, .85)], [(0, 1), (2, .7), (2.5, .75), (3, .9), (3.5, .95)], [(1, .5), (2, .35), (3, .5), (3.5, .3)], 1, .7)
    melody(L["theme"], o, b, ((0, 74, 2), (2, 75, 2), (4, 68, 4), (8, 77, 3), (11, 74, 1), (12, 70, 4), (16, 74, 4), (20, 70, 4), (24, 72, 4), (28, 69, 4),
                              (32, 74, 2), (34, 75, 2), (36, 68, 4), (40, 79, 4), (44, 75, 4), (48, 75, 4), (52, 72, 4), (56, 69, 4), (60, 64, 4)), .85)
    for bar in range(0, 16, 4):
        L["theme"].add(bar * 4 * b, o.bell(50 if bar < 12 else 48, .9), .6, 0, .5)
    return {k: s.mix() * (1.7 if k == "drums" else 1) for k, s in L.items()}


def once(s, song, r):
    """Lagu sekali putar: Stem dibuat lebih panjang supaya gema tidak kembali ke awal, lalu dipotong dan dipudarkan."""
    x = s.mix()[:, :samples(song)]
    return {"main": x * env(x.shape[1], .01, r)}


def dawn(o):
    """Fajar: motif yang sama dalam D mayor, dari satu cello sampai seluruh orkestra."""
    s, b = Stem(samples("dawn") / SR + 8), 60 / 72
    rows = [(0, 8, (50, 57, 62)), (8, 8, (47, 54, 62)), (16, 8, (43, 50, 59, 62)), (24, 8, (45, 52, 61, 64)), (32, 12, (38, 50, 57, 62, 66))]
    chords(s, o, b, rows, .45, .6, 1.2)
    choir(s, b, [(8, 8, (54, 62)), (16, 8, (55, 62)), (24, 8, (57, 64)), (32, 12, (57, 62, 66))], .3)
    organ(s, o, b, [(24, 8, (33, 45, 57)), (32, 10, (26, 38, 57, 62, 66))], .6)
    melody(s, o, b, ((0, 62, 2), (2, 64, 2), (4, 57, 4), (8, 62, 2), (10, 66, 2), (12, 64, 4), (16, 67, 3), (19, 66, 1), (20, 62, 4),
                     (24, 64, 2), (26, 69, 2), (28, 73, 4), (32, 74, 10)), .6, ((0, .7, .2), (-12, .4, -.2)), .25)
    bells(s, o, b, ((0, 74, .7), (2, 76, .6), (4, 69, .7), (16, 79, .5), (24, 76, .5), (32, 74, .9), (34, 76, .7), (36, 81, .8)))
    s.add(28 * b, o.roll(4 * b, .8), .4, 0, .3)
    s.add(32 * b, o.drum("bass", .9), .6, 0, .4)
    return once(s, "dawn", 6)


def fallen(o):
    s = Stem(samples("fallen") / SR + 8)
    s.add(0, o.drum("bass", 1), .9, 0, .4, 0)
    s.add(.02, o.bell(38, .9), .9, 0, .6, 0)
    s.add(.3, o.sus(51, 1.2, .4, .2), .6, .2, .5)
    s.add(1.5, o.sus(50, 3, .36, .3), .6, .2, .5)
    s.add(1.5, o.sus(38, 3, .4, .4), .6, -.2, .5)
    n = int(3 * SR)
    breath = lowpass(rng.normal(size=(2, n)), 700) * env(n, .8, 2) * .05
    s.add(.8, breath, .7, 0, .5)
    return once(s, "fallen", 2)


# ---------- keluaran ----------
def glue(x, ceiling=.88):
    """Pembatas bersama: satu amplop untuk semua lapisan, jadi keseimbangannya tetap dan loop tetap menyambung."""
    peak = maximum_filter1d(np.abs(x).max(0), int(.01 * SR), mode="wrap")
    g = uniform_filter1d(np.minimum(1, ceiling / np.maximum(peak, 1e-9)), int(.01 * SR), mode="wrap")
    return g


def balance(layers, target):
    for _ in range(4):
        g = glue(sum(layers.values()) * (k := 10 ** ((target - lufs(sum(layers.values()))) / 20)))
        layers = {n: x * k * g for n, x in layers.items()}
    return layers


def finish(song, layers):
    target = SONGS[song][2]
    if song != "crypt":
        return balance(layers, target)
    explore = {k: x * 10 ** ((EXPLORE - lufs(x)) / 20) for k, x in layers.items() if k.startswith("explore")}
    fight = {k: x for k, x in layers.items() if k not in explore}
    a, room = explore["explore_a"], max(np.abs(x).max() for x in explore.values())
    for _ in range(8):
        k = 10 ** ((target - lufs(a + sum(fight.values()))) / 20)
        g = glue(sum(fight.values()) * k, .88 - room)
        fight = {n: x * k * g for n, x in fight.items()}
    return explore | fight


def build(raw, out, only):
    ms.RAW = Path(raw)
    out = Path(out)
    out.mkdir(parents=True, exist_ok=True)
    for song in only or SONGS:
        ms.rng.bit_generator.state = np.random.default_rng(1216).bit_generator.state  # tiap lagu bisa dirender sendiri dengan hasil sama
        for k, x in finish(song, globals()[song](Recorded())).items():
            print(f"{song}_{k}: {lufs(x):.1f} LUFS, {x.shape[1]} sampel", flush=True)
            write(out / f"{song}_{k}.ogg", x, ("-c:a", "libvorbis", "-q:a", "5", "-map_metadata", "-1"))


# Pratinjau: detik mulai -> lapisan yang berbunyi, menirukan tabel §5 desain.
SHOW = {
    "title": [(0, "main"), (64, "")],
    "crypt": [(0, "explore_a"), (20, "explore_a drums"), (36, "explore_a drums strings"), (64, "explore_a"), (72, "explore_b"), (92, "explore_b drums strings"),
              (104, "explore_c"), (124, "")],
    "guardian": [(0, "base"), (32, "base phase"), (64, "")],
    "extinguisher": [(0, "base cello organ theme"), (44, "base cello organ"), (64, "base heart"), (84, "")],
    "keeper": [(0, "base cello"), (24, "base cello drums"), (48, "base cello drums theme"), (84, "")],
    "dawn": [(0, "main"), (40, "")],
    "fallen": [(0, "main"), (6, "")],
}


def preview(src, out):
    Path(out).mkdir(parents=True, exist_ok=True)
    for i, (song, cues) in enumerate(SHOW.items(), 1):
        n = int(cues[-1][0] * SR)
        mix = np.zeros((2, n))
        for k in SONGS[song][3]:
            x = read(Path(src) / f"{song}_{k}.ogg")
            gate = np.zeros(n)
            for (a, on), (z, _) in zip(cues, cues[1:]):
                gate[int(a * SR):int(z * SR)] = k in on.split()
            gate = uniform_filter1d(gate, int(.8 * SR), mode="nearest")
            mix += x[:, np.arange(n) % x.shape[1]] * gate
        loops = song not in ("dawn", "fallen")
        write(Path(out) / f"{i}_{song}.mp3", mix * env(n, .02, 2.5 if loops else .01), ("-b:a", "192k"))


if __name__ == "__main__":
    if sys.argv[1] == "--check":
        check(sys.argv[2])
    elif sys.argv[1] == "--preview":
        preview(*sys.argv[2:4])
    else:
        build(sys.argv[1], sys.argv[2], sys.argv[3:])
        check(sys.argv[2])
