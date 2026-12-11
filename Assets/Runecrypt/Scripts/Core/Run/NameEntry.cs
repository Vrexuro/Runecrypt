namespace Runecrypt.Core
{
    // Nama 3 huruf ala arcade (spec M5a §6): huruf A–Z berputar, mengetik huruf langsung mengisi slot.
    public class NameEntry
    {
        public const int Length = 3;
        readonly char[] letters = new char[Length];

        public NameEntry(string initial)
        {
            string s = initial?.ToUpperInvariant();
            bool ok = s != null && s.Length == Length;
            for (int i = 0; ok && i < Length; i++) ok = s[i] >= 'A' && s[i] <= 'Z';
            for (int i = 0; i < Length; i++) letters[i] = ok ? s[i] : 'A';
        }

        public string Name => new string(letters);
        public int Cursor { get; private set; }

        public void Up() => letters[Cursor] = letters[Cursor] == 'Z' ? 'A' : (char)(letters[Cursor] + 1);
        public void Down() => letters[Cursor] = letters[Cursor] == 'A' ? 'Z' : (char)(letters[Cursor] - 1);
        public void Left() { if (Cursor > 0) Cursor--; }
        public void Right() { if (Cursor < Length - 1) Cursor++; }
        public void Back() => Left();

        public bool Type(char c)
        {
            c = char.ToUpperInvariant(c);
            if (c < 'A' || c > 'Z') return false;
            letters[Cursor] = c;
            Right();
            return true;
        }
    }
}
