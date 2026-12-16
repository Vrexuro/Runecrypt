using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Peti ruang harta (spec 2026-12-16 §4): selalu aman. Hadiahnya dimunculkan FloorDirector lewat Opened.
    public class TreasureChest : Interactable
    {
        [SerializeField] Sprite openSprite;
        [SerializeField] FeedbackProfile openProfile;
        bool opened;
        public event Action Opened;

        public override PickupCardData Card => new PickupCardData
        {
            Title = "TREASURE CHEST", TitleColor = MenuKit.Gold, Kind = "", Body = "Choose one of two.", Verb = "OPEN", ExtraLift = 0.25f,
        };

        public override bool CanInteract => !opened;
        public override float ExtraReach => 0.5f;

        public override void Interact(PlayerController player)
        {
            if (opened) return;
            opened = true;
            FeedbackPlayer.Play(openProfile, transform.position);
            if (openSprite != null) GetComponent<SpriteRenderer>().sprite = openSprite;
            Opened?.Invoke();
        }
    }
}
