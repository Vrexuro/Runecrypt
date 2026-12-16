"""Sampel pembanding musik M5c (belum dipakai di game): eksplorasi, pertarungan, boss dalam tiga versi.

  A  script murni     : semua bunyi disintesis di sini
  B  musik CC0 luar   : potongan lagu jadi
  C  campuran         : naskah lagu yang sama dengan A, dimainkan rekaman instrumen CC0 + dengung dan paduan suara sintesis

    python ArtSource/scripts/make_music_samples.py ArtSource/cc0_raw ArtSource/prototype/music_samples

Butuh numpy, scipy, ffmpeg. Lagu orisinal, D Phrygian. Eksplorasi terasa 60 BPM dan pertarungan 120 BPM di grid yang
sama (lapisan pertarungan ditambahkan di atas eksplorasi), boss 132 BPM. Loop dirender melingkar, jadi gema menyambung.
Bahan B (archive.org, label CC0): whispers/army/catacombs Juhani Junkala, epicboss Juhani Junkala, lament Cethiel.
Bahan C (GitHub, CC0): VSCO-2-CE dan VCSL, Versilian Studios.
"""
import re
import subprocess
import sys
from functools import lru_cache
from pathlib import Path

import numpy as np
from scipy.signal import butter, resample_poly, sosfilt

SR = 44100
RAW = Path("ArtSource/cc0_raw")  # diganti main(); modul ini juga diimpor make_music.py
rng = np.random.default_rng(1216)
PC = {n: i for i, n in enumerate("C C# D D# E F F# G G# A A# B".split())}
hz = lambda m: 440 * 2 ** ((m - 69) / 12)


def read(path):
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", str(path), "-ac", "2", "-ar", str(SR), "-f", "f32le", "-"],
                         capture_output=True, check=True).stdout
    return np.frombuffer(raw, np.float32).reshape(-1, 2).T.astype(np.float64)


def lowpass(x, fc):
    return sosfilt(butter(2, min(fc, SR * .45), fs=SR, output="sos"), x)


