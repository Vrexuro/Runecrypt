using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Game
{
    // Isi kartu info (spec Pickup §5.3): nama berwarna kelangkaan, jenis, 1–2 baris efek.
    public struct PickupCardData
    {
        public string Title;
        public Color TitleColor;
        public string Kind;
        public string Body;
        public string Verb; // kosong = "TAKE"
        public float ExtraLift; // kartu naik sekian tile untuk benda yang tinggi
    }

    // Benda yang diambil dengan tombol Interact (F / West). Pickup jenis baru cukup mewarisi kelas ini;
    // kode pemain tidak berubah (spec §3).
    public abstract class Interactable : MonoBehaviour
    {
        static readonly List<Interactable> all = new List<Interactable>();
        public static IReadOnlyList<Interactable> All => all;

        public abstract PickupCardData Card { get; }
        public abstract void Interact(PlayerController player);
        public virtual bool CanInteract => true;
        public virtual float ExtraReach => 0f; // tambahan jangkauan untuk benda yang lebih besar dari satu petak

        protected virtual void OnEnable()
        {
            all.Add(this);
            InteractionService.Ensure();
        }

        protected virtual void OnDisable() => all.Remove(this);
    }
}
