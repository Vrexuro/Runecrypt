"""SFX M5c-1: musuh, boss, pemain, dunia, dan menu (desain 2026-12-16-m5c1-audio-design.md §8).

    python ArtSource/scripts/make_sfx_m5c.py ArtSource/cc0_raw Assets/Runecrypt/Audio
    python ArtSource/scripts/make_sfx_m5c.py --check Assets/Runecrypt/Audio
    python ArtSource/scripts/make_sfx_m5c.py --preview Assets/Runecrypt/Audio ArtSource/prototype/sfx_preview

Seluruh badan bunyi dari rekaman CC0; format sama dengan make_sfx_skills.py. Paket selain yang tertulis di sana:
  freesound_m5c/ preview HQ Freesound (CC0), fs<id>_<judul>.mp3, https://freesound.org/s/<id>/: 265247 AnthonyChan0;
      881275, 881279 Qvantor; 475094 Josh74000MC; 530061 magnuswaker; 647646 soundofsong; 428336 zembacraftworks; 22440 Lunardrive
  joth_ui/, ghost_breath/, steam_hisses/, bones_rattle/, deep_breaks/, versilian/ (lihat Docs/GDD.md §14)
"""
import subprocess
import sys
import wave
from pathlib import Path

import numpy as np

import make_sfx_skills as k
from make_sfx_skills import FS, SR, cut, fit, highpass, load, lowpass, mix, pitch, save

LIMIT = dict(pelita_windup=.35, pelita_dive=.6, pelita_death=1.2, biarawan_cast=.6, biarawan_death=1.2, jubah_blink=.6, jubah_telegraph=.6,
             jubah_bolt=1, jubah_death=1.2, mimik_mark=.4, mimik_land=.6, mimik_death=1.2, ossuarium_intro=3, ossuarium_death=3,
             pemungut_intro=3, pemungut_death=3, pemadam_intro=3, pemadam_death=3, guru_intro=3, guru_death=3, light_burst=1.2, dash=.35,
             heartbeat=.7, player_death=2, gate_close=1.2, gate_open=1.2, chest_open=1.4, curse=1.8, sealed_appear=2.2, sealed_enter=2,
             furnace=2, menu_move=.25, menu_confirm=.25, menu_back=.25)


def check(folder):
    bad = []
    for name, limit in LIMIT.items():
        p = Path(folder) / f"sfx_{name}.wav"
        if not p.exists():
            bad.append(f"{name}: tidak ada")
            continue
        with wave.open(str(p)) as w:
            assert (w.getframerate(), w.getnchannels(), w.getsampwidth()) == (SR, 1, 2), name
            x = np.frombuffer(w.readframes(w.getnframes()), "<i2") / 32768
        db = 20 * np.log10(np.abs(x).max())
        lead = np.argmax(np.abs(x) > np.abs(x).max() * .02) / SR
        if abs(db + 6) > .5:
            bad.append(f"{name}: puncak {db:.1f} dB")
        if lead > .015:
            bad.append(f"{name}: hening depan {lead * 1000:.0f} ms")
        if len(x) / SR > limit + 1e-3:
            bad.append(f"{name}: {len(x) / SR:.2f} dtk, batas {limit}")
    assert not bad, "\n" + "\n".join(bad)
    print(f"{len(LIMIT)} klip OK")


def c(name, dur=None, rate=1., start=0., fade=.05, fade_in=0.):
    """Ambil rekaman, ubah pitch, potong; puncak 1."""
    return cut(pitch(load(name)[int(start * SR):], rate), 0, dur, fade, fade_in)


def swell(x, lo=.15):
    """Membesar sampai akhir: bunyi ancang-ancang."""
    n = len(x)
    return x * np.linspace(lo, 1, n) ** 1.5 * np.minimum(1, (n - np.arange(n)) / (.02 * SR))


def decay(x, rate):
    return x * np.exp(-np.arange(len(x)) / SR * rate)


