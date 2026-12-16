# Synthesizing dark game music in Python and playing it adaptively in Unity 6

Evidence tags: **[S]** = seen only as a search-result summary, page not opened. Untagged = page text read. "Inferences" are our own proposals, not sourced values.

## Which synthesis methods sound natural?

### Takeaway
Spread each harmonic into a band (PADsynth) for drones, strings and choir; use modal/additive synthesis with separate decays for bells and drums; put everything in one decaying-noise reverb.

### Cited Findings
**Drones, strings, choir: PADsynth**
- Method: build one large amplitude spectrum, spread each harmonic over a band, randomize phases, do one inverse FFT. The result is "a perfectly looped wavetable". In natural choirs and ensembles, bandwidth is proportional to harmonic frequency; a Gaussian profile sounds most natural — [Wikibooks, PADsynth](https://en.wikibooks.org/wiki/ZynAddSubFX/PADsynth/Algorithm)
- Ensemble patches layer two sawtooths, detuned by only about 4 cents on a Roland JX10, plus chorus, low-pass filter and slow attack — [SOS, PWM & String Sounds](https://www.soundonsound.com/techniques/synthesizing-strings-pwm-string-sounds)

**Solo bowed strings**
- Use a sawtooth, a non-zero attack and release (otherwise organ-like), vibrato that fades in after the note starts, and fixed body resonances: two strong low ones, a plateau across a few kHz, then a gentle roll-off. Even slight resonance on the main filter sounded electronic — [SOS, Practical Bowed Strings](https://www.soundonsound.com/techniques/practical-bowed-string-synthesis-continued)
- Vibrato is typically 4-7 Hz [S] — [Wikipedia](https://en.wikipedia.org/wiki/Vibrato).

**Choir formants** (Csound table, secondary copies that partly disagree on bandwidth) [S] — [Haskell port](https://hackage.haskell.org/package/hsc3-lang-0.13/src/Sound/SC3/Lang/Data/Vowel.hs)

| Voice | Centre Hz | Level dB | Bandwidth Hz |
|---|---|---|---|
| Bass "a" | 600, 1040, 2250, 2450, 2750 | 0, -7, -9, -9, -20 | 60, 70, 110, 120, 130 |
| Bass "o" | 400, 750, 2400, 2600, 2900 | 0, -11, -21, -20, -40 | 40, 80, 100, 120, 120 |

**Plucked strings**
- Karplus-Strong: a delay line filled with noise, with a one-zero loss filter in the loop. Low-pass the noise burst; its cutoff acts as a dynamics control, because real strings are brighter when louder — [J. O. Smith, PASP](https://ccrma.stanford.edu/~jos/pasp/Karplus_Strong_Algorithm.html)

**Bells**
- Three stages: a short inharmonic strike, a strike note whose main partials can sit at 2:3:4, and a lingering hum an octave below. Near-identical partial pairs beat and cause the warble. The SOS patch uses about six sines, a separate short FM clapper and a slightly detuned hum — [SOS, Synthesizing Bells](https://www.soundonsound.com/techniques/synthesizing-bells)

**Low drums (timpani)**
- Partials 1 : 1.50 : 1.98 : 2.44; amplitudes about 5:4:3:1; relative decays about 45, 73, 91, 84%, so the principal dies first. Add a short, high-passed inharmonic burst for the hit; the filter should darken as the note decays — [SOS, Timpani](https://www.soundonsound.com/techniques/practical-percussion-synthesis-timpani)

**Reverb impulse response**
- T60 is the time to fall 60 dB. The first ~100 ms is usually treated as sparse early reflections. The tail can be treated statistically; highs must decay faster than lows; T60 should be adjustable in at least three bands. Aim for at least 1,000 echoes/s, or 10,000 for impulsive sounds — [CCRMA reverb slides](https://ccrma.stanford.edu/realsimple/Reverb/Reverb_2up.pdf)

### Inferences
Starting values to tune by ear:
- Drone: PADsynth, 20-60 cents, 2-4 octave-related voices, slow independent level and filter drift. Choir: same, shaped by the formant table. Section strings: PADsynth plus 0.3-1.5 s attacks, with a new random seed per note and channel.
- Reverb: per-band Gaussian noise × `10**(-3*t/T60)`. Try T60 of 4-5 s low, 3 s mid, 1.2 s high; 20-40 ms pre-delay; 8-15 early taps; independent left/right noise. High-pass the reverb send near 120-150 Hz.
- Exposed solo violin or sung melody is the likeliest to sound fake. Give it to bells, plucked strings or a blurred pad.
- After the SFX rejection, test one 20-30 s sample with the user first. CC0 drum and bell hits are the fallback allowed by project rules.

### Gaps
- No source ranks these methods by realism; SOS gives many settings only in figures.

## Harmony and rhythm for dread

### Takeaway
Best-supported tools: minor second/flat second, tritone, low register and ambiguity. Evidence for a "fear tempo" is weak.

### Cited Findings
- Phrygian is natural minor with the second lowered a semitone [S] — [Wikipedia](https://en.wikipedia.org/wiki/Phrygian_mode). A Leeds thesis covers the flat second in film as a "sinister and threatening" signifier [S; PDF too large to open] — [Moore](https://etheses.whiterose.ac.uk/5696/1/The%20Other%20Leading%20Note.pdf)
- Examples: alternating minor second (*Jaws*), tritone E-B♭ (*Twilight Zone*), 5/4 and shifting minor keys (*Halloween*), droning synths (*The Shining*), foreboding low frequencies — [Splice](https://splice.com/blog/music-production-elements-horror-themes)
- One 2026 study reportedly used minor-mode fear music averaging about 120 BPM [S; access blocked] — [Lua et al.](https://centaur.reading.ac.uk/129785/1/Lua%20et%20al.%2C%202026.pdf).

### Inferences
Proposed plan, all layers on D:
- **Exploration:** D pedal, D Phrygian (D E♭ F G A B♭ C), about 60 BPM, quiet D-E♭ rub, rare bell notes with 4-8 bars of space.
- **Combat:** same tempo grid, felt at double time (120): low drums and a D-D-E♭-D ostinato. Keep it on the pedal so it fits any exploration bar.
- **Boss:** separate piece, about 120-140 BPM; tritone D-A♭, harmonic-minor C♯ at cadences, clusters at phase changes.

### Gaps
- No strong source on pedal points, clusters, Locrian or boss tempo.

## Mixing, loudness, fatigue and humanization

### Takeaway
Published loudness targets apply to the whole game mix, not the music alone. Keep music below SFX and vary its layers.

### Cited Findings
- Sony-derived target: -24 LUFS ±2 for home, -18 ±2 for portable, true peak at most -1 dBTP, measured over at least 30 minutes [S] — [Audiokinetic](https://audiokinetic.com/en/mastering-a-game-with-wwise-part1).
- Reducing only the conflicting band, instead of ducking everything, keeps the rest of the soundscape (shown for dialogue) [S] — [Audiokinetic](https://www.audiokinetic.com/en/blog/surgical-dialogue-mix)
- Synced vertical layers, exposed selectively, vary intensity and reduce repetition — [Phillips, Game Developer](https://www.gamedeveloper.com/blogs/pure-vertical-layering-for-game-music-composers-from-spyder-to-sackboy-gdc-2021-)
- Jazz-trio listeners preferred reduced asynchronies, under 19 ms, over both original and fully quantized timing [S] — [PMC5706983](https://pmc.ncbi.nlm.nih.gov/articles/PMC5706983/)

### Inferences
- Start exploration music near -28 to -30 LUFS and combat/boss near -24 to -26, then set levels against real SFX. Check peaks on the summed layers.
- Dip music 2-4 dB around 2-4 kHz, where fire, hits and telegraphs need to be heard. Keep sub-bass below 120 Hz mono.
- Laptop speakers lose the lowest octave: add harmonics at 150-400 Hz and test on both speakers and headphones.
- Make loops 90-120 s or longer, with no memorable event near the seam. Use Gaussian timing offsets (5-15 ms drums, 15-40 ms pads); tie velocity to brightness.

### Gaps
- No authoritative LUFS target for a music stem or a noisy booth.

## Seamless loops

### Takeaway
Make the audio periodic in Python, export WAV, and avoid MP3.

### Cited Findings
- Forum users report MP3 gaps caused by frame padding, fixed by WAV. OGG is recommended by some, yet one 2020 report (Unity 2019.4) still heard a hiccup. — [Unity Discussions](https://discussions.unity.com/t/is-gapless-audio-looping-possible-in-unity/496401)

### Inferences
- Choose an exact integer length: `N = round(bars*beats*60/bpm*sr)`. All layers must share the same N and sample rate.
- Wrap events modulo N, then apply reverb by **circular convolution** (`irfft(rfft(x)*rfft(ir_wrapped), N)`), folding an IR longer than N. The tail then lands at the loop start without a crossfade. Checked numerically: it matches the steady state of a repeated loop to ~1e-14, even with an IR longer than N. Fade in on first play, because the tail is already present.
- Every LFO needs a whole number of cycles in N. Recursive filters need a warm-up: process two copies and keep the second. So does a limiter.

### Gaps
- Vorbis looping is not addressed on the 6000.3 pages read; test it in a build.

## Unity 6 playback

### Takeaway
Start all same-length loops at one future `dspTime`, keep them running, and change only volume.

### Cited Findings
- `PlayScheduled` uses the absolute `AudioSettings.dspTime` timeline, frame-rate independent, the preferred way to stitch clips. Schedule at least ~100-200 ms ahead; the example uses about 1 s and two alternating sources — [PlayScheduled, 6000.3](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/audiosource/playscheduled)
- `dspTime` is a double based on processed samples and stops while audio is paused — [dspTime](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/audiosettings/dsptime)
- `AudioMixer.SetFloat` takes an exposed parameter away from snapshots from then on. Do not call it in `Awake` or `OnEnable`; use `Start` or later. The example's volume range is -80 to +20 dB — [SetFloat](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/audio/audiomixer/setfloat)
- Decompress On Load uses ~10× the memory of the Vorbis file; Compressed In Memory decodes on the mixer thread; Streaming costs ~200 KB per clip and decodes on its own thread. PCM has the highest quality and is light on CPU. Without preload, `Play` can be delayed — [AudioClip, 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/audio/reference/class-audio-clip)

### Inferences
- Slider to decibels: `dB = 20*log10(max(v, 0.0001))`, which gives 0 to -80 dB.
- Simplest design: one looping source each for exploration and combat, both scheduled at `dspTime + 0.5`; fade combat with `AudioSource.volume` (about 0.5-1 s in, 2-4 s out). Schedule the boss theme on a bar line. Reserve mixer `SetFloat` for the player's music slider.
- Import: preload on. PCM is the safe first choice for looping; 16-bit/44.1 kHz stereo costs about 10 MB per minute, acceptable for a few loops on laptops.
- Project check: `AudioManager.asset` allows 32 real voices; give music the highest priority.

### Gaps
- Not tested in this project: long-run layer sync and Vorbis seams. Unity's page does not state snapshot transition curves or `timeScale` behaviour.
