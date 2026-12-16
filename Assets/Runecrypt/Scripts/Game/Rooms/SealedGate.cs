using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Gerbang Segel (spec M5b §6): muncul di arena boss setelah Sang Pemadam kalah; Interact membawa ke Ruang Terdalam.
    public class SealedGate : Interactable
    {
        [SerializeField] FeedbackProfile appearProfile, enterProfile; // M5c-1
        bool used;
        public event Action Entered;

        public override PickupCardData Card => new PickupCardData
        {
            Title = "DESCEND", TitleColor = MenuKit.Gold, Kind = "", Body = "The heart of the crypt.", Verb = "ENTER",
        };

        public override bool CanInteract => !used;

        void Start() => FeedbackPlayer.Play(appearProfile, transform.position);

        public override void Interact(PlayerController player)
        {
            if (used) return;
            used = true;
            FeedbackPlayer.Play(enterProfile, transform.position);
            Entered?.Invoke();
        }
    }
}
