using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Pemutar musik berlapis, satu per scene (spec M5c-1 §6). Keadaan run dibaca tiap frame, MusicScore memutuskan lagu
    // dan volume lapisan. Semua lapisan dijadwalkan pada dspTime yang sama dan terus berjalan; hanya volumenya berubah.
    public class MusicDirector : MonoBehaviour
    {
        const float DuckRecovery = 0.6f, GainSpeed = 3f, ScheduleLead = 0.1f;

        [SerializeField] MusicTrack title, crypt, dawn, fallen;
        [SerializeField] bool titleScene;

        // Lagu yang sedang berjalan atau sedang memudar.
        class Deck
        {
            public MusicTrack track;
            public readonly List<AudioSource> sources = new List<AudioSource>();
            public float[] levels;
            public float gain, fadeOut;
            public double at;
            public float startedAt; // waktu nyata, untuk tahu apakah lagu sekali putar sudah habis
        }

        static readonly AudioSource[] None = new AudioSource[0];

        Deck deck, leaving;
        FloorDirector floor;
        FinaleDirector finale;
        FloorRoom room;
        float duck = 1f, duckDepth;

        internal MusicState State { get; } = new MusicState();
        internal MusicTrack BossTrack { get; set; }
        internal MusicTrack Playing => deck?.track;
        internal IReadOnlyList<AudioSource> Sources => deck != null ? deck.sources : (IReadOnlyList<AudioSource>)None;
        internal double ScheduledAt => deck?.at ?? 0;
        internal float Duck => duck;

        internal void Configure(MusicTrack title, MusicTrack crypt, MusicTrack dawn, MusicTrack fallen, bool titleScene)
        {
            this.title = title; this.crypt = crypt; this.dawn = dawn; this.fallen = fallen; this.titleScene = titleScene;
        }

        void OnEnable()
        {
            FeedbackPlayer.Ducked += OnDucked;
            AudioSettings.OnAudioConfigurationChanged += OnAudioReset;
        }

        void OnDisable()
        {
            FeedbackPlayer.Ducked -= OnDucked;
            AudioSettings.OnAudioConfigurationChanged -= OnAudioReset;
        }

        void Start()
        {
            State.title = titleScene;
            floor = FindFirstObjectByType<FloorDirector>();
            if (floor != null) finale = floor.GetComponent<FinaleDirector>();
        }

        void Update()
        {
            State.story = StoryPlayer.IsPlaying;
            ReadFloor();
            var pick = MusicScore.Pick(State);
            var track = TrackOf(pick.slot);
            if (track != Playing) Switch(track, pick);
            float dt = Time.unscaledDeltaTime;
            duck = Mathf.MoveTowards(duck, 1f, duckDepth / DuckRecovery * dt);
            if (deck != null && AudioSettings.dspTime >= deck.at) deck.gain = Mathf.MoveTowards(deck.gain, pick.gain, GainSpeed * dt);
            if (deck != null) Mix(deck, dt);
            if (leaving == null) return;
            leaving.gain = Mathf.MoveTowards(leaving.gain, 0f, dt / leaving.fadeOut);
            Mix(leaving, 0f);
            if (leaving.gain <= 0f) Drop(ref leaving);
        }

        void ReadFloor()
        {
            if (floor == null) return;
            State.paused = PauseMenu.IsOpen || SlotChooser.IsOpen;
            State.dead = floor.PlayerDead;
            State.deepest = finale != null && finale.InDeepest;
            State.won = finale != null && finale.GuruDown;
            State.aftermath = RunSession.Current != null && RunSession.Current.PemadamDown;
            State.wave = floor.WaveInRoom;
            if (floor.Current != null)
            {
                State.arena = floor.InCombat && floor.IsArena(floor.Current);
                State.locked = floor.InCombat && !State.arena;
                if (floor.Current != room) // variasi berganti saat layar gelap, bukan di tengah ruangan
                {
                    room = floor.Current;
                    State.variant = MusicScore.VariantFor(floor.Progress.Cleared);
                }
            }
            var boss = State.deepest && finale.Guru != null && finale.Guru.gameObject.activeInHierarchy ? finale.Guru : floor.ActiveMiniBoss;
            State.bossActive = boss != null;
            State.bossPhase = boss != null ? boss.Phase : 0;
            if (boss != null) BossTrack = boss.Definition.music;
        }

        MusicTrack TrackOf(MusicSlot slot)
        {
            switch (slot)
            {
                case MusicSlot.Title: return title;
                case MusicSlot.Crypt: return crypt;
                case MusicSlot.Boss: return BossTrack;
                case MusicSlot.Dawn: return dawn;
                case MusicSlot.Fallen: return fallen;
                default: return null;
            }
        }

        void Switch(MusicTrack track, MusicPick pick)
        {
            Drop(ref leaving); // paling banyak satu lagu lama
            leaving = deck;
            if (leaving != null) leaving.fadeOut = Mathf.Max(0.05f, pick.fadeOut);
            deck = null;
            if (track == null) return;
            deck = new Deck { track = track, levels = new float[track.layers.Length] };
            for (int i = 0; i < track.layers.Length; i++)
            {
                var s = gameObject.AddComponent<AudioSource>();
                s.clip = track.layers[i].clip;
                s.loop = track.loop;
                s.playOnAwake = false;
                s.spatialBlend = 0f;
                s.priority = 0; // musik tidak boleh dibuang saat bunyi penuh
                s.volume = 0f;
                deck.sources.Add(s);
                deck.levels[i] = MusicScore.Layer(track.layers[i], State);
            }
            // Dengung eksplorasi dinaikkan sebentar supaya tidak menyentak; lagu boss dan akhir run langsung penuh.
            deck.gain = pick.slot == MusicSlot.Title || pick.slot == MusicSlot.Crypt ? 0f : pick.gain;
            Schedule(deck, pick.delay);
        }

        static void Schedule(Deck d, float delay)
        {
            d.at = AudioSettings.dspTime + ScheduleLead + delay;
            d.startedAt = Time.realtimeSinceStartup + ScheduleLead + delay;
            foreach (var s in d.sources) if (s.clip != null) s.PlayScheduled(d.at);
        }

        void Mix(Deck d, float dt)
        {
            float master = d.gain * duck * GameAudio.MusicGain;
            for (int i = 0; i < d.sources.Count; i++)
            {
                var layer = d.track.layers[i];
                float target = MusicScore.Layer(layer, State);
                if (dt > 0f) d.levels[i] = Mathf.MoveTowards(d.levels[i], target, dt / MusicScore.FadeSeconds(layer.role, target > d.levels[i]));
                d.sources[i].volume = d.levels[i] * master;
            }
        }

        static void Drop(ref Deck d)
        {
            if (d == null) return;
            foreach (var s in d.sources) if (s != null) { s.Stop(); Destroy(s); }
            d = null;
        }

        void OnDucked(float depth)
        {
            if (1f - depth >= duck) return; // sudah lebih redup
            duck = 1f - depth;
            duckDepth = depth;
        }

        void OnAudioReset(bool deviceChanged) => Restart();

        // Headphone dicabut atau dipasang: Unity menghentikan semua sumber. Lagu yang sama dijadwalkan lagi dari awal.
        internal void Restart()
        {
            Drop(ref leaving);
            if (deck == null) return;
            bool over = !deck.track.loop && deck.sources.TrueForAll(s => s.clip == null || Time.realtimeSinceStartup - deck.startedAt > s.clip.length);
            if (!over) Schedule(deck, 0f);
        }
    }
}
