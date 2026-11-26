using System.Collections.Generic;

namespace Runecrypt.Core
{
    // Dua slot skill senjata. Cooldown disimpan per skill, bukan per slot, supaya menukar skill keluar
    // lalu memungutnya lagi tidak mengatur ulang cooldown (keputusan builder check, spec §5.1).
    public class SkillLoadout
    {
        public const int Slots = 2;

        readonly SkillDefinition[] slots = new SkillDefinition[Slots];
        readonly Dictionary<SkillDefinition, float> readyAt = new Dictionary<SkillDefinition, float>();

        public SkillDefinition Get(int slot) => slots[slot];

        public bool IsFull
        {
            get { foreach (var s in slots) if (s == null) return false; return true; }
        }

        public bool Has(SkillDefinition s)
        {
            foreach (var x in slots) if (x != null && x == s) return true;
            return false;
        }

        public bool TryAdd(SkillDefinition s)
        {
            if (s == null || Has(s)) return false;
            for (int i = 0; i < Slots; i++)
            {
                if (slots[i] != null) continue;
                slots[i] = s;
                return true;
            }
            return false;
        }

        public SkillDefinition Swap(int slot, SkillDefinition s)
        {
            var old = slots[slot];
            slots[slot] = s;
            return old;
        }

        public bool IsReady(int slot, float now) => slots[slot] != null && Remaining(slot, now) <= 0f;

        public float Remaining(int slot, float now)
        {
            var s = slots[slot];
            return s != null && readyAt.TryGetValue(s, out float t) ? System.Math.Max(0f, t - now) : 0f;
        }

        public void StartCooldown(int slot, float now)
        {
            var s = slots[slot];
            if (s != null) readyAt[s] = now + s.cooldown;
        }
    }
}
