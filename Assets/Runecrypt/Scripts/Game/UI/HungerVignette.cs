using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Fase Kelaparan Sang Pemadam (spec M5a §4): gelap merapat dari tepi layar selama PemadamBrain.HungerChanged(true).
    public class HungerVignette : MonoBehaviour
    {
        const int TexSize = 64;
        const float FadeSeconds = 1.2f, StartScale = 1.6f;

        public bool Shown { get; private set; }

        Image image;
        float t; // 0 = tersembunyi, 1 = penuh

        void Awake()
        {
            MenuKit.Canvas(gameObject, 9); // di bawah HUD (10): hati dan bar boss tetap terbaca
            var rt = MenuKit.Box("Vignette", transform, Vector2.zero, Vector2.zero, Color.black, stretch: true);
            image = rt.GetComponent<Image>();
            image.sprite = Sprite.Create(RadialTexture(), new Rect(0, 0, TexSize, TexSize), new Vector2(0.5f, 0.5f));
            image.enabled = false;
            PemadamBrain.HungerChanged += OnHunger;
        }

        void OnDestroy() => PemadamBrain.HungerChanged -= OnHunger;

        void OnHunger(bool on) => Shown = on;

        void Update()
        {
            t = Mathf.MoveTowards(t, Shown ? 1f : 0f, Time.unscaledDeltaTime / FadeSeconds);
            image.enabled = t > 0f;
            image.color = new Color(0f, 0f, 0f, t);
            image.rectTransform.localScale = Vector3.one * Mathf.Lerp(StartScale, 1f, t); // tepi gelap merapat ke dalam
        }

        // Tengah bening, tepi gelap (alpha naik dari radius 0,45 ke 1).
        static Texture2D RadialTexture()
        {
            var tex = new Texture2D(TexSize, TexSize, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < TexSize; y++)
                for (int x = 0; x < TexSize; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(TexSize / 2f, TexSize / 2f)) / (TexSize / 2f);
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 0.92f, (d - 0.45f) / 0.55f)));
                }
            tex.Apply();
            return tex;
        }
    }
}
