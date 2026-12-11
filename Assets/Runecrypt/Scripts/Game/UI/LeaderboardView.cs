using System.Collections.Generic;
using System.Text;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Panel 10 besar (spec M5a §5, §7): RANK NAME SCORE DEPTH TIME; baris pemain baru berkedip; kosong → NO RECORDS YET.
    public class LeaderboardView : MonoBehaviour
    {
        static readonly string[] Headers = { "RANK", "NAME", "SCORE", "DEPTH", "TIME" };
        static readonly float[] ColumnX = { -96f, -54f, -6f, 42f, 86f };
        const float RowGap = 11f;

        internal int Highlight { get; private set; } = -1;
        internal string Text { get; private set; } = "";

        readonly Text[,] cells = new Text[Leaderboard.Max, Headers.Length];
        Text empty;

        internal void Build(Transform parent)
        {
            for (int c = 0; c < Headers.Length; c++)
                MenuKit.Label(parent, new Vector2(ColumnX[c], 50f), new Vector2(48f, 10f), PixelFonts.Lilin, MenuKit.Muted, TextAnchor.MiddleCenter).text = Headers[c];
            for (int r = 0; r < Leaderboard.Max; r++)
                for (int c = 0; c < Headers.Length; c++)
                    cells[r, c] = MenuKit.Label(parent, new Vector2(ColumnX[c], 38f - r * RowGap), new Vector2(48f, 10f), PixelFonts.Lilin, MenuKit.Bone, TextAnchor.MiddleCenter);
            empty = MenuKit.Label(parent, new Vector2(0f, 0f), new Vector2(200f, 12f), PixelFonts.Lilin, MenuKit.Muted, TextAnchor.MiddleCenter);
            empty.text = "NO RECORDS YET";
        }

        public void Show(Leaderboard board, int highlight)
        {
            Highlight = highlight;
            IReadOnlyList<LeaderboardEntry> list = board.Entries;
            var sb = new StringBuilder();
            for (int r = 0; r < Leaderboard.Max; r++)
            {
                bool on = r < list.Count;
                string[] row = on ? Row(r, list[r]) : null;
                for (int c = 0; c < Headers.Length; c++) cells[r, c].text = on ? row[c] : "";
                if (on) sb.AppendLine(string.Join(" ", row));
            }
            empty.gameObject.SetActive(list.Count == 0);
            if (list.Count == 0) sb.AppendLine(empty.text);
            Text = sb.ToString();
        }

        static string[] Row(int rank, LeaderboardEntry e)
        {
            int s = Mathf.FloorToInt(e.seconds);
            return new[] { (rank + 1).ToString(), e.name, e.score.ToString(), e.depth.ToString(), $"{s / 60:00}:{s % 60:00}" };
        }

        void Update()
        {
            if (Highlight < 0 || Highlight >= Leaderboard.Max) return;
            bool blink = (int)(Time.unscaledTime / 0.35f) % 2 == 0;
            for (int c = 0; c < Headers.Length; c++) cells[Highlight, c].color = blink ? MenuKit.Gold : MenuKit.Bone;
        }
    }
}