STUN, TESLA, GUN, THUNDER = "fs265247_stun_gun.mp3", "fs881275_tesla_arc.mp3", "fs881279_lightning_gun.mp3", "fs475094_thunder.mp3"
GHOST, STEAM = "ghostbreath.flac", "steam hisses - Marker #{}.wav"
BELL = "chimes_D3_ff_rr1.wav"
GONG, DRUM = "gong_hit_f.wav", "fs22440_heartbeat.mp3"


# ---------- musuh ----------
def pelita_windup():  # udara tertarik ke nyala
    return swell(cut(mix((c(STEAM.format(1), .35, 1.1)[::-1], 0, .7), (c("spell_fire_06.ogg", .35, 1.3)[::-1], 0, .8))))


def pelita_dive():
    return fit(mix((c("swish-7.wav", .4, .8), 0, 1), (lowpass(c("spell_fire_07.ogg", .5, 1.15), 5000), .02, .8)), .55, .2)


def pelita_death():  # nyala padam: desis, lalu embusan tipis
    return fit(mix((decay(c(STEAM.format(2), 1.1, .85), 3), 0, .9), (c("spell_fire_05.ogg", .7, .9), 0, .8),
                   (c("scream_02.ogg", .5, 1.5), .04, .22)), 1.1, .5)


def biarawan_cast():
    return fit(mix((c("fs878247_glass_ping.mp3", .5, .85), 0, .8), (highpass(c("LedasLuzta33.ogg", .4, 1.3), 1200), 0, .5),
                   (c("swish-3.wav", .3, 1.2), 0, .5)), .55, .25)


def biarawan_death():
    return fit(mix((c("LedasLuzta2.ogg", 1.1, .8), 0, 1), (c("Deep Break 7.wav", .7, 1.1), 0, .5), (c(GHOST, 1.1, 1.3, .8), .05, .3)), 1.15, .4)


def jubah_blink():
    return fit(mix((c("fs802725_magic_whoosh.mp3", .5, 1.2), 0, .9), (c(STUN, .18, 1.2, .3), .05, .5)), .5, .2)


def jubah_telegraph():  # gemercik makin rapat selama 0,6 dtk telegraph
    return swell(cut(mix((highpass(c(STUN, .6, .9, .3), 400), 0, .8), (c(TESLA, .6, 1.1, .5), 0, .6))), .25)


def jubah_bolt():
    return fit(mix((c(GUN, .6, 1), 0, 1), (decay(c(THUNDER, .9, 1.1), 3), 0, .8), (c("Deep Break 6.wav", .5, .8), 0, .4)), .95, .4)


def jubah_death():
    return fit(mix((c("fs428336_canvas_snap.mp3", .6, .75), 0, 1), (decay(c(STUN, .9, .7, .3), 4), .05, .45), (c("bfh1_hit_05.ogg", .4, .7), .28, .7)), 1.1, .4)


def mimik_mark():  # engsel kayu menggeram
    return swell(cut(mix((c("fs647646_door_creak.mp3", .4, 1.5), 0, 1), (c("monster_03.ogg", .4, .9), 0, .5))), .35)


def mimik_land():
    return fit(mix((c("bfh1_wood_hit_02.ogg", .4, .7), 0, 1), (c("eat_04.ogg", .35, .8), .02, .6), (c("bfh1_hit_08.ogg", .4, .7), 0, .5)), .5, .2)


def mimik_death():
    return fit(mix((c("bfh1_wood_breaking_02.ogg", .9, .85), 0, .9), (c("creature_slime_02.ogg", .7, .75), .08, .8), (c("creature_hurt_01.ogg", .8, .75), 0, .7)), 1.15, .35)


# ---------- boss ----------
def bones(n, span, seed):
    r = np.random.default_rng(seed)
    return [(c(f"{r.integers(10)}.ogg", None, r.uniform(.6, 1)), i * span / n + r.uniform(0, .05), r.uniform(.4, .8)) for i in range(n)]


