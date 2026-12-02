using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Kartu info world-space di atas benda (mockup spec Pickup §5.3): nama berwarna, jenis, efek, "[F] Ambil".
    // Satu kartu milik InteractionService, dipindah ke benda yang sedang difokus; game tetap berjalan.
    public class PickupCard : MonoBehaviour
    {
        const float Lift = 0.55f; // tile di atas pusat benda
        static readonly Color Panel = new Color32(0x1A, 0x14, 0x20, 235), Edge = new Color32(0xFF, 0x8A, 0x3D, 255),
            Bone = new Color32(0xD9, 0xD1, 0xBD, 255), Dim = new Color32(0x9A, 0x90, 0xA8, 255), Gold = new Color32(0xFF, 0xCC, 0x66, 255);

        Text title, kind, body, prompt;

        public bool Visible => gameObject.activeSelf;

        public static PickupCard Create(Transform owner)
        {
            var rt = WorldCanvas.Create("PickupCard", owner, Vector2.zero, new Vector2(124f, 58f));
            rt.pivot = new Vector2(0.5f, 0f);
            var card = rt.gameObject.AddComponent<PickupCard>();
            var edge = rt.gameObject.AddComponent<Image>();
            edge.color = Edge;
            edge.raycastTarget = false;
            var inner = Box(rt, Panel, 1f);
            card.title = Line(inner, 4f, 10, Bone, FontStyle.Bold);
            card.kind = Line(inner, 17f, 7, Dim, FontStyle.Normal);
            card.body = Line(inner, 27f, 7, Bone, FontStyle.Normal);
            card.body.horizontalOverflow = HorizontalWrapMode.Wrap;
            card.prompt = Line(inner, 45f, 8, Gold, FontStyle.Bold);
            rt.gameObject.SetActive(false);
            return card;
        }

        public void Show(PickupCardData data, Vector2 at, bool gamepad)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            transform.position = at + Vector2.up * Lift;
            title.text = data.Title;
            title.color = data.TitleColor;
            kind.text = data.Kind;
            body.text = data.Body;
            // shortcut: glyph gamepad ditulis "[X]" (tombol West ala Xbox); ganti sprite glyph bila booth memakai pad lain.
            prompt.text = gamepad ? "[X] Ambil" : "[F] Ambil";
        }

        public void Hide()
        {
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }

        static RectTransform Box(RectTransform parent, Color color, float inset)
        {
            var rt = new GameObject("Panel", typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.one * inset;
            rt.offsetMax = -Vector2.one * inset;
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return rt;
        }

        // Satu baris dari atas panel (y = jarak dari tepi atas, satuan canvas).
        static Text Line(RectTransform panel, float y, int size, Color color, FontStyle style)
        {
            var holder = new GameObject("Line", typeof(RectTransform)).GetComponent<RectTransform>();
            holder.SetParent(panel, false);
            holder.anchorMin = new Vector2(0f, 1f);
            holder.anchorMax = new Vector2(1f, 1f);
            holder.pivot = new Vector2(0.5f, 1f);
            holder.anchoredPosition = new Vector2(0f, -y);
            holder.sizeDelta = new Vector2(-10f, size + 4f);
            var t = WorldCanvas.AddText(holder, "", size, color, TextAnchor.UpperLeft);
            t.fontStyle = style;
            return t;
        }
    }
}