def env(n, a, r):
    e = np.ones(n)
    a, r = min(int(a * SR), n // 2), min(int(r * SR), n // 2)
    if a:
        e[:a] = np.sin(np.linspace(0, np.pi / 2, a)) ** 2
    if r:
        e[-r:] *= np.cos(np.linspace(0, np.pi / 2, r)) ** 2
    return e


# ---------- orkestra sintesis ----------
BODY = [(110, 60, 1.0), (240, 90, .9), (480, 160, .7), (900, 500, .5), (2300, 900, .28)]
CHOIR = [(400, 60, 1.0), (750, 90, .3), (2400, 120, .09), (2600, 120, .08)]


@lru_cache(None)
def pad(midi, kind):
    """PADsynth: tiap harmonik disebar menjadi pita, fase acak, satu IFFT. Hasilnya wavetable yang berulang mulus."""
    n = 1 << 18
    f = np.fft.rfftfreq(n, 1 / SR)
    cents = {"str": 24, "choir": 45, "drone": 30}[kind]
    spec = np.zeros(len(f))
    for h in range(1, 60):
        fh = hz(midi) * h
        if fh > 9000:
            break
        shape = sum(g * np.exp(-((fh - c) / (2 * b)) ** 2) for c, b, g in (CHOIR if kind == "choir" else BODY))
        amp = h ** {"str": -.9, "choir": -.7, "drone": -1.4}[kind] * (shape + .06)
        bw = fh * (2 ** (cents / 1200) - 1)
        lo, hi = np.searchsorted(f, [fh - 5 * bw, fh + 5 * bw])
        spec[lo:hi] += amp * np.exp(-((f[lo:hi] - fh) / bw) ** 2) / np.sqrt(bw)
    out = np.stack([np.fft.irfft(spec * np.exp(2j * np.pi * rng.random(len(f))), n) for _ in "LR"])
    return out / np.sqrt(np.mean(out ** 2)) * .1


def tab(midi, kind, n):
    t = pad(midi, kind)
    return t[:, (np.arange(n) + rng.integers(t.shape[1])) % t.shape[1]].copy()


class Synth:
    def sus(self, m, d, v, a=.5):
        n = int((d + .5) * SR)
        return lowpass(tab(m, "str", n), 700 + 3800 * v) * env(n, a, .6) * v * 1.2

    def trem(self, m, d, v):
        x = self.sus(m, d, v, .2)
        rate = 11 + rng.random()
        return x * (.45 + .55 * np.abs(np.sin(np.pi * rate * np.arange(x.shape[1]) / SR)))

    def spic(self, m, v):
        n = int(.34 * SR)
        t = np.arange(n) / SR
        bow = lowpass(rng.normal(size=(2, n)), 3500) * np.exp(-t / .012) * .05
        return (lowpass(tab(m, "str", n), 900 + 4500 * v) * np.exp(-t / .1) * 2.2 + bow) * np.minimum(t / .006, 1) * v

    def drum(self, kind, v):
        f, d, noise = {"big": (73.4, .5, .5), "bass": (36.7, .9, .22), "frame": (110, .2, .55)}[kind]
        n = int(d * 5 * SR)
        t = np.arange(n) / SR
        bend = 1 + .5 * np.exp(-t / .03) * v
        ph = 2 * np.pi * np.cumsum(f * bend) / SR
        x = sum(a * np.sin(ph * r + i) * np.exp(-t / (d * q))
                for i, (r, a, q) in enumerate([(1, 1, .45), (1.5, .8, .73), (1.98, .6, .6), (2.44, .25, .5)]))
        hit = lowpass(rng.normal(size=(2, n)), 900 + 3500 * v) * np.exp(-t / .02) * noise
        return (x * .3 + hit) * v * np.minimum(t / .002, 1) * env(n, 0, .1)

    def bell(self, m, v):
        n = int(6 * SR)
        t = np.arange(n) / SR
        f = hz(m)
        x = sum(a * np.sin(2 * np.pi * f * r * t + i) * np.exp(-t / q) for i, (r, a, q) in enumerate(
            [(.5, .35, 2.6), (.5015, .25, 2.4), (1, .6, 1.7), (1.003, .3, 1.6), (1.5, .3, 1.1), (2.01, .3, .8),
             (2.74, .18, .4), (3.76, .1, .2), (5.2, .07, .08)]))
        return np.stack([x, np.roll(x, 13)]) * v * .22 * np.minimum(t / .002, 1) * env(n, 0, 1)

    def organ(self, m, d, v):
        n = int((d + .3) * SR)
        t = np.arange(n) / SR
        x = sum(a * np.sin(2 * np.pi * hz(m) * r * t * (1 + .0006 * i) + i)
                for i, (r, a) in enumerate([(1, 1), (2, .6), (3, .25), (4, .35), (6, .12), (8, .1)]) if hz(m) * r < 8000)
        return np.stack([x, np.roll(x, 60)]) * v * .09 * env(n, .07, .25)

    def gong(self, v):
        n = int(9 * SR)
        t = np.arange(n) / SR
        x = sum(np.sin(2 * np.pi * f * t + i) * np.exp(-t / (4 - f / 300)) * (1 - np.exp(-t / (f / 2500)))
                for i, f in enumerate([73, 98, 131, 149, 203, 251, 307, 412, 498, 633, 790]))
        return np.stack([x, np.roll(x, 40)]) * v * .05 * env(n, .01, 2)

    def roll(self, d, v):
        out = np.zeros((2, int(d * SR) + 3 * SR))
        for i in range(int(d * 13)):
            h = self.drum("bass", v * (.15 + .85 * (i / (d * 13)) ** 2))
            s = int((i / 13 + rng.normal(0, .004)) * SR) + 400
            h = h[:, :out.shape[1] - s]
            out[:, s:s + h.shape[1]] += h * .5
        return out


# ---------- orkestra rekaman ----------
@lru_cache(None)
def sample(path):
    """Rekaman tanpa hening depan, RMS bagian awal disamakan supaya keras tiap nada rata."""
    x = read(path)
    peak = np.abs(x).max()
    on = np.argmax(np.abs(x).max(0) > peak * .08)
    x = x[:, max(0, on - 200):]
    body = x[:, :int(1.5 * SR)]
    return x / (np.sqrt(np.mean(body ** 2)) + 1e-9) * .1


def tuned(x, factor):
    """Geser gendang ke D atau A terdekat dari nada asli x factor, supaya tidak sumbang terhadap kunci lagu."""
    n = 1 << 18
    p = np.abs(np.fft.rfft(x[:, :2 * SR].mean(0), n))
    f = np.fft.rfftfreq(n, 1 / SR)
    top = f[np.argmax(p * ((f > 35) & (f < 250)))]
    aim = min((36.7, 55, 73.4, 110, 146.8, 220), key=lambda a: abs(np.log(a / (top * factor))))
    return resample_poly(x, 1000, round(1000 * aim / top), axis=1)


@lru_cache(None)
def bank(kind, layer):
    octave = 1 if kind.startswith("organ") else 2
    out = {}
    for p in sorted((RAW / "versilian" / kind).glob("*.wav")):
        m = re.search(r"_([A-G]#?)(\d)(?:_|\.)", p.name)
        if m and (layer is None or re.search(layer, p.name)):
            out.setdefault(12 * (int(m[2]) + octave) + PC[m[1]], []).append(p)
    return out


class Recorded(Synth):
    last = None

    def play(self, kind, layer, m, n):
        b = bank(kind, layer)
        near = min(b, key=lambda k: abs(k - m))
        c = [p for p in b[near] if p != self.last] or b[near]
        self.last = c[rng.integers(len(c))]
        x = sample(self.last)
        r = 2 ** ((m - near) / 12)
        need = int(n * r) + 2
        while x.shape[1] < need:  # nada panjang: sambung badan rekaman dengan crossfade 1 dtk
            xf = SR
            end, tail = x[:, :-2 * SR], x[:, 2 * SR:-SR]
            f = np.linspace(0, 1, xf)
            x = np.concatenate([end[:, :-xf], end[:, -xf:] * np.sqrt(1 - f) + tail[:, :xf] * np.sqrt(f), tail[:, xf:]], 1)
        pos = np.arange(n) * r
        return np.stack([np.interp(pos, np.arange(x.shape[1]), c_) for c_ in x])

    def sus(self, m, d, v, a=.35):
        n = int((d + .5) * SR)
        kind = "bass_sus" if m < 36 else "cello_sus" if m < 57 else "viola_sus"
        x = self.play(kind, "_v1_" if v < .5 else "_v[23]_", m, n)
        return lowpass(x, 1500 + 7000 * v) * env(n, a, .6) * v

    def trem(self, m, d, v):
        n = int((d + .4) * SR)
        return self.play("cello_trem", "_v2_" if v > .45 else "_v1_", m, n) * env(n, .15, .5) * v

    def spic(self, m, v):
        x = self.play("cello_spic" if m >= 36 else "bass_spic", "_v2_|_v3_" if v > .5 else "_v1_", m, int(.8 * SR))
        return x * env(x.shape[1], 0, .4) * v * 1.5

    def drum(self, kind, v):
        pick = {"big": ("giant", r"Mallet_hit_f|Sticks_hit_f|Hand_hit_ff" if v > .6 else r"Mallet_hit_mf|Hand_hit_(f|mp)_"),
                "bass": ("bdrum", "hit_ff?.wav" if v > .6 else "hit_mf"),
                "frame": ("frame", "L_Hit_v3" if v > .5 else "S_Hit_v[23]|L_HitMuted_v2")}[kind]
        c = [p for p in sorted((RAW / "versilian" / pick[0]).glob("*.wav")) if re.search(pick[1], p.name)]
        x = sample(c[rng.integers(len(c))])[:, :4 * SR]
        x = x / np.abs(x).max() * {"big": .75, "bass": .8, "frame": .4}[kind]
        x = tuned(x, {"big": .64, "bass": .87, "frame": 1.15}[kind])
        return x * env(x.shape[1], 0, .5) * v

    def bell(self, m, v):
        n = int(7 * SR)
        x = self.play("chimes", "_pp_|_p_" if v < .7 else "_ff?f?_", m, n)
        return x / np.abs(x).max() * .4 * v * env(n, 0, 2)

    def organ(self, m, d, v):
        n = int((d + .3) * SR)
        return self.play("organ_ped" if m < 48 else "organ", None, m, n) * env(n, .03, .3) * v * .9

    def gong(self, v):
        x = sample(RAW / "versilian/gong/gong_hit_f.wav")[:, :12 * SR]
        return x / np.abs(x).max() * .5 * v * env(x.shape[1], 0, 3)

    def roll(self, d, v):
        x = read(RAW / "versilian/bdrum/bassdrum_roll_ff.wav")[:, :int((d + .3) * SR)]
        n = x.shape[1]
        return x / np.abs(x).max() * .8 * v * np.linspace(.12, 1, n) ** 2 * env(n, .2, .3)


# ---------- naskah lagu ----------
class Stem:
    def __init__(self, seconds):
        self.n = round(seconds * SR)
        self.dry, self.send = np.zeros((2, self.n)), np.zeros((2, self.n))

    def add(self, t, x, gain=1., pan=0., wet=.3, human=.006):
        x = x * gain * np.array([[np.cos((pan + 1) * np.pi / 4)], [np.sin((pan + 1) * np.pi / 4)]]) * 1.414
        idx = (int((t + rng.normal(0, human)) * SR) + np.arange(x.shape[1])) % self.n
        for c in (0, 1):
            np.add.at(self.dry[c], idx, x[c])
            np.add.at(self.send[c], idx, x[c] * wet)

    def mix(self):
        """Gema makam: derau meluruh per pita, konvolusi melingkar sehingga ekor jatuh di awal loop."""
        L = int(4.5 * SR)
        t = np.arange(L) / SR
        g = np.random.default_rng(7)
        ir = np.zeros((2, L))
        for lo, hi, t60, lvl in ((120, 500, 3.8, 1), (500, 2200, 2.7, .8), (2200, 7000, 1.2, .4)):
            s = butter(2, [lo, hi], "band", fs=SR, output="sos")
            ir += sosfilt(s, g.normal(size=(2, L))) * 10 ** (-3 * t / t60) * lvl
        ir[:, :int(.025 * SR)] = 0
        ir /= np.sqrt(np.sum(ir ** 2) / 2)
        wrap = np.zeros((2, self.n))
        for i in range(0, L, self.n):
            wrap[:, :len(ir[0, i:i + self.n])] += ir[:, i:i + self.n]
        F = np.fft.rfft
        out = F(self.dry) + F(self.send) * F(wrap)
        f = np.fft.rfftfreq(self.n, 1 / SR)
        dip = 1 - .25 * np.exp(-((f - 2800) / 900) ** 2)  # ruang untuk SFX
        return np.fft.irfft(out * dip * np.clip((f - 18) / 14, 0, 1), self.n)


def explore(o):
    s, b = Stem(32), .5
    t = np.arange(s.n) / s.n
    for m, g, cyc in ((26, .55, 2), (38, .6, 3), (45, .22, 5)):
        s.add(0, tab_loop(m, s.n) * (.7 + .3 * np.sin(2 * np.pi * cyc * t + m)), g, human=0, wet=.1)
    for m, g in ((50, .30), (57, .22)):
        s.add(0, choir_loop(m, s.n) * (.5 - .5 * np.cos(2 * np.pi * 2 * t)), g, human=0, wet=.6)
    chords = [(0, 16, (50, 57, 65)), (16, 16, (51, 58, 67)), (32, 16, (50, 57, 62, 65)), (48, 8, (48, 55, 63)), (56, 8, (45, 51, 57, 63))]
    for at, d, notes in chords:
        for i, m in enumerate(notes):
            s.add(at * b + i * .12, o.sus(m, d * b, .34, 1.6), .62, (i - 1) * .35, .5, .03)
    for at, m, v in ((4, 74, .8), (8, 75, .6), (12, 69, .7), (36, 74, .7), (40, 75, .6), (44, 69, .65), (54, 70, .5)):
        s.add(at * b, o.bell(m, v), .55, .25, .8, .02)
    return s.mix()


def tab_loop(m, n):
    """Dengung sepanjang loop: wavetable diulang, dengan crossfade di sambungan."""
    return loop_of(tab(m, "drone", n + SR), n)


def choir_loop(m, n):
    return loop_of(tab(m, "choir", n + SR), n)


def loop_of(x, n):
    f = np.sqrt(np.linspace(0, 1, SR))
    y = x[:, :n].copy()
    y[:, :SR] = y[:, :SR] * f + x[:, n:n + SR] * f[::-1]
    return y


def combat(o):
    s, b = Stem(32), .5
    A, B = (38, 38, 45, 38, 39, 38, 45, 44), (38, 38, 45, 38, 39, 38, 36, 38)
    for bar in range(16):
        t = bar * 4 * b
        for i, m in enumerate(A if bar % 2 == 0 else B):
            v = (.85 if i in (0, 3, 6) else .55) + rng.normal(0, .04)
            s.add(t + i * .5 * b, o.spic(m, v), .62, -.25, .22)
            if i in (0, 3, 6):
                s.add(t + i * .5 * b, o.spic(m - 12, v), .5, .1, .15)
        hits = [(0, 1), (1.5, .65), (2.5, .8), (3.5, .5)] if bar % 4 < 3 else [(0, 1), (1, .6), (2, .75), (2.5, .7), (3, .85), (3.25, .65), (3.5, .9), (3.75, .75)]
        for p, v in hits:
            s.add(t + p * b, o.drum("big", v + rng.normal(0, .04)), .62, -.1, .3)
        for p, v in ((.5, .3), (1, .65), (1.75, .3), (2.25, .3), (3, .65)):
            s.add(t + p * b, o.drum("frame", v + rng.normal(0, .04)), .7, .4, .3)
        if bar % 2 == 0:
            s.add(t, o.drum("bass", .9), .6, 0, .25)
    for at, m, d, v in ((16, 62, 4, .5), (20, 63, 6, .6), (26, 57, 6, .65), (48, 65, 4, .6), (52, 63, 4, .65), (56, 57, 8, .7)):
        for m2, p in ((m, .35), (m - 12, -.35)):
            s.add(at * b, o.trem(m2, d * b, v), .6, p, .45)
    return s.mix()


def boss(o):
    b = 60 / 132
    s = Stem(64 * b)
    roots = [38] * 4 + [39] * 2 + [44] * 2 + [38] * 4 + [46] * 2 + [45] * 2
    chords = [(0, 16, (26, 38, 57, 62, 65)), (16, 8, (27, 39, 58, 63, 67)), (24, 8, (32, 44, 60, 63, 68)),
              (32, 16, (26, 38, 57, 62, 65)), (48, 8, (34, 46, 58, 62, 65)), (56, 8, (33, 45, 57, 61, 64))]
    for at, d, notes in chords:
        for i, m in enumerate(notes):
            s.add(at * b, o.organ(m, d * b, .7), .5 if m < 48 else .34, (i - 2) * .2, .3, .004)
    for bar, r in enumerate(roots):
        t = bar * 4 * b
        for i, k in enumerate((0, 0, 0, 0, 0, 0, 12, 0, 0, 0, 0, 0, 1, 0, 7, 0)):
            v = (.95 if i in (0, 6, 12) else .5) + rng.normal(0, .04)
            s.add(t + i * .25 * b, o.spic(r + k, v), .6, -.3 + .1 * (i % 2), .18, .004)
            if i in (0, 6, 12):
                s.add(t + i * .25 * b, o.spic(r - 12, v), .65, .1, .12, .004)
        fill = bar % 4 == 3
        for p, v in ([(0, 1), (1.5, .9), (3, .95)] if not fill else [(0, 1), (1, .7), (1.5, .9), (2, .75), (2.5, .85), (3, 1), (3.25, .8), (3.5, .9), (3.75, 1)]):
            s.add(t + p * b, o.drum("big", v), .72, -.1, .3, .004)
        s.add(t, o.drum("bass", 1), .6, 0, .2, .004)
        for i in range(16):
            s.add(t + i * .25 * b, o.drum("frame", (.62 if i % 4 == 2 else .25) + rng.normal(0, .03)), .55, .4, .22, .004)
    theme = ((0, 62, 6), (6, 63, 6), (12, 57, 4), (16, 67, 6), (22, 63, 2), (24, 68, 4), (28, 63, 4),
             (32, 74, 6), (38, 75, 6), (44, 69, 4), (48, 77, 4), (52, 74, 4), (56, 73, 4), (60, 76, 4))
    for at, m, d in theme:
        for m2, g, p in ((m, .75, .3), (m - 12, .7, -.3)):
            s.add(at * b, o.sus(m2, d * b, .9, .06), g, p, .4, .008)
    for bar in (0, 4, 8, 12):
        s.add(bar * 4 * b, o.bell(62, .9), .6, .2, .5)
    s.add(0, o.gong(1), .7, 0, .3)
    s.add(60 * b, o.roll(4 * b, 1), .6, 0, .2)
    return s.mix()


# ---------- keluaran ----------
def write(path, x, codec=()):
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(SR), "-ac", "2", "-i", "-", *codec, str(path)],
                   input=x.T.astype(np.float32).tobytes(), check=True)


