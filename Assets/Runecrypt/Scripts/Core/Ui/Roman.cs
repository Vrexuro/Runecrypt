namespace Runecrypt.Core
{
    // Angka Romawi untuk kartu ruangan dan banner gelombang (spec HUD Inggris §7).
    public static class Roman
    {
        static readonly (int value, string text)[] Parts = { (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I") };

        public static string Of(int n)
        {
            var s = new System.Text.StringBuilder();
            foreach (var (value, text) in Parts)
                while (n >= value) { s.Append(text); n -= value; }
            return s.ToString();
        }
    }
}
