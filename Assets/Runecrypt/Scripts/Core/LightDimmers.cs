using System.Collections.Generic;

namespace Runecrypt.Core
{
    // Peredup cahaya pemain (spec M5b §8a): setiap sumber punya kunci dan pengali; hasilnya dikalikan, paling rendah Floor.
    public class LightDimmers
    {
        public const float Floor = 0.5f;
        public const string Curse = "curse", Pemadam = "pemadam", Guru = "guru", BossDoor = "bossdoor";

        readonly Dictionary<string, float> factors = new Dictionary<string, float>();

        public float Scale
        {
            get
            {
                float s = 1f;
                foreach (var f in factors.Values) s *= f;
                return s < Floor ? Floor : s;
            }
        }

        public void Set(string key, float factor) => factors[key] = factor;
        public void Remove(string key) => factors.Remove(key);
        public void Clear() => factors.Clear();
    }
}
