using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Runecrypt.Tests
{
    // Renderer dari kode: di Editor materialnya otomatis Sprite-Lit, di exe Sprites-Default yang mengabaikan
    // Light2D (17 Des 2026: seluruh ruangan terang di build). Editor tidak bisa memperlihatkan bug itu,
    // jadi yang dijaga adalah sumbernya: semua lewat AddLit.
    public class LitRendererTests
    {
        [Test]
        public void Scripts_NeverAddSpriteRenderersWithoutMaterial()
        {
            var raw = new Regex(@"AddComponent<(SpriteRenderer|TilemapRenderer)>|typeof\((SpriteRenderer|TilemapRenderer)\)");
            var bad = Directory.GetFiles(Path.Combine(Application.dataPath, "Runecrypt/Scripts"), "*.cs", SearchOption.AllDirectories)
                .SelectMany(f => File.ReadAllLines(f).Where(l => raw.IsMatch(l) && !l.Contains("RequireComponent"))
                    .Select(l => Path.GetFileName(f) + ": " + l.Trim())).ToArray();
            Assert.IsEmpty(bad, "pakai AddLit<T>():\n" + string.Join("\n", bad));
        }

        [Test]
        public void AddLit_UsesSpriteLitShader()
        {
            var go = new GameObject("Uji");
            var go2 = new GameObject("Uji2", typeof(Tilemap));
            string a = go.AddLit<SpriteRenderer>().sharedMaterial.shader.name;
            string b = go2.AddLit<TilemapRenderer>().sharedMaterial.shader.name;
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(go2);
            Assert.AreEqual(LitRenderer.ShaderName, a);
            Assert.AreEqual(LitRenderer.ShaderName, b);
        }
    }
}
