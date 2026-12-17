using System.Collections;
using System.Linq;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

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
        [Tooltip("M5c-2 (M5cChestCutsceneBuilder). Kosong = terbuka langsung.")]
        [SerializeField] CutsceneDefinition rewardScene, mimicScene, curseScene;

        static readonly Vector3 InFront = new Vector3(0f, -1.3f); // di luar collider peti, supaya relic terlihat dan terjangkau

        public ChestOutcome Outcome { get; private set; }
        bool opened, resolved;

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

        public void ConfigureCutscenes(CutsceneDefinition reward, CutsceneDefinition mimic, CutsceneDefinition curseDef)
        {
            rewardScene = reward; mimicScene = mimic; curseScene = curseDef;
        }

        public override void Interact(PlayerController player)
        {
            if (opened) return;
            opened = true;
            var def = Outcome == ChestOutcome.Mimic ? mimicScene : Outcome == ChestOutcome.Curse ? curseScene : rewardScene;
            if (def == null)
            {
                OpenLid();
                Give(player);
                return;
            }
            var host = CutscenePlayer.GetOrCreate(); // bukan peti: peti Mimik menghancurkan dirinya di event result
            host.StartCoroutine(PlayScene(host, def, player));
        }

        // Nama anchor, aktor, lampu, dan event dipakai aset Peti* (M5cChestCutsceneBuilder).
        IEnumerator PlayScene(CutscenePlayer host, CutsceneDefinition def, PlayerController player)
        {
            var ctx = new CutsceneContext { Camera = FindFirstObjectByType<CameraFollow>(), Shake = FindFirstObjectByType<CameraShake>() };
            var front = new GameObject("Anchor_front").transform;
            front.SetParent(transform.parent, false);
            front.position = transform.position + InFront;
            ctx.Anchors["chest"] = transform;
            ctx.Anchors["front"] = front;
            ctx.Actors["chest"] = gameObject;
            var fx = transform.Find("Fx");
            if (fx != null) ctx.Actors["fx"] = fx.gameObject;
            AddLight(ctx, "glow", this);
            AddLight(ctx, "player", player);
            ctx.Invoked += key =>
            {
                if (key == "open") OpenLid();
                else if (key == "result") Give(player);
            };
            var before = ctx.Lights.Values.Select(l => (light: l, l.intensity, l.color)).ToList();
            yield return host.Run(def, ctx);
            // Ditonton, dilewati, atau terputus karena pemain tumbang: lampu selalu kembali seperti semula.
            foreach (var (light, intensity, color) in before)
                if (light != null) { light.intensity = intensity; light.color = color; }
            if (front != null) Destroy(front.gameObject);
        }

        static void AddLight(CutsceneContext ctx, string key, Component owner)
        {
            var l = owner != null ? owner.GetComponentInChildren<Light2D>(true) : null;
            if (l != null) ctx.Lights[key] = l;
        }

        void OpenLid()
        {
            FeedbackPlayer.Play(openProfile, transform.position);
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && openSprite != null) sr.sprite = openSprite;
        }

        void Give(PlayerController player)
        {
            if (resolved) return;
            resolved = true;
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