def ossuarium_intro():
    return fit(mix(*bones(12, 1.3, 3), (c("creature_roar_02.ogg", None, .55), .9, 1), (c("Deep Break 4.wav", None, .6), 1., .8)), 2.8, .7)


def ossuarium_death():
    return fit(mix((c("creature_roar_02.ogg", None, .45), 0, .9), (c("Deep Break 6.wav", None, .55), .3, 1), (c("bfh1_rock_breaking_01.ogg", None, .6), .5, .8),
                   *[(x, t + .6, g * .9) for x, t, g in bones(16, 1.4, 5)]), 2.9, .7)


def pemungut_intro():  # rantai diseret, lalu napas
    return fit(mix((c("chain_03.ogg", None, .7), 0, .7), (c("chain_01.ogg", None, .6), .5, .6), (c("chain_03.ogg", None, .55), .9, .7),
                   (c(GHOST, 2.2, .75, .5, fade=.6), .4, .9), (c(GONG, 1.8, 1.4), .9, .5)), 2.8, .8)


def pemungut_death():
    return fit(mix((c("scream_01.ogg", None, .55), 0, .9), (c("bfh1_metal_falling_01.ogg", None, .7), .7, .7), (c("chain_03.ogg", None, .6), 1., .7),
                   (c("bfh1_hit_05.ogg", None, .5), 1.1, .8), (c(GHOST, 1.8, .7, .8, fade=.8), 1., .6)), 2.9, .8)


def pemadam_intro():  # semua nyala tersedot, lalu geraman
    suck = swell(cut(mix((c(STEAM.format(1), 1.2, .6)[::-1], 0, .7), (c("spell_fire_03.ogg", 1.2, .7)[::-1], 0, .8))), .1)
    return fit(mix((suck, 0, .8), (c("monster_04.ogg", None, .6), 1., 1), (c(GONG, 2, .7), 1.15, .9)), 3, .9)


def pemadam_death():
    return fit(mix((c("monster_07.ogg", None, .45), 0, 1), (decay(c(THUNDER, 2.6, .6), 1), .1, .8), (decay(c(STEAM.format(3), 1.8, .6), 1.2), .9, .6),
                   (c(BELL, 2, .5), 1.2, .5)), 3, 1)


def guru_intro():
    return fit(mix((c(BELL, 2.8, 1), 0, .9), (c(BELL, 2.2, 1.0595), .55, .6), (c(GHOST, 2.4, .85, .6, fade=.8), .2, .7), (c("swish-5.wav", None, .5), .1, .5)), 2.9, 1)


def guru_death():  # motifnya turun dan berhenti
    return fit(mix((c(BELL, 2.8, 1), 0, .8), (c(BELL, 2.2, 1.0595), .5, .7), (c(BELL, 2, .75), 1., 1), (c(GHOST, 2.4, .65, .6, fade=1), .4, .7),
                   (c("fs428336_canvas_snap.mp3", None, .5), .9, .5)), 3, 1)


def light_burst():
    return fit(mix((c(GUN, .7, .8), 0, 1), (decay(c(THUNDER, 1.1, .8), 2.5), 0, 1), (c(FS.format(12), .8, .9), .02, .5)), 1.15, .5)


# ---------- pemain ----------
def dash():
    return fit(mix((c("swish-9.wav", .33, .8), 0, 1), (lowpass(c("fs428336_canvas_snap.mp3", .25, 1.2), 2500), 0, .25)), .33, .12)


def heartbeat():
    return fit(lowpass(c(DRUM, None, .9), 400), .68, .15)


def player_death():
    return fit(mix((c("hurt_04.mp3", None, .8), 0, .7), (c("bfh1_hit_05.ogg", None, .5), .12, 1), (decay(c(STEAM.format(4), 1.5, .6), 2), .25, .5),
                   (c(BELL, 1.7, .5), .12, .6)), 1.9, .8)


