using System;
using UnityEngine;

namespace Runecrypt.Game
{
    // Gerbang Segel (spec M5b §6): muncul di arena boss setelah Sang Pemadam kalah; Interact membawa ke Ruang Terdalam.
    public class SealedGate : Interactable
    {
        bool used;
        public event Action Entered;

        public override PickupCardData Card => new PickupCardData
        {
            Title = "DESCEND", TitleColor = MenuKit.Gold, Kind = "", Body = "The heart of the crypt.",
        };

        public override bool CanInteract => !used;

        public override void Interact(PlayerController player)
        {
            if (used) return;
            used = true;
            Entered?.Invoke();
        }
    }
}
