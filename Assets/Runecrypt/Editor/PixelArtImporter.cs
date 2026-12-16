using UnityEditor;

namespace Runecrypt.EditorTools
{
    // Semua PNG di Assets/Runecrypt/Art otomatis jadi sprite pixel art 16 PPU (GDD §7.1).
    public class PixelArtImporter : AssetPostprocessor
    {
        // Naikkan saat aturan impor berubah supaya Unity mengimpor ulang sprite lama (3: kembali ke mesh Tight setelah garis tepi Tersingkap dihapus).
        public override uint GetVersion() => 5; // 4: atlas font piksel; 5: hud_flourish 9-slice

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Runecrypt/Art/")) return;
            var ti = (TextureImporter)assetImporter;
            if (assetPath.StartsWith("Assets/Runecrypt/Art/Fonts/")) // atlas font piksel (spec HUD Inggris §5)
            {
                ti.textureType = TextureImporterType.Default;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.filterMode = UnityEngine.FilterMode.Point;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.wrapMode = UnityEngine.TextureWrapMode.Clamp;
                return;
            }
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 16;
            ti.filterMode = UnityEngine.FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteMeshType = UnityEngine.SpriteMeshType.Tight;
            if (assetPath.EndsWith("hud_map_frame.png")) // bingkai 9-slice peta (spec 2026-12-09); Sliced butuh FullRect
            {
                settings.spriteMeshType = UnityEngine.SpriteMeshType.FullRect;
                settings.spriteBorder = new UnityEngine.Vector4(1f, 1f, 1f, 1f);
            }
            if (assetPath.EndsWith("hud_flourish.png")) // garis hias 9-slice: wajik 5 px di kiri dan kanan tetap
            {
                settings.spriteMeshType = UnityEngine.SpriteMeshType.FullRect;
                settings.spriteBorder = new UnityEngine.Vector4(5f, 0f, 5f, 0f);
            }
            if (assetPath.EndsWith("dark_lane_0.png")) settings.spriteMeshType = UnityEngine.SpriteMeshType.FullRect; // digambar berulang (Tiled)
            ti.SetTextureSettings(settings);
        }
    }
}
