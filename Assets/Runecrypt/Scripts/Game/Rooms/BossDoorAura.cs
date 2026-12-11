using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Tirai pintu boss (spec M5b §12): pemain dalam 3 petak → obor di dekatnya padam dan cahaya pemain ×0,9.
    // Keluar radius atau ruangan dinonaktifkan (pemain pindah ruangan) → obor menyala lagi, peredup dicabut.
    public class BossDoorAura : MonoBehaviour
    {
        [SerializeField] float radius = 3f, dimFactor = 0.9f;
        readonly List<WallTorch> torches = new List<WallTorch>();
        bool engaged;

        void Update()
        {
            var p = PlayerController.Instance;
            bool near = p != null && !p.Health.IsDead && Vector2.Distance(p.transform.position, transform.position) <= radius;
            if (near != engaged) Set(near);
        }

        void Set(bool on)
        {
            engaged = on;
            var p = PlayerController.Instance;
            if (on)
            {
                foreach (var t in FindObjectsByType<WallTorch>(FindObjectsSortMode.None))
                    if (t.Lit && Vector2.Distance(t.transform.position, transform.position) <= radius) { t.Suppress(true); torches.Add(t); }
                if (p != null) p.SetDimmer(LightDimmers.BossDoor, dimFactor);
                return;
            }
            foreach (var t in torches) if (t != null) t.Suppress(false);
            torches.Clear();
            if (p != null) p.RemoveDimmer(LightDimmers.BossDoor);
        }

        void OnDisable() { if (engaged) Set(false); }
    }
}
