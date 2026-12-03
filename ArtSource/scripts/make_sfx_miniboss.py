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


SOUNDS = {"sfx_boss_charge": boss_charge, "sfx_boss_shed": boss_shed, "sfx_bone_shard": bone_shard,
          "sfx_boss_banner": boss_banner}

if __name__ == "__main__":
    out = Path(sys.argv[1] if len(sys.argv) > 1 else "Assets/Runecrypt/Audio")
    out.mkdir(parents=True, exist_ok=True)
    for name, make in SOUNDS.items():
        save(out, name, make())
