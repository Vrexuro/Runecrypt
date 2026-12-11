using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Input menu tanpa EventSystem (jeda, layar akhir, judul): keyboard panah/WASD + Enter/Spasi + Esc,
    // gamepad D-pad/stik kiri + A/B, mouse hover/klik pada RectTransform item (kanvas Overlay, kamera null).
    public static class MenuInput
    {
        // -1 naik, +1 turun. wasd = false saat huruf dipakai mengetik nama.
        public static int Vertical(bool wasd = true)
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            int v = 0;
            if (kb != null)
            {
                if (kb.upArrowKey.wasPressedThisFrame || (wasd && kb.wKey.wasPressedThisFrame)) v = -1;
                if (kb.downArrowKey.wasPressedThisFrame || (wasd && kb.sKey.wasPressedThisFrame)) v = 1;
            }
            if (pad != null)
            {
                if (pad.dpad.up.wasPressedThisFrame || pad.leftStick.up.wasPressedThisFrame) v = -1;
                if (pad.dpad.down.wasPressedThisFrame || pad.leftStick.down.wasPressedThisFrame) v = 1;
            }
            return v;
        }

        // -1 kiri, +1 kanan.
        public static int Horizontal(bool wasd = true)
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            int h = 0;
            if (kb != null)
            {
                if (kb.leftArrowKey.wasPressedThisFrame || (wasd && kb.aKey.wasPressedThisFrame)) h = -1;
                if (kb.rightArrowKey.wasPressedThisFrame || (wasd && kb.dKey.wasPressedThisFrame)) h = 1;
            }
            if (pad != null)
            {
                if (pad.dpad.left.wasPressedThisFrame || pad.leftStick.left.wasPressedThisFrame) h = -1;
                if (pad.dpad.right.wasPressedThisFrame || pad.leftStick.right.wasPressedThisFrame) h = 1;
            }
            return h;
        }

        public static bool Confirm()
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            return (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                || (pad != null && pad.buttonSouth.wasPressedThisFrame);
        }

        public static bool Back()
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            return (kb != null && kb.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame);
        }

        // Item di bawah mouse, hanya saat mouse bergerak atau diklik (mouse diam tidak merebut pilihan keyboard). -1 = tidak ada.
        public static int Hover(IReadOnlyList<RectTransform> items)
        {
            var mouse = Mouse.current;
            if (mouse == null || (mouse.delta.ReadValue() == Vector2.zero && !mouse.leftButton.wasPressedThisFrame)) return -1;
            Vector2 p = mouse.position.ReadValue();
            for (int i = 0; i < items.Count; i++)
                if (items[i] != null && items[i].gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(items[i], p, null)) return i;
            return -1;
        }

        public static bool Clicked() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    }

    // Potongan tampilan menu (sama dengan UpgradePanel): kanvas Overlay 480x270, kotak, dan label font piksel.
    public static class MenuKit
    {
        public static readonly Color Dim = new Color(0.04f, 0.03f, 0.06f, 0.7f), Panel = new Color32(0x1A, 0x14, 0x20, 255),
            Edge = new Color32(0x4A, 0x40, 0x58, 255), Bone = new Color32(0xD9, 0xD1, 0xBD, 255),
            Muted = new Color32(0x9A, 0x90, 0xA8, 255), Gold = new Color32(0xFF, 0xCC, 0x66, 255),
            Red = new Color32(0xE0, 0x4A, 0x3A, 255);

        public static void Canvas(GameObject go, int order)
        {
            var canvas = go.AddComponent<UnityEngine.Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(480f, 270f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        public static RectTransform Box(string name, Transform parent, Vector2 pos, Vector2 size, Color color, bool stretch = false)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            if (stretch) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }
            else { rt.anchoredPosition = pos; rt.sizeDelta = size; }
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return rt;
        }

        public static Text Label(Transform parent, Vector2 pos, Vector2 size, Font font, Color color, TextAnchor align, int scale = 1)
        {
            var rt = new GameObject("Text", typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = rt.gameObject.AddComponent<Text>();
            PixelFonts.Use(t, font, scale);
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }
    }
}
