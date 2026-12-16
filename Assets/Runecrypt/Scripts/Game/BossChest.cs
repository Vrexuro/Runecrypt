using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Peti boss (spec M5b §5): isi diundi saat muncul, dibuka dengan Interact, isinya tidak terlihat sebelum dibuka.
    // Semua isinya menjadi anak induk peti (ruangan), jadi ikut tidur saat pemain pergi.
    // Tidak bangun karena didekati, supaya pemain yang lewat ke Gerbang Segel tidak memicu Mimik.
    public class BossChest : Interactable
    {
        [SerializeField] Sprite closedSprite, openSprite;
        [SerializeField] GameObject rewardPrefab; // ChestReward: relic belum dimiliki, atau pulih penuh bila habis
        [SerializeField] Enemy mimicPrefab;
        [SerializeField] CurseDefinition curse;
        [SerializeField] FeedbackProfile openProfile, curseProfile; // M5c-1

        static readonly Vector3 InFront = new Vector3(0f, -1.3f); // di luar collider peti, supaya relic terlihat dan terjangkau

        public ChestOutcome Outcome { get; private set; }
        bool opened;

        public override PickupCardData Card => new PickupCardData
        {
            Title = "SEALED CHEST", TitleColor = MenuKit.Gold, Kind = "", Body = "Reward or ruin.", Verb = "OPEN", ExtraLift = 0.25f,
        };

        public override bool CanInteract => !opened;
        public override float ExtraReach => 0.5f;

        // Tanda Mimik (spec M5b §5, GDD §6.4): peti yang berisi Mimik bergetar pelan sampai dibuka.
        void Update()
        {
            if (opened || Outcome != ChestOutcome.Mimic) return;
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 9f) * Mathf.Max(0f, Mathf.Sin(Time.time * 1.3f)) * 4f);
        }

        public void Init(ChestOutcome outcome, GameObject reward = null, Enemy mimic = null, CurseDefinition curseDef = null)
        {
            Outcome = outcome;
            if (reward != null) rewardPrefab = reward;
            if (mimic != null) mimicPrefab = mimic;
            if (curseDef != null) curse = curseDef;
        }

        public override void Interact(PlayerController player)
        {
            if (opened) return;
            opened = true;
            FeedbackPlayer.Play(openProfile, transform.position);
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && openSprite != null) sr.sprite = openSprite;
            switch (Outcome)
            {
                case ChestOutcome.Reward:
                    if (rewardPrefab != null) Instantiate(rewardPrefab, transform.position + InFront, Quaternion.identity, transform.parent).SetActive(true);
                    break;
                case ChestOutcome.Mimic:
                    if (mimicPrefab != null)
                    {
                        var m = Instantiate(mimicPrefab, transform.position, Quaternion.identity, transform.parent);
                        m.gameObject.SetActive(true);
                    }
                    gameObject.SetActive(false); // peti berubah menjadi Mimik; collider hilang di frame ini juga
                    Destroy(gameObject); // SetLive(true) menghidupkan semua anak ruangan, jadi peti tidak boleh tersisa
                    break;
                case ChestOutcome.Curse:
                    CurseState.Apply(curse, player);
                    FeedbackPlayer.Play(curseProfile, transform.position);
                    break;
            }
        }
    }
}
