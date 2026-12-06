using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Layar meredup saat pindah ruangan (spec M4a §6.4). Waktu tak berskala, jadi tetap jalan saat hit-stop
    // atau saat pemain tumbang (Review Focus 3).
    public class ScreenFade : MonoBehaviour
    {
        [SerializeField] Image overlay;

        void Awake()
        {
            if (overlay != null) return;
            var canvas = new GameObject("FadeCanvas").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            canvas.transform.SetParent(transform, false);
            overlay = new GameObject("Overlay").AddComponent<Image>();
            overlay.transform.SetParent(canvas.transform, false);
            var rt = overlay.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            overlay.raycastTarget = false;
            SetAlpha(0f);
        }

        public float Alpha => overlay != null ? overlay.color.a : 0f;

        void SetAlpha(float a) => overlay.color = new Color(0f, 0f, 0f, a);

        public IEnumerator FadeOutIn(float seconds, Action atMidpoint)
        {
            float half = Mathf.Max(seconds * 0.5f, 0.0001f);
            for (float t = 0f; t < half; t += Time.unscaledDeltaTime) { SetAlpha(t / half); yield return null; }
            SetAlpha(1f);
            atMidpoint?.Invoke();
            for (float t = 0f; t < half; t += Time.unscaledDeltaTime) { SetAlpha(1f - t / half); yield return null; }
            SetAlpha(0f);
        }
    }
}
