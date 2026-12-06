"""SFX mini boss dari rekaman CC0 asli (6 Des 2026), menggantikan versi sintesis make_sfx_miniboss.py.

Nama keluaran sama dengan versi lama, jadi profil di M4cMiniBossBuilder tidak perlu diubah.
Hanya rekaman yang belum dipakai bunyi lain, supaya mini boss tidak terdengar seperti skill pemain.

    python ArtSource/scripts/make_sfx_miniboss_cc0.py ArtSource/cc0_raw Assets/Runecrypt/Audio

Paket dan kreditnya sama dengan make_sfx_skills.py (Docs/GDD.md §14). Tanpa sintesis sama sekali.
"""
import sys
from pathlib import Path

import numpy as np

from make_sfx_skills import SR, cut, fit, highpass, load, lowpass, mix, pitch, save

FS = "LEGIT_FIR_Fire_Staff {}-Audio.wav"
DB = "Deep Break {}.wav"


def bones(*idx, gap=0.045, ratio=1.0):
    """Gemeretak tulang beruntun dari beberapa rekaman Bones Rattle."""
    return mix(*[(pitch(cut(load(f"{i}.ogg")), ratio), k * gap, 1.0 - k * 0.12) for k, i in enumerate(idx)])


# ---------- Ossuarium (tulang, batu) ----------
def charge_up():
    # Napas hantu yang menebal ditambah gemuruh batu yang diseret: tanda boss menghimpun serangan.
    breath = cut(load("ghostbreath.flac"), dur=0.85, fade=0.15, fade_in=0.45)
    rumble = lowpass(pitch(cut(load("bfh1_rock_falling_04.ogg"), dur=1.0, fade_in=0.5), 0.75), 1800)
    return fit(mix((breath, 0, 0.9), (rumble, 0.05, 0.7)), 0.9, 0.12)


def shard_burst():
    # Pecahan tulang dimuntahkan: retak tajam dan derak tulang.
    crack = highpass(pitch(cut(load(DB.format(3)), dur=0.3), 1.25), 300)
    return fit(mix((crack, 0, 0.8), (bones(1, 3, 5, ratio=1.1), 0.01, 0.8)), 0.4)


def shockwave():
    # Hantaman yang menyebar: batu remuk berat, retak dalam diturunkan pitch-nya.
    rock = cut(load("bfh1_rock_breaking_02.ogg"), dur=0.9, fade=0.3)
    deep = lowpass(pitch(cut(load(DB.format(5))), 0.7), 2500)
    return fit(mix((rock, 0, 0.8), (deep, 0, 0.9)), 0.95, 0.25)


def boss_impact():
    # Seruduk menabrak dinding: dentum batu, retak dalam, kerikil berjatuhan.
    return fit(mix((cut(load("bfh1_rock_hit_01.ogg")), 0, 0.9),
                   (lowpass(pitch(cut(load(DB.format(1))), 0.8), 3000), 0, 0.8),
                   (cut(load("stones_01.ogg")), 0.08, 0.45)), 0.85, 0.25)


def boss_shed():
    # Ganti fase: tulang rontok berhamburan ke lantai.
    falls = cut(load("bfh1_rock_falling_06.ogg"), dur=0.8, fade=0.3)
    return fit(mix((bones(0, 2, 4, 6, 8, gap=0.07, ratio=0.9), 0, 0.9), (falls, 0.1, 0.5)), 0.95, 0.25)


def bone_shard():
    # Satu pecahan tulang hancur dihantam Sabit Bara.
    snap = highpass(pitch(cut(load(DB.format(8)), dur=0.25), 1.35), 400)
    return fit(mix((snap, 0, 0.8), (cut(load("7.ogg")), 0.005, 0.7)), 0.3)


# ---------- Pemungut Sumbu (lentera, bara, api dingin) ----------
def ember_volley():
    # Semburan bara dari lentera: hembusan api pendek dan gemeretak.
    whoosh = cut(load("spell_fire_02.ogg"), dur=0.45, fade=0.2)
    crack = lowpass(cut(load(FS.format(14)), dur=0.4, fade=0.2), 5000)
    return fit(mix((whoosh, 0, 0.9), (crack, 0.02, 0.5)), 0.45, 0.15)


def cold_boom():
    # Nyala Dingin meledak: es pecah di atas dentum rendah, desis menyusul.
    ice = cut(load("LedasLuzta4.ogg"), dur=0.7, fade=0.3)
    deep = lowpass(pitch(cut(load(DB.format(9))), 0.65), 2000)
    hiss = cut(load("steam hisses - Marker #4.wav"), dur=0.5, fade=0.3, fade_in=0.05)
    return fit(mix((deep, 0, 0.9), (ice, 0, 0.8), (hiss, 0.12, 0.35)), 0.95, 0.25)


def staff_swing():
    # Ayunan tongkat lentera: swish berat berpitch rendah dengan sisa api.
    swish = pitch(cut(load("swish-11.wav")), 0.85)
    flame = lowpass(cut(load(FS.format(17)), dur=0.35, fade=0.2), 4000)
    return fit(mix((swish, 0, 1.0), (flame, 0.03, 0.4)), 0.5, 0.12)


def snuff_hiss():
    # Pemungut memadamkan anglo: desis uap.
    return fit(cut(load("steam hisses - Marker #2.wav"), dur=0.7, fade=0.35), 0.7, 0.3)


def glass_break():
    # Lentera pecah: kaca remuk dan dentingnya.
    return fit(mix((cut(load("bfh1_glass_breaking_03.ogg")), 0, 0.9),
                   (cut(load("bfh1_glass_hit_02.ogg")), 0, 0.5)), 0.9, 0.25)


SOUNDS = {
    "sfx_charge_up": charge_up, "sfx_shard_burst": shard_burst, "sfx_shockwave": shockwave,
    "sfx_boss_impact": boss_impact, "sfx_boss_shed": boss_shed, "sfx_bone_shard": bone_shard,
    "sfx_ember_volley": ember_volley, "sfx_cold_boom": cold_boom, "sfx_staff_swing": staff_swing,
    "sfx_snuff_hiss": snuff_hiss, "sfx_glass_break": glass_break,
}

if __name__ == "__main__":
    out = Path(sys.argv[2] if len(sys.argv) > 2 else "Assets/Runecrypt/Audio")
    for name, make in SOUNDS.items():
        x = make()
        assert 0.1 <= len(x) / SR <= 0.95 + 1e-6 and np.max(np.abs(x)) > 0, name
        save(out, name, x)
