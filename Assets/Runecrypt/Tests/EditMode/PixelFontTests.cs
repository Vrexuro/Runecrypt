using NUnit.Framework;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Tests
{
    // Font piksel Batu dan Lilin (spec HUD Inggris §5, rencana Task 1).
    public class PixelFontTests
    {
        [Test]
        public void Fonts_LoadFromResources()
        {
            Assert.IsNotNull(PixelFonts.Batu, "Batu");
            Assert.IsNotNull(PixelFonts.Batu2, "Batu2");
            Assert.IsNotNull(PixelFonts.Lilin, "Lilin");
        }

        [Test]
        public void Lilin_RoomLabelWidth()
        {
            var go = new GameObject("t", typeof(RectTransform));
            try
            {
                var t = go.AddComponent<Text>();
                PixelFonts.Use(t, PixelFonts.Lilin);
                t.text = "ROOM 3/10";
                Assert.AreEqual(37f, t.preferredWidth, 0.01f);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void Batu2_GlyphTwiceBatu()
        {
            Assert.IsTrue(PixelFonts.Batu.GetCharacterInfo('A', out var a1), "Batu A");
            Assert.IsTrue(PixelFonts.Batu2.GetCharacterInfo('A', out var a2), "Batu2 A");
            Assert.AreEqual(a1.advance * 2, a2.advance);
        }
    }
}
