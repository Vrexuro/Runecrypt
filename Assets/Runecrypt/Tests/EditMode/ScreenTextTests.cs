using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Tests
{
    // Semua teks layar berbahasa Inggris, kecuali tulisan dinding dan komik (spec HUD Inggris §9; rencana Task 5).
    public class ScreenTextTests
    {
        static readonly string[] Indonesian = { "ruang", "gelombang", "ambil", "pasang", "kosong", "tumbang", "lantai", "tekan",
            "lepas", "untuk", "menutup", "langka", "umum", "epik", "dtk", "ulang", "selesai", "baru", "dari" };

        [Test]
        public void NoIndonesianScreenStrings()
        {
            var bad = new System.Collections.Generic.List<string>();
            var word = new Regex(@"\b(" + string.Join("|", Indonesian) + @")\b", RegexOptions.IgnoreCase);
            foreach (var file in Directory.GetFiles(Path.Combine(Application.dataPath, "Runecrypt/Scripts/Game"), "*.cs", SearchOption.AllDirectories))
                foreach (var (line, i) in File.ReadAllLines(file).Select((l, i) => (l, i)))
                {
                    string code = line.Trim();
                    if (code.StartsWith("//") || code.StartsWith("[Tooltip") || code.StartsWith("[Header")) continue;
                    int comment = code.IndexOf("//");
                    if (comment >= 0) code = code.Substring(0, comment); // shortcut: "//" di dalam string ikut terpotong; belum ada kasusnya
                    foreach (Match m in Regex.Matches(code, "\"([^\"\\\\]|\\\\.)*\""))
                        if (word.IsMatch(m.Value)) bad.Add($"{Path.GetFileName(file)}:{i + 1} {m.Value}");
                }
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        static string[] EnglishNames()
        {
            var names = new System.Collections.Generic.List<string>();
            int col = -1;
            foreach (var line in File.ReadAllLines(Path.Combine(Application.dataPath, "../reports/Daftar nama Inggris.md")))
            {
                if (!line.StartsWith("|")) { col = -1; continue; }
                var cells = line.Split('|').Select(c => c.Trim()).ToArray();
                int header = System.Array.IndexOf(cells, "Usulan Inggris");
                if (header >= 0) { col = header; continue; }
                if (col > 0 && col < cells.Length && !cells[col].StartsWith("---")) names.Add(cells[col]);
            }
            return names.ToArray();
        }

        static T[] All<T>() where T : Object =>
            AssetDatabase.FindAssets("t:" + typeof(T).Name).Select(g => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g))).ToArray();

        [Test]
        public void AllDataNamesEnglish()
        {
            var english = EnglishNames();
            Assert.Greater(english.Length, 40, "tabel nama terbaca");
            var shown = All<EnemyDefinition>().Select(d => d.displayName)
                .Concat(All<ReactionDefinition>().Select(d => d.displayName))
                .Concat(All<RelicDefinition>().Select(d => d.displayName))
                .Concat(All<SkillDefinition>().Select(d => d.displayName))
                .Concat(All<MiniBossDefinition>().Select(d => d.displayName))
                .Concat(All<UpgradeDefinition>().Select(d => d.displayName))
                .Concat(All<RoomLayoutDefinition>().Select(d => d.title));
            var missing = shown.Where(n => !english.Contains(n)).Distinct().ToList();
            Assert.IsEmpty(missing, string.Join(", ", missing));
        }

        // Teks tetap popup upgrade (spec M4b-1 §5.8).
        [Test]
        public void UpgradePanelText_HasGlyphs()
        {
            Assert.AreEqual("", Missing(PixelFonts.Batu, new[] { "CHOOSE AN UPGRADE" }), "glyph Batu yang hilang");
            Assert.AreEqual("", Missing(PixelFonts.Lilin, new[] { "FIRE", "LIGHT", "NOTHING LEFT TO LEARN", "[1-3] CHOOSE  [C] CLOSE",
                "[D-PAD] PICK  [A] CHOOSE  [B] CLOSE", "(+9)", "I II III", "LV MAX", "LEVEL UP", "[Y] +9" }), "glyph Lilin yang hilang");
        }

        static string Missing(Font font, System.Collections.Generic.IEnumerable<string> texts) =>
            new string(texts.Where(t => !string.IsNullOrEmpty(t)).SelectMany(t => t).Distinct()
                .Where(c => c != ' ' && c != '\n' && !font.HasCharacter(c)).ToArray());

        // Konten adalah data: karakter tanpa glyph hilang diam-diam dari layar (review akhir, Important #1).
        [Test]
        public void FontsCoverEveryShownCharacter()
        {
            var lilin = All<RelicDefinition>().SelectMany(r => new[] { r.displayName, r.description })
                .Concat(All<SkillDefinition>().SelectMany(s => new[] { s.displayName, s.description }))
                .Concat(All<EnemyDefinition>().Select(d => d.displayName))
                .Concat(All<MiniBossDefinition>().Select(d => d.displayName))
                .Concat(All<UpgradeDefinition>().SelectMany(u => new[] { u.displayName, u.description }));
            var batu = All<RelicDefinition>().Select(r => r.displayName).Concat(All<SkillDefinition>().Select(s => s.displayName))
                .Concat(All<MiniBossDefinition>().Select(d => d.displayName)).Concat(All<RoomLayoutDefinition>().Select(d => d.title))
                .Where(t => t != null).Select(t => t.ToUpperInvariant());
            Assert.AreEqual("", Missing(PixelFonts.Lilin, lilin), "glyph Lilin yang hilang");
            Assert.AreEqual("", Missing(PixelFonts.Batu, batu), "glyph Batu yang hilang");
        }

        [Test]
        public void PickupCard_LongestDescriptionFitsThreeLines()
        {
            var go = new GameObject("t", typeof(RectTransform));
            try
            {
                var t = go.AddComponent<Text>();
                PixelFonts.Use(t, PixelFonts.Lilin);
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.rectTransform.sizeDelta = new Vector2(PickupCard.BodyWidth, 100f);
                var tooLong = All<RelicDefinition>().Select(r => r.description).Concat(All<SkillDefinition>().Select(s => s.description))
                    .Where(d => { t.text = d; return t.preferredHeight > 3 * 9 + 0.01f; }).ToList();
                Assert.IsEmpty(tooLong, string.Join("\n", tooLong));
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
