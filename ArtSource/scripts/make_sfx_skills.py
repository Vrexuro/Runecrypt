"""SFX skill M3s2 versi hibrida (spec Efek Skill §5.6, laporan reports/SFX skill api Runecrypt.md).

Badan bunyi dari rekaman CC0, sintesis hanya untuk sub rendah. WAV 44,1 kHz mono 16-bit,
puncak -6 dBFS. Acak memakai seed tetap supaya hasil sama setiap kali dibuat ulang.

    python ArtSource/scripts/make_sfx_skills.py ArtSource/cc0_raw Assets/Runecrypt/Audio

Butuh numpy, scipy, dan ffmpeg di PATH (alat ArtSource, bukan dependensi game).
Paket CC0 (unduh, ekstrak ke <folder_cc0_raw>/<nama folder>/; kredit di Docs/GDD.md §14):
  fire staff  Fire Staff Collection, LEGIT Audio      https://opengameart.org/content/fire-staff-sound-effects
  breaking    75 CC0 breaking/falling/hit, rubberduck https://opengameart.org/content/75-cc0-breaking-falling-hit-sfx
  rpg80/      80 CC0 RPG SFX, rubberduck              https://opengameart.org/content/80-cc0-rpg-sfx
  creature80/ 80 CC0 creature SFX, rubberduck         https://opengameart.org/content/80-cc0-creature-sfx
  swishes/    Swishes Sound Pack, artisticdude        https://opengameart.org/content/swishes-sound-pack
  ice_shatter/ Ice breaking/shattering, IgnasD        https://opengameart.org/content/ice-breakingshattering
  freesound_bow_star/  preview HQ Freesound (CC0), nama file fs<id>_<judul>.mp3, https://freesound.org/s/<id>/:
      878247, 882268 Qvantor; 734609, 802725 Vrymaa; 394185, 391444 saturdaysoundguy; 542517 matthewHoldenSound;
      496908 Quezthepoet; 506313 Daleonfire (536068 EminYILDIRIM, 268914 blukotek: cadangan)
"""
import subprocess
import sys
import wave
from pathlib import Path

import numpy as np
from scipy.signal import butter, sosfilt

SR = 44100
rng = np.random.default_rng(27)
RAW = Path(sys.argv[1]) if len(sys.argv) > 1 else Path("ArtSource/cc0_raw")
_cache = {}


# ---------- bahan ----------
def load(name):
    if name not in _cache:
        path = next(p for p in RAW.rglob(name) if "__MACOSX" not in p.parts)
        raw = subprocess.run(["ffmpeg", "-v", "error", "-i", str(path), "-ac", "1", "-ar", str(SR), "-f", "f32le", "-"],
                             capture_output=True, check=True).stdout
        _cache[name] = np.frombuffer(raw, dtype=np.float32).astype(np.float64)
    return _cache[name].copy()


def cut(x, start=0.0, dur=None, fade=0.03, fade_in=0.0):
    """Buang hening di depan (di bawah 2% puncak), potong, normalkan ke 1, beri fade."""
    x = x[int(start * SR):]
    on = np.nonzero(np.abs(x) > np.max(np.abs(x)) * 0.02)[0]
    x = x[on[0]:] if len(on) else x
    x = x[:int(dur * SR)].copy() if dur else x.copy()
    f = min(int(fade * SR), len(x))
    if f:
        x[-f:] *= np.linspace(1, 0, f)
    fi = min(int(fade_in * SR), len(x))
    if fi:
        x[:fi] *= np.linspace(0, 1, fi)
    return x / (np.max(np.abs(x)) + 1e-12)


def pitch(x, ratio):
    """Ubah pitch dengan resample: ratio > 1 lebih tinggi dan lebih pendek."""
    idx = np.arange(0, len(x) - 1, ratio)
    return np.interp(idx, np.arange(len(x)), x)


def _filt(x, kind, fc, order=2):
    return sosfilt(butter(order, fc, btype=kind, fs=SR, output="sos"), x)


def lowpass(x, fc):
    return _filt(x, "low", fc)


def highpass(x, fc):
    return _filt(x, "high", fc)