# ---------- dunia ----------
def gate_close():
    return fit(mix((c("chain_03.ogg", .5, .9), 0, .5), (c("fs530061_gate_slam.mp3", 1., .9), .14, 1), (c("Deep Break 6.wav", .6, .7), .15, .4)), 1.15, .5)


def gate_open():
    return fit(mix((c("chain_03.ogg", None, .8), 0, .8), (c("chain_01.ogg", None, .75), .35, .7), (c("bfh1_metal_hit_02.ogg", None, .7), .75, .9),
                   (lowpass(c("stones_03.ogg", .9, .7), 3000), .05, .5)), 1.15, .3)


def chest_open():
    return fit(mix((c("lock_02.ogg", None, .8), 0, .8), (c("fs647646_door_creak.mp3", None, .95), .22, .8), (c("bfh1_wood_hit_01.ogg", None, .7), 1., .9)), 1.4, .25)


def curse():
    return fit(mix((swell(c("scream_02.ogg", .9, .7)[::-1]), 0, .7), (c(GHOST, 1.5, .8, .6, fade=.6), .2, .7), (c(BELL, 1.2, .7071), .75, 1)), 1.75, .7)


def sealed_appear():
    return fit(mix((c("bfh1_rock_breaking_02.ogg", None, .5), 0, .9), (c("stones_03.ogg", None, .45), .2, .7), (c("Deep Break 9.wav", None, .5), 0, .8),
                   (c(BELL, 1.7, .5), .45, .7)), 2.15, .8)


def sealed_enter():
    return fit(mix((swell(c(GHOST, 1.3, .6, .4)[::-1]), 0, .8), (c("fs802725_magic_whoosh.mp3", None, .55), .7, .9), (c(GONG, 1.1, .7), .85, .5)), 1.95, .6)


def furnace():
    return fit(mix((c("spell_fire_03.ogg", None, .75), 0, 1), (c(FS.format(5), 1.8, .8), .05, .8), (c("bfh1_hit_05.ogg", None, .6), .05, .5)), 1.95, .9)


# ---------- menu ----------
def menu_move():
    return fit(c("Menu Move.mp3"), .18, .12)


def menu_confirm():
    return fit(c("Menu Confirm.mp3"), .25, .15)


def menu_back():
    return fit(c("Menu Move.mp3", None, .7), .22, .14)


# ---------- pratinjau ----------
GROUPS = {"1_musuh": "pelita_windup pelita_dive pelita_death biarawan_cast biarawan_death jubah_blink jubah_telegraph jubah_bolt jubah_death mimik_mark mimik_land mimik_death",
          "2_boss": "ossuarium_intro ossuarium_death pemungut_intro pemungut_death pemadam_intro pemadam_death guru_intro guru_death",
          "3_pemain_dunia": "dash heartbeat player_death light_burst gate_close gate_open chest_open curse sealed_appear sealed_enter furnace",
          "4_menu": "menu_move menu_confirm menu_back"}


def preview(src, out):
    Path(out).mkdir(parents=True, exist_ok=True)
    for group, names in GROUPS.items():
        parts, at = [], 0
        print(group)
        for name in names.split():
            with wave.open(str(Path(src) / f"sfx_{name}.wav")) as w:
                x = np.frombuffer(w.readframes(w.getnframes()), "<i2") / 32768
            print(f"  {at:5.1f} dtk  {name}")
            parts += [x, np.zeros(int(.6 * SR))]
            at += len(x) / SR + .6
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(SR), "-ac", "1", "-i", "-", "-b:a", "160k", str(Path(out) / f"{group}.mp3")],
                       input=np.concatenate(parts).astype(np.float32).tobytes(), check=True)


def build(raw, out):
    k.RAW = Path(raw)
    for name in LIMIT:
        save(Path(out), f"sfx_{name}", cut(globals()[name](), fade=0))
    check(out)


if __name__ == "__main__":
    if sys.argv[1] == "--check":
        check(sys.argv[2])
    elif sys.argv[1] == "--preview":
        preview(*sys.argv[2:4])
    else:
        build(*sys.argv[1:3])
