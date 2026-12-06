"""SFX mini boss M4c (spec M4c §5.6): sintesis murni (tanpa rekaman), WAV 44,1 kHz mono 16-bit, puncak -6 dBFS.

    python ArtSource/scripts/make_sfx_miniboss.py Assets/Runecrypt/Audio

Butuh numpy dan scipy (alat ArtSource, bukan dependensi game). Helper dipinjam dari make_sfx_skills.py.
"""
import sys
from pathlib import Path

import numpy as np

sys.path.insert(0, str(Path(__file__).resolve().parent))
from make_sfx_skills import SR, highpass, lowpass, mix, save, sub_boom, sweep_sine, t  # noqa: E402

rng = np.random.default_rng(43)


def noise(sec):
    return rng.uniform(-1, 1, int(SR * sec))


def env(sec, attack, decay):
    tt = t(sec)
    return np.minimum(tt / max(attack, 1e-4), 1.0) * np.exp(-tt * decay)


def clicks(sec, n, fc=2500, width=0.012):
    """Derak tulang: ketukan pendek berderet acak."""
    out = np.zeros(int(SR * sec))
    for at in np.sort(rng.uniform(0, sec * 0.8, n)):
        c = highpass(noise(width), fc) * env(width, 0.0005, 260)
        s = int(at * SR)
        out[s:s + len(c)] += c * rng.uniform(0.5, 1.0)
    return out


def boss_charge():
    """Gemuruh seruduk: gelinding rendah yang membesar, dengan derak tulang."""
    sec = 0.9
    rumble = lowpass(noise(sec), 180) * env(sec, 0.25, 2.5) * 3
    return mix((rumble, 0, 1.0), (sub_boom(70, 40, sec, 3), 0, 0.6), (clicks(sec, 14, 1800), 0, 0.35))


def boss_shed():
    """Rontok: dentum berat lalu hujan derak tulang."""
    return mix((sub_boom(110, 35, 0.6, 6), 0, 1.0), (lowpass(noise(0.25), 900) * env(0.25, 0.002, 18), 0, 0.7),
               (clicks(0.7, 26, 2200), 0.03, 0.6))


def bone_shard():
    """Desing serpih: siulan menurun singkat."""
    sec = 0.35
    whistle = sweep_sine(2400, 900, sec, 0.7) * env(sec, 0.01, 9)
    return mix((whistle, 0, 0.6), (highpass(noise(sec), 3000) * env(sec, 0.005, 14), 0, 0.4))


def boss_banner():
    """Aksen banner: dentang rendah bergaung dua nada."""
    sec = 0.9
    tone = (np.sin(2 * np.pi * 98 * t(sec)) + 0.6 * np.sin(2 * np.pi * 147 * t(sec)) + 0.3 * np.sin(2 * np.pi * 294 * t(sec)))
    return mix((tone * env(sec, 0.005, 3.5), 0, 1.0), (sub_boom(60, 45, sec, 4), 0, 0.5))

def staff_swing():
    """Desir ayunan galah: derau tersaring yang naik-turun cepat."""
    sec = 0.4
    x = noise(sec)
    lo = lowpass(x, 700) * np.sin(np.pi * np.clip(t(sec) / sec, 0, 1)) ** 2
    return mix((lo * 3, 0, 1.0), (highpass(x, 2500) * env(sec, 0.12, 8), 0, 0.25))


def glass_break():
    """Kaca lentera pecah: dentingan tinggi acak dan desis api kecil."""
    sec = 0.6
    out = np.zeros(int(SR * sec))
    for _ in range(9):
        f = rng.uniform(2500, 6000)
        at = rng.uniform(0, 0.08)
        c = np.sin(2 * np.pi * f * t(0.25)) * env(0.25, 0.001, rng.uniform(18, 30))
        s = int(at * SR)
        out[s:s + len(c)] += c * rng.uniform(0.3, 0.8)
    return mix((out, 0, 0.8), (highpass(noise(0.08), 3000) * env(0.08, 0.001, 40), 0, 0.8),
               (lowpass(noise(0.5), 1500) * env(0.5, 0.05, 6), 0.05, 0.3))


def snuff_hiss():
    """Nyala tersedot lalu padam: desis yang menurun."""
    sec = 0.7
    x = highpass(noise(sec), 1800) * env(sec, 0.25, 4)
    return mix((x, 0, 1.0), (sweep_sine(900, 200, sec, 0.6) * env(sec, 0.2, 5), 0, 0.3))


def cold_boom():
    """Dentum Nyala Dingin: ledakan rendah yang dingin dengan kilau tinggi."""
    return mix((sub_boom(90, 30, 0.7, 5), 0, 1.0), (lowpass(noise(0.3), 1200) * env(0.3, 0.002, 12), 0, 0.6),
               (sweep_sine(3200, 1800, 0.4, 0.5) * env(0.4, 0.005, 10), 0.02, 0.15))


CC0_OWNED = {"sfx_boss_shed", "sfx_bone_shard", "sfx_staff_swing", "sfx_glass_break", "sfx_snuff_hiss",
             "sfx_cold_boom"}

SOUNDS = {"sfx_boss_charge": boss_charge, "sfx_boss_shed": boss_shed, "sfx_bone_shard": bone_shard,
          "sfx_boss_banner": boss_banner, "sfx_staff_swing": staff_swing, "sfx_glass_break": glass_break,
          "sfx_snuff_hiss": snuff_hiss, "sfx_cold_boom": cold_boom}

if __name__ == "__main__":
    out = Path(sys.argv[1] if len(sys.argv) > 1 else "Assets/Runecrypt/Audio")
    out.mkdir(parents=True, exist_ok=True)
    for name, make in SOUNDS.items():
        if name in CC0_OWNED:  # sejak 6 Des 2026 dibuat dari rekaman oleh make_sfx_miniboss_cc0.py
            continue
        save(out, name, make())
