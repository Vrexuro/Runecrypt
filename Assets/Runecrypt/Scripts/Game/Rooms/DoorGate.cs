using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Pintu antar-ruangan (spec M4a §6.4). Terkunci: jeruji padat. Terbuka: pemicu di celah pintu memberi tahu
    // pengatur lantai bahwa pemain keluar lewat sisi ini.
    public class DoorGate : MonoBehaviour
    {
        [SerializeField] DoorSide side;
        [SerializeField] Collider2D bars;
        [SerializeField] SpriteRenderer barsSprite;

        public DoorSide Side => side;
        public event Action<DoorGate> PlayerExited;

        bool locked;
        public bool Locked
        {
            get => locked;
            set
            {
                locked = value;
                if (bars != null) bars.enabled = value;
                if (barsSprite != null) barsSprite.enabled = value;
            }
        }

        public void Init(DoorSide side, Collider2D bars, SpriteRenderer barsSprite)
        {
            this.side = side;
            this.bars = bars;
            this.barsSprite = barsSprite;
            Locked = false;
        }

        // Stay, bukan hanya Enter: pemain yang menunggu di depan jeruji sudah menyentuh pemicu sebelum pintu dibuka
        // (review akhir M4a, Important 1). Pengatur lantai mengabaikan panggilan ulang selama pindah ruangan.
        void OnTriggerEnter2D(Collider2D other) => TryExit(other);
        void OnTriggerStay2D(Collider2D other) => TryExit(other);

        void TryExit(Collider2D other)
        {
            if (locked || other.GetComponentInParent<PlayerController>() == null) return;
            PlayerExited?.Invoke(this);
        }
    }
}
