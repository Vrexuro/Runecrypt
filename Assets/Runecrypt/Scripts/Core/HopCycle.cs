using UnityEngine;

namespace Runecrypt.Core
{
    public enum HopPhase { Mark, Jump, Rest }

    // Siklus Mimik (GDD §6.1, rencana M3b Task 6): tanda pendaratan di posisi pemain (dibatasi maxDistance),
    // lompat ke tanda, ulang sampai `hops` kali, lalu diam. Tick mengembalikan gerak dalam satuan moveSpeed,
    // dengan kecepatan yang mendaratkan Mimik tepat di tanda pada akhir lompatan.
    public class HopCycle
    {
        readonly float mark, jump, rest, maxDistance;
        readonly int hops;
        float phaseStart;
        int hopsDone;
        bool needLock = true;
        Vector2 jumpVelocity;

        public HopPhase Phase { get; private set; }
        public Vector2 LockedTarget { get; private set; }
        public bool HasTarget => !needLock;

        public HopCycle(float mark, float jump, float rest, int hops, float maxDistance)
        {
            const float Min = 0.01f; // durasi 0 dari Inspector akan membuat Tick berputar tanpa akhir
            this.mark = Mathf.Max(Min, mark);
            this.jump = Mathf.Max(Min, jump);
            this.rest = Mathf.Max(Min, rest);
            this.hops = Mathf.Max(1, hops);
            this.maxDistance = maxDistance;
        }

        public Vector2 Tick(float now, Vector2 self, Vector2 player, float moveSpeed)
        {
            if (needLock) Lock(self, player);
            while (now >= phaseStart + Duration(Phase))
            {
                phaseStart += Duration(Phase);
                switch (Phase)
                {
                    case HopPhase.Mark:
                        Phase = HopPhase.Jump;
                        jumpVelocity = (LockedTarget - self) / jump;
                        break;
                    case HopPhase.Jump:
                        hopsDone++;
                        if (hopsDone >= hops)
                        {
                            hopsDone = 0;
                            Phase = HopPhase.Rest;
                        }
                        else Enter(HopPhase.Mark, self, player);
                        break;
                    default:
                        Enter(HopPhase.Mark, self, player);
                        break;
                }
            }
            return Phase == HopPhase.Jump && moveSpeed > 0f ? jumpVelocity / moveSpeed : Vector2.zero;
        }

        // Saat stun, buta, atau baru bangun: mulai dari tanda baru.
        public void Reset(float now)
        {
            Phase = HopPhase.Mark;
            phaseStart = now;
            hopsDone = 0;
            needLock = true;
        }

        void Enter(HopPhase phase, Vector2 self, Vector2 player)
        {
            Phase = phase;
            Lock(self, player);
        }

        void Lock(Vector2 self, Vector2 player)
        {
            LockedTarget = self + Vector2.ClampMagnitude(player - self, maxDistance);
            needLock = false;
        }

        float Duration(HopPhase p) => p == HopPhase.Mark ? mark : p == HopPhase.Jump ? jump : rest;
    }
}