def mix(*layers):
    """layers: (klip, mulai dtk, gain)."""
    n = max(int(at * SR) + len(c) for c, at, _ in layers)
    out = np.zeros(n)
    for c, at, g in layers:
        s = int(at * SR)
        out[s:s + len(c)] += c * g
    return out


def fit(x, dur, fade=0.05):
    x = x[:int(dur * SR)].copy()
    f = min(int(fade * SR), len(x))
    x[-f:] *= np.linspace(1, 0, f)
    return x


# ---------- sintesis pelengkap ----------
def t(sec):
    return np.arange(int(SR * sec)) / SR


def sweep_sine(f0, f1, sec, curve=1.0):
    tt = t(sec)
    f = f0 + (f1 - f0) * (tt / sec) ** curve
    return np.sin(2 * np.pi * np.cumsum(f) / SR)


def sub_boom(f0, f1, sec, decay):
    return sweep_sine(f0, f1, sec, 0.4) * np.exp(-t(sec) * decay)


def save(out, name, x):
    assert np.all(np.isfinite(x)), name
    x = x / (np.max(np.abs(x)) + 1e-9) * 10 ** (-6 / 20)
    with wave.open(str(out / f"{name}.wav"), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((x * 32767).astype("<i2").tobytes())
    print(f"[sfx] {name}: {len(x) / SR:.2f} dtk")


FS = "LEGIT_FIR_Fire_Staff {}-Audio.wav"


def crackle(n, dur, fc=4000):
    """Gemeretak api dari Fire Staff, diredam supaya duduk di bawah badan bunyi."""
    return lowpass(cut(load(FS.format(n)), dur=dur, fade=dur * 0.5), fc)


# ---------- resep ----------
def disc_throw():
    # Tiga swish berat beruntun dengan pitch naik: cakram berputar menjauh, ditambah desis api.
    sw = [pitch(cut(load(f"swish-{k}.wav")), r) for k, r in (("3", 0.8), ("8", 0.9), ("5", 1.0))]
    return fit(mix((sw[0], 0, 1.0), (sw[1], 0.09, 0.75), (sw[2], 0.18, 0.5),
                   (crackle(11, 0.35, 3500), 0.0, 0.25)), 0.36)


def disc_catch():
    # Klak logam saat cakram ditangkap, "shing" bilah tipis, dan tepukan rendah di tangan.
    return fit(mix((cut(load("bfh1_metal_hit_04.ogg"), dur=0.2), 0, 1.0),
                   (highpass(cut(load("blade_03.ogg")), 2500), 0.005, 0.35),
                   (sub_boom(140, 90, 0.12, 30), 0, 0.5)), 0.25)


def scythe(variant):
    # Swish berat diperlambat (badan tebasan) + desing bilah + gemeretak api + thump 90 Hz.
    body_k, blade_k = (("8", 1), ("3", 2), ("7", 3))[variant]
    body = pitch(cut(load(f"swish-{body_k}.wav")), 0.6)
    noise = rng.uniform(-1, 1, int(0.22 * SR))
    air = highpass(lowpass(noise, 2200), 400) * np.exp(-np.linspace(0, 5, len(noise))) * np.linspace(0.3, 1, len(noise)) ** 0.2
    return fit(mix((body, 0, 1.0), (air, 0, 0.35),
                   (highpass(cut(load(f"blade_0{blade_k}.ogg")), 1800), 0.03, 0.45),
                   (crackle(6, 0.25, 4500), 0.05, 0.3),
                   (sub_boom(95, 70, 0.15, 28), 0, 0.45)), 0.3)


def ice_tink():
    # Kristal pecah yang terang dan pendek; HPF supaya tidak menutupi bunyi pukulan.
    return fit(highpass(cut(load("LedasLuzta.ogg")), 2000), 0.22)  # attack 0 ms (LedasLuzta2 telat 80 ms)


def bow_draw():
    # Derit kayu: butir ketukan kayu yang makin rapat (25 -> 70 per dtk) dan makin keras, ditambah desis tali.
    grains = [cut(load(n), dur=0.03, fade=0.015) for n in ("bfh1_wood_hit_01.ogg", "wood_03.ogg", "wood_05.ogg")]
    sec = 0.95
    out = np.zeros(int(sec * SR))
    at = 0.02
    while at < sec - 0.04:
        k = at / sec
        g = pitch(grains[rng.integers(3)], rng.uniform(0.85, 1.15) * (1 + 0.25 * k))
        s = int(at * SR)
        end = min(len(out), s + len(g))
        out[s:end] += g[:end - s] * (0.25 + 0.75 * k) * rng.uniform(0.7, 1.0)
        at += (1 / (25 + 45 * k)) * rng.uniform(0.75, 1.25)
    creak = highpass(lowpass(out, 2600), 180)
    noise = rng.uniform(-1, 1, len(out))
    hiss = lowpass(noise, 1500) * np.linspace(0.1, 0.5, len(out))
    grab = cut(load("item_wood_02.ogg"), dur=0.12)
    return fit(mix((creak, 0, 1.0), (hiss, 0, 0.25), (grab, 0, 0.4)), sec, 0.08)


def stretch(x, rate, n=2048, hop=512):
    """Phase vocoder: ubah durasi tanpa mengubah pitch (rate > 1 lebih pendek)."""
    win = np.hanning(n)
    spec = np.array([np.fft.rfft(win * x[i:i + n]) for i in range(0, len(x) - n, hop)]).T
    omega = 2 * np.pi * hop * np.arange(spec.shape[0]) / n
    phase = np.angle(spec[:, 0])
    steps = np.arange(0, spec.shape[1] - 1, rate)
    out = np.zeros(len(steps) * hop + n)
    for k, s in enumerate(steps):
        i, a = int(s), s - int(s)
        mag = (1 - a) * np.abs(spec[:, i]) + a * np.abs(spec[:, i + 1])
        out[k * hop:k * hop + n] += win * np.fft.irfft(mag * np.exp(1j * phase), n)
        d = np.angle(spec[:, i + 1]) - np.angle(spec[:, i]) - omega
        phase += omega + d - 2 * np.pi * np.round(d / (2 * np.pi))
    return out / (np.max(np.abs(out)) + 1e-12)


def bow_full():
    # Ping kaca + lonceng kecil berkilau (rekaman Qvantor), dibuka "krek" tali menegang. Selalu sama (pitchJitter 0).
    ping = cut(load("fs878247_glass_ping.mp3"), fade=0.02)
    bell = lowpass(cut(load("fs882268_wink_ting.mp3"), dur=0.45, fade=0.2), 9000)
    creak = highpass(cut(load("fs734609_bow_manipulation.mp3"), start=4.4, dur=0.08, fade=0.04), 1500)
    return fit(mix((creak, 0, 0.3), (ping, 0.015, 1.0), (bell, 0.015, 0.55)), 0.45, 0.15)


def bow_release():
    # Twang longbow asli (saturdaysoundguy) + "thwang" senar yang lebih berbobot + wush panah + desis bara tipis.
    twang = cut(load("fs394185_arrow_loose.mp3"), fade=0.05)
    body = cut(load("fs542517_owi_bow_string2.mp3"), dur=0.2, fade=0.08)
    whoosh = cut(load("fs391444_arrow_whoosh2.mp3"), start=0.3, dur=0.25, fade=0.1, fade_in=0.02)
    return fit(mix((twang, 0, 1.0), (body, 0, 0.55), (whoosh, 0.02, 0.5),
                   (crackle(7, 0.2, 5000), 0.02, 0.2)), 0.3)


def star_fall():
    # 0,6 dtk dari tanda sampai hantaman, memuncak tepat di hantaman: gemuruh meteor yang mendekat (Quezthepoet),
    # wush api yang turun (Vrymaa), dan siul bom jatuh (Daleonfire) yang dipadatkan ke 0,6 dtk tanpa mengubah pitch.
    sec = 0.6
    n = int(sec * SR)
    rumble = load("fs496908_falling_meteor.mp3")[int(2.0 * SR):int(2.6 * SR)]  # bagian yang naik ke puncak
    rumble = rumble / (np.max(np.abs(rumble)) + 1e-12)
    fire = cut(load("fs802725_magic_whoosh.mp3"), start=4.6, dur=sec, fade=0.05)
    whistle = stretch(load("fs506313_falling_bomb.mp3")[int(0.3 * SR):int(2.4 * SR)], 3.5)[:n]
    whistle = whistle * np.linspace(0.3, 1, len(whistle)) ** 1.5
    x = mix((rumble, 0, 1.0), (fire, 0, 0.6), (whistle, 0, 0.35))[:n]
    x *= np.linspace(0.35, 1, len(x))  # makin keras sampai hantaman
    x[:int(0.06 * SR)] *= np.linspace(0, 1, int(0.06 * SR))
    return x


def star_impact():
    # Hantaman terbesar: sub boom + thump batu + retak + serpih yang berjatuhan + wus api lahar.
    return fit(mix((sub_boom(85, 32, 0.9, 4.5), 0, 1.0),
                   (cut(load("bfh1_hit_02.ogg")), 0, 0.8),
                   (cut(load("bfh1_rock_breaking_01.ogg")), 0.004, 0.55),
                   (cut(load("stones_03.ogg")), 0.08, 0.3),
                   (lowpass(cut(load(FS.format(1)), dur=0.8, fade=0.3), 6000), 0.02, 0.4)), 0.9, 0.25)


def dragon_summon():
    # Raungan: dua roar makhluk diturunkan pitch-nya + napas api + geram sub.
    roar = pitch(cut(load("creature_roar_03.ogg")), 0.85)
    low = pitch(cut(load("roar_02.ogg")), 0.9)
    breath = lowpass(cut(load(FS.format(1)), dur=0.7, fade=0.3), 5000)
    growl = sub_boom(70, 50, 0.6, 3)
    return fit(mix((roar, 0, 1.0), (low, 0.02, 0.6), (breath, 0.05, 0.45), (growl, 0.03, 0.3)), 0.8, 0.15)


def dragon_bite(variant):
    # Klak gigi + krak basah + thud rendah, <= 0,2 dtk; tiga varian supaya gigitan beruntun tidak monoton.
    chomp, clack = (("eat_04.ogg", "bfh1_hit_05.ogg"), ("eat_03.ogg", "bfh1_hit_09.ogg"),
                    ("eat_02.ogg", "bfh1_hit_05.ogg"))[variant]
    return fit(highpass(mix((cut(load(chomp), dur=0.16), 0.005, 1.0),
                            (cut(load(clack)), 0, 0.5),
                            (cut(load("bfh1_wood_hit_02.ogg")), 0, 0.55)), 150), 0.2)


def blaze():
    # Kobaran: whoomph api + thump rendah + sweep 110 -> 50 Hz, lalu ekor gemeretak.
    return fit(mix((cut(load("spell_fire_06.ogg")), 0, 1.0),
                   (lowpass(cut(load(FS.format(1)), dur=0.7, fade=0.3), 7000), 0.01, 0.55),
                   (cut(load("bfh1_hit_02.ogg")), 0, 0.45),
                   (sub_boom(110, 50, 0.6, 4), 0, 0.6)), 0.7, 0.2)


SOUNDS = {
    "sfx_disc_throw": disc_throw, "sfx_disc_catch": disc_catch,
    "sfx_scythe": lambda: scythe(0), "sfx_scythe_2": lambda: scythe(1), "sfx_scythe_3": lambda: scythe(2),
    "sfx_ice_tink": ice_tink,
    "sfx_bow_draw": bow_draw, "sfx_bow_full": bow_full, "sfx_bow_release": bow_release,
    "sfx_star_fall": star_fall, "sfx_star_impact": star_impact,
    "sfx_dragon_summon": dragon_summon,
    "sfx_dragon_bite": lambda: dragon_bite(0), "sfx_dragon_bite_2": lambda: dragon_bite(1),
    "sfx_dragon_bite_3": lambda: dragon_bite(2),
    "sfx_blaze": blaze,
}

if __name__ == "__main__":
    out = Path(sys.argv[2] if len(sys.argv) > 2 else "Assets/Runecrypt/Audio")
    out.mkdir(parents=True, exist_ok=True)
    for name, make in SOUNDS.items():
        x = make()
        assert len(x) / SR <= 0.95 + 1e-6, name  # bunyi skill pendek; derit busur terpanjang (muatan penuh 1 dtk)
        save(out, name, x)
