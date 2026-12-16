using System;
using System.Collections;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Gerbang Segel (spec M5b §6): muncul di dinding arena setelah Sang Pemadam kalah, segelnya retak dan daunnya bergeser,
    // lalu Interact membawa ke Ruang Terdalam.
    public class SealedGate : Interactable
    {
        [SerializeField] FeedbackProfile appearProfile, enterProfile; // M5c-1
        [Tooltip("Tersegel sampai hampir terbuka; setelah itu flipbook gerbang terbuka jalan. Kosong = langsung terbuka.")]
        [SerializeField] Sprite[] opening = new Sprite[0];
        [SerializeField] float sealedSeconds = 0.6f, frameSeconds = 0.22f;
        bool used, open;
        public event Action Entered;

        public override PickupCardData Card => new PickupCardData
        {
            Title = "DESCEND", TitleColor = MenuKit.Gold, Kind = "", Body = "The heart of the crypt.", Verb = "ENTER",
            ExtraLift = -4.9f, // di bawah pemain, supaya gerbangnya tidak tertutup kartu
        };

        public override bool CanInteract => open && !used;
        public override float ExtraReach => 0.9f;

        IEnumerator Start()
        {
            FeedbackPlayer.Play(appearProfile, transform.position);
            var body = GetComponent<SpriteRenderer>();
            for (int i = 0; i < opening.Length; i++)
            {
                body.sprite = opening[i];
                yield return new WaitForSeconds(i == 0 ? sealedSeconds : frameSeconds);
            }
            open = true;
            if (TryGetComponent<SpriteFlipbook>(out var glow)) glow.enabled = true;
        }

        public override void Interact(PlayerController player)
        {
            if (used) return;
            used = true;
            FeedbackPlayer.Play(enterProfile, transform.position);
            Entered?.Invoke();
        }
    }
}
