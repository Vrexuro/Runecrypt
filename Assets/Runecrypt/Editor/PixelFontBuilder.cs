using System.IO;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // Membangun Font kustom uGUI dari atlas + JSON buatan ArtSource/scripts/make_fonts.py (spec HUD Inggris §5).
    public static class PixelFontBuilder
    {
        const string SrcDir = "Assets/Runecrypt/Art/Fonts/";
        const string OutDir = "Assets/Runecrypt/Resources/Fonts/";

        [System.Serializable] class Glyph { public int code, x, y, w, h, minX, maxY, advance; }
        [System.Serializable] class Info { public int atlasW, atlasH, lineHeight, ascent; public Glyph[] glyphs; }

        [MenuItem("Runecrypt/HUD/Build Fonts")]
        public static void BuildAll()
        {
            Directory.CreateDirectory(OutDir);
            foreach (var name in new[] { "Batu", "Batu2", "Lilin" }) Build(name);
            AssetDatabase.SaveAssets();
        }

        static void Build(string name)
        {
            var info = JsonUtility.FromJson<Info>(File.ReadAllText(SrcDir + name + ".json"));
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(SrcDir + name + ".png");

            string matPath = OutDir + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) { mat = new Material(Shader.Find("UI/Default")); AssetDatabase.CreateAsset(mat, matPath); }
            mat.mainTexture = tex;
            EditorUtility.SetDirty(mat);

            var chars = new CharacterInfo[info.glyphs.Length];
            for (int i = 0; i < chars.Length; i++)
            {
                var g = info.glyphs[i];
                float u0 = g.x / (float)info.atlasW, u1 = (g.x + g.w) / (float)info.atlasW;
                float v1 = 1f - g.y / (float)info.atlasH, v0 = 1f - (g.y + g.h) / (float)info.atlasH;
                chars[i] = new CharacterInfo
                {
                    index = g.code, advance = g.advance,
                    minX = g.minX, maxX = g.minX + g.w, maxY = g.maxY, minY = g.maxY - g.h,
                    uvBottomLeft = new Vector2(u0, v0), uvBottomRight = new Vector2(u1, v0),
                    uvTopLeft = new Vector2(u0, v1), uvTopRight = new Vector2(u1, v1),
                };
            }

            string fontPath = OutDir + name + ".fontsettings";
            var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            if (font == null) { font = new Font(name); AssetDatabase.CreateAsset(font, fontPath); }
            font.material = mat;
            font.characterInfo = chars;
            var so = new SerializedObject(font);
            so.FindProperty("m_FontSize").floatValue = info.lineHeight;
            so.FindProperty("m_LineSpacing").floatValue = info.lineHeight;
            so.FindProperty("m_Ascent").floatValue = info.ascent;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(font);
        }
    }
}
