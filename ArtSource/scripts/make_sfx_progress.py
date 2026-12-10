"""SFX progres pemain (spec M4b-1 §5.6, §5.9): lonceng level-up, bunyi ambil upgrade, bunyi "tidak bisa".

Sintesis murni memakai helper make_sfx_pickup (WAV 44,1 kHz mono 16-bit, puncak -6 dBFS).

    python ArtSource/scripts/make_sfx_progress.py [folder_keluaran]   (bawaan Assets/Runecrypt/Audio)
"""
import sys
from pathlib import Path

import numpy as np

sys.path.insert(0, str(Path(__file__).resolve().parent))
from make_sfx_pickup import SR, bell, place, save, t  # noqa: E402


def level_up():
    # Lonceng naik tiga nada G5-B5-D6, nada terakhir bergema.
    notes = (783.99, 987.77, 1174.66)
    return place(1.0, *[(bell(f, 0.4 if i < 2 else 0.9, 7 if i < 2 else 3), i * 0.08, 1.0 if i < 2 else 1.2)
                        for i, f in enumerate(notes)])


def upgrade_take():
    # Hembusan api pendek yang naik, ditutup denting hangat.
    tt = t(0.2)
    noise = np.random.default_rng(31).normal(0, 1, len(tt))
    whoosh = np.convolve(noise, np.ones(10) / 10, mode="same") * np.sin(np.pi * tt / 0.2) * 1.5
    return place(0.6, (whoosh, 0, 1.0), (bell(1046.5, 0.4, 8), 0.12, 1.0), (bell(1568, 0.3, 10), 0.14, 0.4))


def upgrade_denied():
    # Ketuk rendah dua kali, pelan.
    tt = t(0.08)
    knock = np.sin(2 * np.pi * 180 * tt) * np.exp(-tt * 60)
    return place(0.25, (knock, 0, 1.0), (knock, 0.1, 0.7)) * 0.6


SOUNDS = {"sfx_level_up": level_up, "sfx_upgrade_take": upgrade_take, "sfx_upgrade_denied": upgrade_denied}

if __name__ == "__main__":
    out = Path(sys.argv[1] if len(sys.argv) > 1 else "Assets/Runecrypt/Audio")
    out.mkdir(parents=True, exist_ok=True)
    for name, make in SOUNDS.items():
        save(out, name, make())
