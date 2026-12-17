using System;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Runecrypt.Game
{
    // Pemutar cerita pembuka di atas layar judul (spec M5c-2 §6). Apa pun yang terjadi (habis, dilewati, video gagal),
    // `done` dipanggil tepat satu kali dan layar tetap hitam sampai scene berganti.
    public class StoryPlayer : MonoBehaviour
    {
        const int Order = 50; // di atas semua menu judul
        const float SkipGuard = 0.5f, HintSeconds = 4f, EndSlack = 3f, StallSeconds = 3f;

        public static bool IsPlaying { get; private set; }
        public static void ResetStatics() => IsPlaying = false;

        internal Func<bool> Held { get; set; } = AnyHeld;
        internal float PrepareTimeout { get; set; } = 3f;
        internal VideoPlayer Video { get; private set; }
        internal Text Caption { get; private set; }

        StoryDefinition story;
        Action done;
        SkipGate gate;
        RawImage picture;
        GameObject hint;
        RenderTexture screen;
        float elapsed, playing, stalled;
        long lastFrame = -1;
        bool finished;

        public void Play(StoryDefinition def, Action onDone)
        {
            story = def;
            done = onDone;
            gate = new SkipGate(SkipGuard);
            IsPlaying = true;
            BuildUi();
            if (def.clip == null) { Fail("story has no video clip"); return; }

            screen = new RenderTexture(1920, 1080, 0);
            picture.texture = screen;
            var sound = gameObject.AddComponent<AudioSource>();
            sound.playOnAwake = false;
            sound.spatialBlend = 0f;
            sound.priority = 0;
            sound.volume = GameAudio.MusicGain;
            Video = gameObject.AddComponent<VideoPlayer>();
            Video.playOnAwake = false;
            Video.isLooping = false;
            Video.skipOnDrop = true;
            Video.renderMode = VideoRenderMode.RenderTexture;
            Video.targetTexture = screen;
            Video.audioOutputMode = VideoAudioOutputMode.AudioSource;
            Video.controlledAudioTrackCount = 1;
            Video.SetTargetAudioSource(0, sound);
            Video.source = VideoSource.VideoClip;
            Video.clip = def.clip;
            Video.prepareCompleted += v => { if (!finished) v.Play(); };
            Video.loopPointReached += _ => Finish();
            Video.errorReceived += (_, message) => Fail(message);
            Video.Prepare();
        }

        void Update()
        {
            if (finished || story == null) return;
            float dt = Time.unscaledDeltaTime;
            elapsed += dt;
            if (gate.Tick(dt, Held())) { Finish(); return; }
            if (!Video.isPrepared)
            {
                if (elapsed >= PrepareTimeout) Fail("video not ready after " + PrepareTimeout + " s");
                return;
            }
            playing += dt;
            if (playing > story.clip.length + EndSlack) { Fail("video did not end in time"); return; }
            stalled = Video.frame != lastFrame ? 0f : stalled + Mathf.Min(dt, 0.1f); // dibatasi: satu hentakan panjang bukan macet
            lastFrame = Video.frame;
            if (stalled >= StallSeconds) { Fail("video stopped showing frames"); return; }
            picture.enabled = Video.frame >= 0; // sebelum gambar pertama, tekstur masih berisi sampah
            Caption.text = story.LineAt(Video.time);
            hint.SetActive(playing < HintSeconds);
        }

        void Fail(string why)
        {
            if (finished) return;
            Debug.LogWarning("[Story] " + why + "; loading the floor.");
            Finish();
        }

        void Finish()
        {
            if (finished) return;
            finished = true;
            if (Video != null) Video.Stop();
            picture.enabled = false;
            Caption.text = "";
            hint.SetActive(false);
            IsPlaying = false;
            done?.Invoke();
        }

        void OnDestroy()
        {
            if (!finished) IsPlaying = false;
            if (screen != null) screen.Release();
        }

        static bool AnyHeld()
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            var mouse = Mouse.current;
            return (kb != null && (kb.enterKey.isPressed || kb.numpadEnterKey.isPressed || kb.spaceKey.isPressed || kb.fKey.isPressed || kb.escapeKey.isPressed))
                || (mouse != null && mouse.leftButton.isPressed)
                || (pad != null && (pad.buttonSouth.isPressed || pad.buttonEast.isPressed || pad.buttonWest.isPressed || pad.startButton.isPressed));
        }

        // Kanvas 320x180: satu piksel font = satu piksel gambar cerita. Expand = layar selain 16:9 mendapat pita hitam.
        void BuildUi()
        {
            MenuKit.Canvas(gameObject, Order);
            var scaler = GetComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(320f, 180f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            MenuKit.Box("Black", transform, Vector2.zero, Vector2.zero, Color.black, true);
            var rt = new GameObject("Picture", typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.sizeDelta = new Vector2(320f, 180f);
            picture = rt.gameObject.AddComponent<RawImage>();
            picture.raycastTarget = false;
            picture.enabled = false;
            Caption = MenuKit.Label(rt, new Vector2(0f, -81f), new Vector2(310f, 12f), PixelFonts.Lilin, MenuKit.Bone, TextAnchor.MiddleCenter);
            var skip = MenuKit.Label(rt, new Vector2(0f, -81f), new Vector2(310f, 12f), PixelFonts.Lilin, MenuKit.Muted, TextAnchor.MiddleRight);
            skip.text = "PRESS TO SKIP";
            hint = skip.gameObject;
        }
    }
}
