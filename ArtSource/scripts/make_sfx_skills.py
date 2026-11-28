"""SFX skill M3s2 (spec Efek Skill §5.6): disintesis dengan numpy, tanpa unduhan. WAV 44,1 kHz mono 16-bit, puncak -6 dBFS.

    python ArtSource/scripts/make_sfx_skills.py Assets/Runecrypt/Audio

Setiap bunyi <= 0,8 dtk. Acak memakai seed tetap supaya hasil sama setiap kali dibuat ulang.
"""
import sys
import wave
from pathlib import Path

import numpy as np

SR = 44100
rng = np.random.default_rng(27)


def t(sec):
    return np.arange(int(SR * sec)) / SR


def noise(sec):
    return rng.uniform(-1.0, 1.0, int(SR * sec))


def lowpass(x, cutoff):
    """One-pole lowpass; cutoff boleh array (sweep)."""
    cutoff = np.broadcast_to(np.asarray(cutoff, dtype=float), x.shape)
    a = 1.0 - np.exp(-2.0 * np.pi * cutoff / SR)
    y = np.empty_like(x)
    acc = 0.0
    for i in range(len(x)):
        acc += a[i] * (x[i] - acc)
        y[i] = acc
    return y


def highpass(x, cutoff):
    return x - lowpass(x, cutoff)


def env(n, attack, release_curve=4.0):
    """Amplop: naik cepat (attack dtk) lalu turun eksponensial sampai akhir."""
    e = np.ones(n)
    k = max(1, int(SR * attack))
    e[:k] = np.linspace(0.0, 1.0, k)
    rest = n - k
    if rest > 0:
        e[k:] = np.exp(-release_curve * np.linspace(0.0, 1.0, rest))
    return e


def sweep_sine(f0, f1, sec, curve=1.0):
    tt = t(sec)
    f = f0 + (f1 - f0) * (tt / sec) ** curve
    return np.sin(2 * np.pi * np.cumsum(f) / SR)


def save(out, name, x):
    x = x / (np.max(np.abs(x)) + 1e-9) * 10 ** (-6 / 20)
    pcm = (x * 32767).astype(np.int16)
    with wave.open(str(out / f"{name}.wav"), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(pcm.tobytes())
    print(f"[sfx] {name}: {len(x) / SR:.2f} dtk")


def disc_throw():
    sec = 0.35
    n = noise(sec)
    whirr = 0.5 + 0.5 * np.sin(2 * np.pi * 28 * t(sec))  # putaran cakram
    x = highpass(lowpass(n, np.linspace(1200, 4000, len(n))), 300) * whirr
    return x * env(len(x), 0.04, 3.0)


def disc_catch():
    sec = 0.25
    tt = t(sec)
    ring = np.sin(2 * np.pi * 1800 * tt) + 0.6 * np.sin(2 * np.pi * 2730 * tt)
    click = highpass(noise(sec), 2000) * np.exp(-tt * 120)
    return (ring * np.exp(-tt * 22) + click) * env(len(tt), 0.002, 1.0)


def scythe():
    sec = 0.22
    n = noise(sec)
    swish = highpass(lowpass(n, np.linspace(6000, 1500, len(n))), 500)
    thump = np.sin(2 * np.pi * 90 * t(sec)) * np.exp(-t(sec) * 30)
    return swish * env(len(n), 0.03, 3.5) + 0.5 * thump


def bow_draw():
    sec = 0.8
    tt = t(sec)
    creak = np.sign(np.sin(2 * np.pi * (60 + 40 * tt / sec) * tt)) * (0.5 + 0.5 * np.sin(2 * np.pi * 9 * tt))
    hiss = lowpass(noise(sec), np.linspace(400, 2500, len(tt)))
    x = lowpass(creak, 900) * 0.4 + hiss * 0.6
    return x * np.linspace(0.3, 1.0, len(tt)) * env(len(tt), 0.05, 0.5)


def bow_full():
    sec = 0.4
    tt = t(sec)
    x = np.sin(2 * np.pi * 2400 * tt) + 0.5 * np.sin(2 * np.pi * 3600 * tt) + 0.25 * np.sin(2 * np.pi * 4800 * tt)
    return x * np.exp(-tt * 9) * env(len(tt), 0.002, 0.2)


def bow_release():
    sec = 0.25
    thwip = sweep_sine(700, 140, sec, 0.5) * np.exp(-t(sec) * 14)
    burst = highpass(noise(sec), 1500) * np.exp(-t(sec) * 40)
    return thwip + 0.6 * burst


def star_fall():
    sec = 0.75
    tt = t(sec)
    whistle = sweep_sine(500, 1600, sec, 1.5)
    roar = lowpass(noise(sec), np.linspace(300, 3000, len(tt)))
    rise = (tt / sec) ** 2
    return (0.35 * whistle + roar) * rise


def star_impact():
    sec = 0.8
    tt = t(sec)
    boom = sweep_sine(90, 35, sec, 0.4) * np.exp(-tt * 5)
    crack = lowpass(noise(sec), np.linspace(5000, 400, len(tt))) * np.exp(-tt * 9)
    return boom + 0.8 * crack


def dragon_summon():
    sec = 0.7
    tt = t(sec)
    f = 95 + 15 * np.sin(2 * np.pi * 7 * tt) - 25 * tt / sec
    saw = 2 * ((np.cumsum(f) / SR) % 1.0) - 1
    growl = lowpass(saw, 1400) + 0.4 * lowpass(noise(sec), 1800)
    return growl * env(len(tt), 0.08, 2.5)


def dragon_bite():
    sec = 0.2
    tt = t(sec)
    chomp = highpass(noise(sec), 800) * np.exp(-tt * 35)
    thud = np.sin(2 * np.pi * 110 * tt) * np.exp(-tt * 25)
    return chomp + thud


def blaze():
    sec = 0.6
    tt = t(sec)
    whoomp = lowpass(noise(sec), np.linspace(3500, 300, len(tt)))
    low = sweep_sine(110, 50, sec, 0.5)
    return (whoomp + 0.7 * low) * env(len(tt), 0.01, 4.0)


SOUNDS = {
    "sfx_disc_throw": disc_throw, "sfx_disc_catch": disc_catch, "sfx_scythe": scythe,
    "sfx_bow_draw": bow_draw, "sfx_bow_full": bow_full, "sfx_bow_release": bow_release,
    "sfx_star_fall": star_fall, "sfx_star_impact": star_impact,
    "sfx_dragon_summon": dragon_summon, "sfx_dragon_bite": dragon_bite, "sfx_blaze": blaze,
}

if __name__ == "__main__":
    out = Path(sys.argv[1] if len(sys.argv) > 1 else "Assets/Runecrypt/Audio")
    out.mkdir(parents=True, exist_ok=True)
    for name, make in SOUNDS.items():
        x = make()
        assert len(x) / SR <= 0.8 + 1e-6, name
        save(out, name, x)
