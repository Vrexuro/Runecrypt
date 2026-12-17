using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Pemutar cutscene (spec M5b §9): menjalankan langkah satu per satu dengan waktu nyata.
    // Selama main: pemain diam, jam run ditahan. Esc/Start membuka jeda dan pemutar ikut berhenti.
    // Skip: tahan Confirm/Interact 1 dtk setelah jeda pengaman 0,5 dtk, dan tombol harus sempat dilepas dulu.
    // Definisi dengan tapToSkip cukup sekali tekan (M5c-2, cutscene peti).
    // Pemain tumbang: pemutar berhenti dan melepas semuanya tanpa menjalankan langkah sisa.
    public class CutscenePlayer : MonoBehaviour
    {
        public const float HoldToSkip = 1f, SkipGuard = 0.5f;
        const int Order = 25; // di atas HUD (10), di bawah jeda (30) dan layar akhir (40)
        const float BarHeight = 30f, PortraitSize = 40f;

        public static bool IsPlaying { get; private set; }
        static readonly HashSet<string> watched = new HashSet<string>();
        public static bool Watched(string id) => watched.Contains(id);
        public static void MarkWatched(string id) => watched.Add(id);
        internal static bool? SkipHeldOverride { get; set; }
        internal static bool? TapOverride { get; set; }

        public static void ResetStatics()
        {
            StopStatics();
            watched.Clear();
        }

        internal static void StopStatics()
        {
            IsPlaying = false;
            SkipHeldOverride = null;
            TapOverride = null;
        }

        // Satu pemutar per scene, dipakai bersama oleh peti dan akhir run.
        public static CutscenePlayer GetOrCreate()
        {
            var p = FindFirstObjectByType<CutscenePlayer>();
            return p != null ? p : new GameObject("Cutscene").AddComponent<CutscenePlayer>();
        }

        internal bool TapThisFrame { get; private set; }
        internal bool LetterboxShown => letterbox > 0f;
        internal bool Skipped { get; private set; }

        RectTransform top, bottom, lineBox, nameTab, skipRoot;
        Image flash, fade, skipFill, portrait;
        Text lineText, speakerText, titleText, skipHint;
        float letterbox;

        internal float Letterbox
        {
            get => letterbox;
            set
            {
                letterbox = Mathf.Clamp01(value);
                if (top == null) return;
                top.sizeDelta = new Vector2(0f, BarHeight * letterbox);
                bottom.sizeDelta = new Vector2(0f, BarHeight * letterbox);
            }
        }

        internal float Flash
        {
            get => flash != null ? flash.color.a : 0f;
            set { if (flash != null) flash.color = new Color(1f, 1f, 1f, Mathf.Clamp01(value)); }
        }

        internal float Fade
        {
            get => fade != null ? fade.color.a : 0f;
            set { if (fade != null) fade.color = new Color(0f, 0f, 0f, Mathf.Clamp01(value)); }
        }

        internal void ShowLine(string speaker, string text, Sprite face = null)
        {
            lineBox.gameObject.SetActive(true);
            speakerText.text = speaker ?? "";
            nameTab.gameObject.SetActive(!string.IsNullOrEmpty(speaker));
            portrait.transform.parent.gameObject.SetActive(face != null);
            portrait.sprite = face;
            float left = face != null ? PortraitSize + 14f : 10f; // teks mulai di kanan potret
            lineText.rectTransform.offsetMin = new Vector2(left, 3f);
            lineText.rectTransform.offsetMax = new Vector2(-8f, -7f);
            lineText.text = text;
        }

        internal RectTransform LineBox => lineBox;
        internal RectTransform NameTab => nameTab;
        internal RectTransform SkipRoot => skipRoot;
        internal Sprite Portrait => lineBox.gameObject.activeSelf && portrait.isActiveAndEnabled ? portrait.sprite : null;

        internal void HideLine() { if (lineBox != null) lineBox.gameObject.SetActive(false); }

        internal void ShowTitle(string title)
        {
            if (titleText == null) return;
            titleText.text = title ?? "";
            titleText.gameObject.SetActive(!string.IsNullOrEmpty(title));
        }

        void Awake() => BuildUi();

        public IEnumerator Run(CutsceneDefinition def, CutsceneContext ctx)
        {
            ctx.Player = this;
            var list = Watched(def.id) && def.shortSteps != null && def.shortSteps.Count > 0 ? def.shortSteps : def.steps;
            MarkWatched(def.id);
            IsPlaying = true;
            Skipped = false;
            if (PlayerController.Instance != null) PlayerController.Instance.CancelHeldSkills(); // lepas tombol selama cutscene tidak tercatat
            SetSkipHint(def.tapToSkip ? "PRESS TO SKIP" : "HOLD TO SKIP");
            var session = RunSession.Current;
            if (session != null) session.ClockHeld = true;

            float elapsed = 0f, held = 0f;
            bool armed = false;
            int i = 0;
            IEnumerator current = null;
            while (i < list.Count)
            {
                if (Aborted()) { Release(ctx, true); yield break; }
                if (PauseMenu.IsOpen) { held = 0f; TapThisFrame = false; ShowSkip(0f, false); yield return null; continue; }

                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                bool down = SkipHeld();
                if (!down) armed = true;
                held = armed && down && elapsed >= SkipGuard ? held + dt : 0f;
                TapThisFrame = armed && Tapped();
                ShowSkip(held / HoldToSkip, elapsed >= SkipGuard);
                if (held >= HoldToSkip || (def.tapToSkip && TapThisFrame && elapsed >= SkipGuard))
                {
                    Skipped = true;
                    for (int j = i; j < list.Count; j++) list[j].Complete(ctx);
                    break;
                }

                current ??= list[i].Play(ctx);
                if (!current.MoveNext()) { current = null; i++; continue; } // langkah instan berantai di frame yang sama
                yield return null;
            }
            Release(ctx, false);
        }

        bool Aborted()
        {
            var s = RunSession.Current;
            var p = PlayerController.Instance;
            return (s != null && s.IsOver) || (p != null && p.Health != null && p.Health.IsDead);
        }

        void Release(CutsceneContext ctx, bool aborted)
        {
            IsPlaying = false;
            TapThisFrame = false;
            Letterbox = 0f;
            Flash = 0f;
            HideLine();
            ShowTitle(null);
            ShowSkip(0f, false);
            if (aborted) Fade = 0f;
            if (ctx.Camera != null) ctx.Camera.ReleaseFocus(aborted ? 0f : 0.5f);
            var session = RunSession.Current;
            if (session != null) session.ClockHeld = false;
        }

        static bool SkipHeld()
        {
            if (SkipHeldOverride.HasValue) return SkipHeldOverride.Value;
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            return (kb != null && (kb.enterKey.isPressed || kb.spaceKey.isPressed || kb.fKey.isPressed))
                || (pad != null && (pad.buttonSouth.isPressed || pad.buttonWest.isPressed));
        }

        static bool Tapped()
        {
            if (TapOverride.HasValue) return TapOverride.Value;
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            return (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame))
                || (pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame));
        }

        void ShowSkip(float progress, bool visible)
        {
            if (skipRoot == null) return;
            skipRoot.gameObject.SetActive(visible && IsPlaying);
            skipFill.fillAmount = Mathf.Clamp01(progress);
        }

        void SetSkipHint(string text)
        {
            skipHint.text = text;
            skipRoot.sizeDelta = new Vector2(skipHint.preferredWidth + 14f, 14f);
            skipHint.rectTransform.sizeDelta = skipRoot.sizeDelta;
        }

        void BuildUi()
        {
            var ui = new GameObject("CutsceneUI");
            ui.transform.SetParent(transform, false);
            MenuKit.Canvas(ui, Order);
            fade = MenuKit.Box("Fade", ui.transform, Vector2.zero, Vector2.zero, Color.clear, true).GetComponent<Image>();
            flash = MenuKit.Box("Flash", ui.transform, Vector2.zero, Vector2.zero, Color.clear, true).GetComponent<Image>();
            top = Bar("Top", ui.transform, 1f);
            bottom = Bar("Bottom", ui.transform, 0f);

            // Kotak dialog berbingkai di atas bar bawah; nama menempel di tepi atasnya, potret di dalam sebelah kiri.
            lineBox = Pin(Framed("Line", ui.transform, new Vector2(360f, PortraitSize + 14f)), new Vector2(0.5f, 0f), new Vector2(0f, BarHeight + 4f));
            var face = Pin(Framed("Portrait", lineBox, new Vector2(PortraitSize + 2f, PortraitSize + 2f)), new Vector2(0f, 0.5f), new Vector2(3f, 0f));
            portrait = MenuKit.Box("Face", face, Vector2.zero, new Vector2(PortraitSize, PortraitSize), Color.white).GetComponent<Image>();
            nameTab = Pin(Framed("Name", lineBox, new Vector2(44f, 13f)), new Vector2(0f, 1f), new Vector2(PortraitSize + 10f, 6f));
            speakerText = MenuKit.Label(nameTab, Vector2.zero, new Vector2(40f, 10f), PixelFonts.Lilin, MenuKit.Gold, TextAnchor.MiddleCenter);
            lineText = MenuKit.Label(lineBox, Vector2.zero, Vector2.zero, PixelFonts.Lilin, MenuKit.Bone, TextAnchor.MiddleLeft, 2); // 2x: terbaca dari jarak booth
            lineText.rectTransform.anchorMin = Vector2.zero;
            lineText.rectTransform.anchorMax = Vector2.one;
            lineText.horizontalOverflow = HorizontalWrapMode.Wrap;
            HideLine();

            titleText = MenuKit.Label(ui.transform, new Vector2(0f, 60f), new Vector2(400f, 24f), PixelFonts.Batu, MenuKit.Gold, TextAnchor.MiddleCenter, 2);
            ShowTitle(null);

            // Di dalam bar bawah, menempel ke kanan: lebarnya mengikuti teks supaya tidak terpotong tepi layar.
            skipRoot = Pin(MenuKit.Box("Skip", ui.transform, Vector2.zero, Vector2.zero, Color.clear), new Vector2(1f, 0f), new Vector2(-10f, 8f));
            skipHint = MenuKit.Label(skipRoot, Vector2.zero, Vector2.zero, PixelFonts.Lilin, MenuKit.Muted, TextAnchor.MiddleRight);
            SetSkipHint("HOLD TO SKIP");
            skipFill = Pin(MenuKit.Box("Fill", skipRoot, Vector2.zero, new Vector2(8f, 8f), MenuKit.Gold), new Vector2(0f, 0.5f), Vector2.zero).GetComponent<Image>();
            skipFill.type = Image.Type.Filled;
            skipFill.fillMethod = Image.FillMethod.Radial360;
            skipFill.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
            skipRoot.gameObject.SetActive(false);
            Letterbox = 0f;
        }

        // Panel gelap bergaris tepi 1 px.
        static RectTransform Framed(string name, Transform parent, Vector2 size)
        {
            var edge = MenuKit.Box(name, parent, Vector2.zero, size, MenuKit.Edge);
            var fill = MenuKit.Box("Fill", edge, Vector2.zero, Vector2.zero, MenuKit.Panel, true);
            fill.offsetMin = Vector2.one;
            fill.offsetMax = -Vector2.one;
            return edge;
        }

        // Jangkar dan pivot di titik yang sama, jadi letaknya tetap di semua rasio layar.
        static RectTransform Pin(RectTransform rt, Vector2 corner, Vector2 at)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = corner;
            rt.anchoredPosition = at;
            return rt;
        }

        static RectTransform Bar(string name, Transform parent, float y)
        {
            var rt = MenuKit.Box(name, parent, Vector2.zero, Vector2.zero, Color.black);
            rt.anchorMin = new Vector2(0f, y);
            rt.anchorMax = new Vector2(1f, y);
            rt.pivot = new Vector2(0.5f, y);
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }
    }
}
