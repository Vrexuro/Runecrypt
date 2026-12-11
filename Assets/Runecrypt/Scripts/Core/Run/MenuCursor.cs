using System;

namespace Runecrypt.Core
{
    // Kursor menu vertikal yang melompati item nonaktif dan berputar (judul, jeda).
    public class MenuCursor
    {
        readonly int count;
        readonly Func<int, bool> enabled;

        public MenuCursor(int count, Func<int, bool> enabled)
        {
            this.count = count;
            this.enabled = enabled;
            Index = -1;
            Next();
        }

        public int Index { get; private set; }

        public void Next() => Step(1);
        public void Prev() => Step(-1);
        // Hover mouse: item nonaktif diabaikan.
        public void Select(int i) { if (i >= 0 && i < count && enabled(i)) Index = i; }

        void Step(int dir)
        {
            for (int n = 1; n <= count; n++)
            {
                int i = ((Index + dir * n) % count + count) % count;
                if (enabled(i)) { Index = i; return; }
            }
        }
    }
}
