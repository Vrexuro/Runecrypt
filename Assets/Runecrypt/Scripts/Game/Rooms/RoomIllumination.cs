using System.Collections;
using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Ruang musuh yang bersih menyala kembali (spec Ruangan Terang §5.3–5.6): roh penjaga terbang ke obor, obor
    // menyala bergiliran, lampu ruangan menghangat, lalu tulisan sang guru muncul. Anak langsung root ruangan,
    // jadi RoomInstance.SetLive ikut mematikan dan menyalakannya kembali tanpa kode simpan tambahan.
    public class RoomIllumination : MonoBehaviour
    {
        // Angka spec §5.4–5.5 (keputusan Claude, disetel saat playtest).
        const float StartDelay = 0.6f, Rise = 0.3f, Stagger = 0.25f, Flight = 0.6f;
        const float LightFull = 0.35f, LightRamp = 1.2f, WritingFade = 1f;
        static readonly Color RoomLightColor = new Color32(0xFF, 0xD9, 0xA0, 255);
        static readonly Color WritingColor = new Color32(0xFF, 0xCC, 0x66, 255), WritingOutline = new Color32(0x1A, 0x14, 0x20, 255);

        readonly List<WallTorch> torches = new List<WallTorch>();
        readonly List<EmberSpirit> flying = new List<EmberSpirit>();
        RoomInstance room;
        EmberSpirit emberPrefab;
        Light2D roomLight;
        Text writing;
        CanvasGroup writingGroup;
        RoomLightSource rule;
        Coroutine sequence;
        FeedbackProfile litProfile;

        public bool Done { get; private set; }
        public string Line { get; private set; }
        public float LightIntensity => roomLight.intensity;
        public float WritingAlpha => writingGroup.alpha;
        public int LitTorches => torches.FindAll(t => t.Lit).Count;
        public int TorchCount => torches.Count;

        public static RoomIllumination Attach(RoomInstance room, WallTorch torchPrefab, EmberSpirit emberPrefab,
            IReadOnlyList<Vector2Int> slots, FeedbackProfile litProfile = null)
        {
            var go = new GameObject("Illumination");
            go.transform.SetParent(room.transform, false);
            var glow = go.AddComponent<RoomIllumination>();
            glow.room = room;
            glow.emberPrefab = emberPrefab;
            glow.litProfile = litProfile;
            foreach (var s in slots)
                glow.torches.Add(Instantiate(torchPrefab, room.CellCenter(s), Quaternion.identity, go.transform));

            var lightGo = new GameObject("RoomLight");
            lightGo.transform.SetParent(go.transform, false);
            lightGo.transform.position = room.WorldRect.center;
            var light = lightGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.pointLightInnerRadius = 18f; // sudut 30x17 (±17,2 tile dari tengah) masih di cahaya penuh
            light.pointLightOuterRadius = 22f;
            light.color = RoomLightColor;
            light.intensity = 0f;
            light.shadowsEnabled = false;
            glow.roomLight = light;

            // Tulisan bara di dekat tembok atas bagian tengah.
            var canvas = WorldCanvas.Create("Writing", go.transform,
                new Vector2(room.WorldRect.center.x, room.Origin.y + RoomMap.Height - 1.5f), new Vector2(640f, 24f));
            canvas.GetComponent<Canvas>().sortingOrder = -5; // di atas lantai, di bawah pemain dan mata musuh
            glow.writingGroup = canvas.gameObject.AddComponent<CanvasGroup>();
            glow.writingGroup.alpha = 0f;
            glow.writing = WorldCanvas.AddText(canvas, "", 11, WritingColor, TextAnchor.MiddleCenter);
            var outline = glow.writing.gameObject.AddComponent<Outline>();
            outline.effectColor = WritingOutline;
            outline.effectDistance = new Vector2(1f, -1f);

            glow.rule = new RoomLightSource(glow);
            LightFieldHost.Field.Register(glow.rule); // OnEnable sudah lewat saat Attach; daftarkan sekarang
            return glow;
        }

        public void Begin(IReadOnlyList<Vector2> fallenAt, string line)
        {
            if (Done || sequence != null) return;
            Line = line;
            writing.text = line ?? "";
            sequence = StartCoroutine(Run(fallenAt));
        }

        // Keadaan akhir seketika: dipakai saat ruangan ditinggal di tengah urutan.
        public void Complete()
        {
            if (sequence != null) StopCoroutine(sequence);
            sequence = null;
            foreach (var e in flying) if (e != null) Destroy(e.gameObject);
            flying.Clear();
            foreach (var t in torches) t.SetLitInstant();
            roomLight.intensity = LightFull;
            writingGroup.alpha = Line != null ? 1f : 0f;
            Done = true;
        }

        IEnumerator Run(IReadOnlyList<Vector2> fallenAt)
        {
            yield return Wait(StartDelay);
            int n = fallenAt != null ? fallenAt.Count : 0;
            int arrived = 0;
            for (int i = 0; i < torches.Count; i++)
            {
                // Yang terakhir tumbang berangkat lebih dulu; tanpa catatan, bara naik dari tengah ruangan.
                Vector2 from = n > 0 ? fallenAt[(n - 1 - i % n + n) % n] : room.WorldRect.center;
                var torch = torches[i];
                var e = Instantiate(emberPrefab, from, Quaternion.identity, transform); // muncul di asal: jejak tidak tergaris dari pojok
                flying.Add(e);
                e.Fly(from, torch.transform.position, Rise, Flight, () => { torch.Ignite(); arrived++; });
                if (i < torches.Count - 1) yield return Wait(Stagger);
            }
            while (arrived < torches.Count) yield return null;
            flying.Clear();
            for (float t = 0f; t < LightRamp; t += Time.deltaTime)
            {
                roomLight.intensity = LightFull * t / LightRamp;
                yield return null;
            }
            roomLight.intensity = LightFull;
            Done = true; // cahaya aturan menyala bersamaan dengan lampu penuh (spec §5.5)
            FeedbackPlayer.Play(litProfile, room.WorldRect.center);
            if (Line != null)
                for (float t = 0f; t < WritingFade; t += Time.deltaTime)
                {
                    writingGroup.alpha = t / WritingFade;
                    yield return null;
                }
            writingGroup.alpha = Line != null ? 1f : 0f;
            sequence = null;
        }

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
        }

        void OnEnable()
        {
            if (rule != null) LightFieldHost.Field.Register(rule);
        }

        void OnDisable()
        {
            if (rule != null) LightFieldHost.Field.Unregister(rule);
            if (sequence != null) Complete(); // ditinggal di tengah urutan: kembali dalam keadaan terang penuh
        }

        // Seluruh ruangan aktif dihitung terang setelah lampu penuh (radius tak terhingga, seperti kilat ruangan).
        class RoomLightSource : ILightSource
        {
            readonly RoomIllumination owner;
            public RoomLightSource(RoomIllumination owner) => this.owner = owner;
            public Vector2 Position => owner.room.WorldRect.center;
            public float Radius => float.PositiveInfinity;
            public bool IsOn => owner != null && owner.Done && owner.isActiveAndEnabled;
        }
    }
}
