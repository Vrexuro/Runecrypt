using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Font piksel buatan sendiri (spec HUD Inggris §5). Dibangun oleh menu Runecrypt/HUD/Build Fonts dari atlas make_fonts.py.
    public static class PixelFonts
    {
        static Font batu, batu2, lilin;

        public static Font Batu => batu != null ? batu : batu = Resources.Load<Font>("Fonts/Batu");
        public static Font Batu2 => batu2 != null ? batu2 : batu2 = Resources.Load<Font>("Fonts/Batu2");
        public static Font Lilin => lilin != null ? lilin : lilin = Resources.Load<Font>("Fonts/Lilin");

        // Font bitmap: ukuran Text = ukuran asli font, supaya 1 px glyph = 1 px HUD (uGUI membagi dengan font.fontSize / text.fontSize).
        public static void Use(Text t, Font f, int scale = 1)
        {
            t.font = f;
            t.fontSize = f.fontSize * scale;
            t.lineSpacing = 1f;
        }
    }
}
