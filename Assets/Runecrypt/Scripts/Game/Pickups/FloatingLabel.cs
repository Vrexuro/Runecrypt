using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Teks kecil yang naik lalu memudar di dunia (misalnya "HP penuh"). Canvas world-space sendiri, hancur sendiri.
    public class FloatingLabel : MonoBehaviour
    {
        const float Life = 0.9f, Rise = 0.4f;

        Text text;
        Vector3 start;
        float age;

        public static FloatingLabel Show(string message, Vector2 pos, Color color, int size = 10)
        {
            var label = WorldCanvas.Create("FloatingLabel", null, pos, new Vector2(120f, 24f)).gameObject.AddComponent<FloatingLabel>();
            label.text = WorldCanvas.AddText(label.transform, message, size, color, TextAnchor.MiddleCenter);
            label.start = pos;
            return label;
        }

        void Update()
        {
            age += Time.deltaTime;
            float t = age / Life;
            transform.position = start + Vector3.up * (Rise * t);
            var c = text.color;
            text.color = new Color(c.r, c.g, c.b, 1f - t);
            if (t >= 1f) Destroy(gameObject);
        }
    }

    // Pembuat canvas world-space kecil untuk teks di atas benda (kartu pickup, label melayang).
    public static class WorldCanvas
    {
        public const float UnitsPerPixel = 1f / 32f; // 32 satuan canvas = 1 tile
        static Font font;

        public static RectTransform Create(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            if (parent != null) rt.SetParent(parent, false);
            rt.position = pos;
            rt.sizeDelta = size;
            rt.localScale = Vector3.one * UnitsPerPixel;
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 50; // di atas karakter dan efek
            go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 4f; // teks tetap tajam walau diperkecil
            return rt;
        }

        public static Text AddText(Transform parent, string message, int size, Color color, TextAnchor align)
        {
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var rt = new GameObject("Text", typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.text = message;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }
    }
}
