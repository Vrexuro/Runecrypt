using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Runecrypt.Core
{
    [Serializable]
    public class LeaderboardEntry
    {
        public string name;
        public int score;
        public string result; // CLEAR / BOSS / ROOM n (spec M5b §11)
        public float seconds;
        public int kills;
        public bool won;
        public string seed;
        public string date;
    }

    // Leaderboard lokal per laptop (spec M5a §7): 10 besar, urut skor lalu waktu tercepat.
    public class Leaderboard
    {
        public const int Max = 10;

        public const int Version = 2; // M5b: RESULT menggantikan DEPTH
        [Serializable] class Data { public int version; public List<LeaderboardEntry> entries = new List<LeaderboardEntry>(); }

        readonly List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
        public IReadOnlyList<LeaderboardEntry> Entries => entries;

        // Peringkat 0-based entri baru, atau -1 kalau tidak masuk 10 besar.
        public int Add(LeaderboardEntry e)
        {
            int i = 0;
            while (i < entries.Count && Before(entries[i], e)) i++;
            if (i >= Max) return -1;
            entries.Insert(i, e);
            if (entries.Count > Max) entries.RemoveRange(Max, entries.Count - Max);
            return i;
        }

        // a tetap di atas b kalau skornya lebih besar, atau sama tetapi tidak lebih lambat (entri lama menang seri).
        static bool Before(LeaderboardEntry a, LeaderboardEntry b) =>
            a.score > b.score || (a.score == b.score && a.seconds <= b.seconds);

        // File hilang → kosong. File rusak atau skema lain → kosong dan dipindah ke .bak supaya booth tetap jalan.
        public static Leaderboard Load(string path)
        {
            var board = new Leaderboard();
            if (!File.Exists(path)) return board;
            try
            {
                var data = JsonUtility.FromJson<Data>(File.ReadAllText(path));
                if (data?.entries == null) throw new FormatException("tanpa entries");
                if (data.version != Version) throw new FormatException("skema lama");
                foreach (var e in data.entries) if (e != null) board.Add(e);
            }
            catch (Exception)
            {
                board.entries.Clear();
                string bak = path + ".bak";
                if (File.Exists(bak)) File.Delete(bak);
                File.Move(path, bak);
            }
            return board;
        }

        // Tulis ke .tmp lalu ganti, supaya mati listrik di tengah tulis tidak merusak file lama.
        public void Save(string path)
        {
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, JsonUtility.ToJson(new Data { version = Version, entries = new List<LeaderboardEntry>(entries) }, true));
            if (File.Exists(path)) File.Replace(tmp, path, null);
            else File.Move(tmp, path);
        }
    }
}