def lufs(x):
    r = subprocess.run(["ffmpeg", "-f", "f32le", "-ar", str(SR), "-ac", "2", "-i", "-", "-af", "ebur128", "-f", "null", "-"],
                       input=x.T.astype(np.float32).tobytes(), capture_output=True).stderr.decode()
    return float(re.findall(r"I:\s+(-?[\d.]+) LUFS", r)[-1])


def level(x, target):
    """Samakan keras antarversi supaya yang dinilai bunyinya, bukan volumenya. Puncak dibulatkan halus di -1 dB."""
    for _ in range(3):
        x = x * 10 ** ((target - lufs(x)) / 20)
        over = np.abs(x) > .6
        x = np.where(over, np.sign(x) * (.6 + .29 * np.tanh((np.abs(x) - .6) / .29)), x)
    return x


def fade(x, a, r):
    return x * env(x.shape[1], a, r)


def chain(parts, xf):
    out = parts[0]
    for p in parts[1:]:
        k = int(xf * SR)
        e = np.linspace(0, 1, k)
        out = np.concatenate([out[:, :-k], out[:, -k:] * np.sqrt(1 - e) + p[:, :k] * np.sqrt(e), p[:, k:]], 1)
    return out


TARGET = {"eksplorasi": -24, "pertarungan": -19, "boss": -17}


