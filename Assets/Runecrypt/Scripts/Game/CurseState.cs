using System;
using Runecrypt.Core;

namespace Runecrypt.Game
{
    // Kutukan aktif dalam run ini; berlaku sampai akhir run (spec M5b §5), direset saat kembali ke judul.
    public static class CurseState
    {
        public static CurseDefinition Active { get; private set; }
        public static event Action Changed;

        public static void Apply(CurseDefinition curse, PlayerController player)
        {
            if (curse == null) return;
            Active = curse;
            if (player != null) player.SetDimmer(LightDimmers.Curse, curse.lightFactor);
            Changed?.Invoke();
        }

        public static void Clear(PlayerController player)
        {
            Active = null;
            if (player != null) player.RemoveDimmer(LightDimmers.Curse);
            Changed?.Invoke();
        }

        public static void ResetStatics() { Active = null; Changed = null; }
    }
}
