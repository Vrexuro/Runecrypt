"""SFX ambil pickup (spec Pickup §5.5): denting hati, bunyi pasang skill, jingle naik relic.
Ditambah SFX ruangan terang (spec 2026-12-03 §5.7): desir roh naik, wuss obor menyala, dan nada hangat ruangan terang.

Sintesis murni (tanpa rekaman), WAV 44,1 kHz mono 16-bit, puncak -6 dBFS.

    python ArtSource/scripts/make_sfx_pickup.py [folder_keluaran]   (bawaan Assets/Runecrypt/Audio)

Butuh numpy (alat ArtSource, bukan dependensi game).
"""
import sys
import wave
from pathlib import Path

import numpy as np

SR = 44100


def t(sec):
    return np.arange(int(SR * sec)) / SR


def bell(freq, sec, decay, partials=((1.0, 1.0), (2.76, 0.35), (5.4, 0.12))):
    # Lonceng kecil: beberapa parsial tak harmonis yang meluruh cepat.
    tt = t(sec)
    x = sum(a * np.sin(2 * np.pi * freq * r * tt) * np.exp(-tt * decay * (1 + r * 0.5)) for r, a in partials)
    attack = np.minimum(1.0, tt / 0.003)
    return x * attack


def place(total, *layers):
    out = np.zeros(int(SR * total))
    for x, at, gain in layers:
        i = int(SR * at)
        n = min(len(x), len(out) - i)
        out[i:i + n] += x[:n] * gain
    return out


def save(out, name, x):
    assert np.all(np.isfinite(x)), name
    x = x / (np.max(np.abs(x)) + 1e-9) * 10 ** (-6 / 20)
    with wave.open(str(out / f"{name}.wav"), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((x * 32767).astype("<i2").tobytes())
    print(f"[sfx] {name}: {len(x) / SR:.2f} dtk")


def heart():
    # Denting kecil hangat: dua nada naik berdekatan.
    return place(0.35, (bell(1568, 0.3, 14), 0, 1.0), (bell(2093, 0.25, 16), 0.05, 0.6))


def skill_equip():
    # Sapuan naik pendek lalu "klik" logam dan nada pasang.
    tt = t(0.14)
    sweep = np.sin(2 * np.pi * np.cumsum(300 + 900 * (tt / 0.14) ** 1.5) / SR) * np.sin(np.pi * tt / 0.14) * 0.5
    click = np.random.default_rng(5).normal(0, 1, int(SR * 0.012)) * np.exp(-t(0.012) * 300)
    return place(0.5, (sweep, 0, 1.0), (click, 0.13, 0.8), (bell(880, 0.35, 9), 0.13, 1.0), (bell(1320, 0.3, 11), 0.13, 0.4))


def relic_jingle():
    # Arpeggio naik C5-E5-G5-C6, nada terakhir lebih panjang.
    notes = (523.25, 659.25, 783.99, 1046.5)
    layers = [(bell(f, 0.5 if i < 3 else 0.8, 6 if i < 3 else 3.5), i * 0.09, 1.0 if i < 3 else 1.2) for i, f in enumerate(notes)]
    return place(1.1, *layers)


def spirit_rise():
    # Desir lembut: derau yang disaring naik pelan plus nada tipis yang naik.
    rng = np.random.default_rng(11)
    tt = t(0.5)
    noise = rng.normal(0, 1, len(tt))
    smooth = np.convolve(noise, np.ones(40) / 40, mode="same")  # lowpass kasar
    env = np.sin(np.pi * tt / 0.5) ** 2
    tone = np.sin(2 * np.pi * np.cumsum(600 + 500 * tt / 0.5) / SR) * 0.15
    return (smooth * 3 + tone) * env


def torch_ignite():
    # Wuss api pendek: derau dengan serangan cepat dan ekor gemeretak, ditambah dentum rendah.
    rng = np.random.default_rng(23)
    tt = t(0.4)
    noise = rng.normal(0, 1, len(tt))
    whoosh = np.convolve(noise, np.ones(12) / 12, mode="same") * np.minimum(1, tt / 0.02) * np.exp(-tt * 7)
    crackle = (rng.random(len(tt)) > 0.995) * rng.normal(0, 1, len(tt)) * np.exp(-tt * 4)
    thump = np.sin(2 * np.pi * np.cumsum(140 - 80 * tt / 0.4) / SR) * np.exp(-tt * 14) * 0.6
    return whoosh * 2 + crackle + thump


def room_lit():
    # Nada hangat rendah: akor C3-G3-C4 yang mengembang pelan.
    tt = t(1.0)
    env = np.minimum(1, tt / 0.25) * np.exp(-tt * 2.2)
    chord = sum(a * np.sin(2 * np.pi * f * tt) for f, a in ((130.81, 1.0), (196.0, 0.6), (261.63, 0.4)))
    return chord * env


SOUNDS = {"sfx_heart_pickup": heart, "sfx_skill_equip": skill_equip, "sfx_relic_jingle": relic_jingle,
          "sfx_spirit_rise": spirit_rise, "sfx_torch_ignite": torch_ignite, "sfx_room_lit": room_lit}

if __name__ == "__main__":
    out = Path(sys.argv[1] if len(sys.argv) > 1 else "Assets/Runecrypt/Audio")
    out.mkdir(parents=True, exist_ok=True)
    for name, make in SOUNDS.items():
        save(out, name, make())