def main():
    global RAW
    RAW, OUT = Path(sys.argv[1]), Path(sys.argv[2])
    OUT.mkdir(parents=True, exist_ok=True)
    demo = {}
    for name, o in (("A_script", Synth()), ("C_campuran", Recorded())):
        ex, co, bo = explore(o), combat(o), boss(o)
        ex = level(ex, TARGET["eksplorasi"])
        full = level(ex + level(co, -19.5), TARGET["pertarungan"])
        demo[name] = dict(eksplorasi=ex, pertarungan=full, boss=level(bo, TARGET["boss"]))
    cut = lambda f, a, d: read(RAW / "music" / f)[:, int(a * SR):int((a + d) * SR)]
    demo["B_cc0"] = {k: level(cut(f, a, d), TARGET[k]) for k, f, a, d in
                     (("eksplorasi", "whispers.ogg", 0, 32), ("pertarungan", "army.ogg", 0, 32), ("boss", "epicboss.wav", 0, 29))}
    for name, parts in demo.items():
        for k, x in parts.items():
            print(f"{name:11s} {k:12s} {x.shape[1] / SR:5.1f} dtk  {lufs(x):6.1f} LUFS  puncak {np.abs(x).max():.2f}")
            assert np.isfinite(x).all() and np.abs(x).max() < .95
        x = fade(chain(list(parts.values()), .15 if name != "B_cc0" else 1.5), .5, 2.5)
        write(OUT / f"{name}.mp3", x, ("-b:a", "192k"))
    for f, k, a in (("catacombs.ogg", "eksplorasi", 0), ("lament.flac", "boss", 30)):
        write(OUT / f"B_alternatif_{k}_{Path(f).stem}.mp3", fade(level(cut(f, a, 35), TARGET[k]), .3, 2.5), ("-b:a", "192k"))


if __name__ == "__main__":
    main()
