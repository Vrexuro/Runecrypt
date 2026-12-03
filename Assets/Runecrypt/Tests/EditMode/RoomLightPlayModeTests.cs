using System.Collections;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Ruangan terang (spec 2026-12-03): obor dinding, bara roh, dan urutan menyala. Objek di x ≥ 100.
    public class RoomLightPlayModeTests
    {
        const float X = 100f;
        const string Prefabs = "Assets/Runecrypt/Prefabs/";

        static T Prefab<T>(string name) where T : Component =>
            AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab").GetComponent<T>();

        [Test]
        public void Torch_StartsDark()
        {
            var torch = Prefab<WallTorch>("WallTorch");
            Assert.IsFalse(torch.Lit);
            Assert.IsFalse(torch.GetComponentInChildren<Light2D>(true).enabled, "lampu obor mati sejak awal");
            Assert.AreEqual("wall_torch_dead", torch.GetComponent<SpriteRenderer>().sprite.name);
        }

        // Spec §5.7: tiga SFX sintesis, masing-masing di profilnya sendiri dan terpasang di prefab.
        [TestCase("SpiritRise", "sfx_spirit_rise")]
        [TestCase("TorchIgnite", "sfx_torch_ignite")]
        [TestCase("RoomLit", "sfx_room_lit")]
        public void RoomLightProfiles_HaveClips(string profile, string clip)
        {
            var p = AssetDatabase.LoadAssetAtPath<Runecrypt.Core.FeedbackProfile>("Assets/Runecrypt/Data/Feedback/" + profile + ".asset");
            Assert.IsNotNull(p, profile + " ada");
            Assert.AreEqual(1, p.clips.Length);
            Assert.AreEqual(clip, p.clips[0].name);
            Assert.AreEqual(0f, p.shakeTrauma, "tanpa guncangan");
        }

        [Test]
        public void Prefabs_UseRoomLightProfiles()
        {
            Assert.AreEqual("TorchIgnite", new SerializedObject(Prefab<WallTorch>("WallTorch")).FindProperty("igniteProfile").objectReferenceValue.name);
            Assert.AreEqual("SpiritRise", new SerializedObject(Prefab<EmberSpirit>("EmberSpirit")).FindProperty("riseProfile").objectReferenceValue.name);
        }

        [UnityTest]
        public IEnumerator Torch_IgniteLightsUp()
        {
            yield return new EnterPlayMode();
            var torch = Object.Instantiate(Prefab<WallTorch>("WallTorch"), new Vector2(X, 0f), Quaternion.identity);
            yield return null;
            torch.Ignite();
            yield return null;
            bool lit = torch.Lit, light = torch.GetComponentInChildren<Light2D>(true).enabled;
            string sprite = torch.GetComponent<SpriteRenderer>().sprite.name;
            yield return new ExitPlayMode();
            Assert.IsTrue(lit);
            Assert.IsTrue(light, "lampu obor menyala");
            Assert.AreNotEqual("wall_torch_dead", sprite, "sprite api");
        }

        [UnityTest]
        public IEnumerator Ember_ArrivesAfterRiseAndFlight()
        {
            yield return new EnterPlayMode();
            var spirit = Object.Instantiate(Prefab<EmberSpirit>("EmberSpirit"));
            Vector2 a = new Vector2(X, 0f), b = new Vector2(X + 4f, 6f);
            bool arrived = false;
            Vector2 at = Vector2.zero;
            spirit.Fly(a, b, 0.3f, 0.6f, () => { arrived = true; at = spirit.transform.position; });
            yield return HeartPickupPlayModeTests.WaitScaled(0.5f);
            bool early = arrived;
            yield return HeartPickupPlayModeTests.WaitScaled(0.7f);
            bool gone = spirit == null;
            yield return new ExitPlayMode();
            Assert.IsFalse(early, "masih terbang di 0,5 dtk");
            Assert.IsTrue(arrived, "tiba setelah ±0,9 dtk");
            Assert.Less(Vector2.Distance(at, b), 0.05f, "tiba di obor");
            Assert.IsTrue(gone, "bara hilang setelah tiba");
        }

        // ---------- Task 3: RoomIllumination ----------
        const float FullLight = 0.35f;
        static readonly Vector2Int Origin = new Vector2Int(300, 0);

        static (RoomInstance room, RoomIllumination glow) MakeRoom()
        {
            var map = Runecrypt.Core.RoomMap.Parse(RoomMapTests.Kapel);
            var room = RoomStamper.Stamp(map, RoomStamperPlayModeTests.TestPalette(), Origin, null, "UjiTerang", new Runecrypt.Core.DoorSide[0]);
            var glow = RoomIllumination.Attach(room, Prefab<WallTorch>("WallTorch"), Prefab<EmberSpirit>("EmberSpirit"),
                Runecrypt.Core.TorchSlots.Pick(map));
            return (room, glow);
        }

        static Vector2[] Fallen => new[] { new Vector2(Origin.x + 5.5f, 3.5f), new Vector2(Origin.x + 24.5f, 12.5f) };

        static bool LitAt(Vector2 p) => LightFieldHost.Field.IsLit(p);

        [UnityTest]
        public IEnumerator Sequence_TorchesThenLightThenWriting()
        {
            yield return new EnterPlayMode();
            var (room, glow) = MakeRoom();
            yield return null;
            glow.Begin(Fallen, "baris uji");
            float start = Time.time;
            int torchesAtHalf = -1;
            bool lightBeforeTorches = false, writingBeforeLight = false;
            float guard = Time.realtimeSinceStartup + 10f;
            while (!glow.Done && Time.realtimeSinceStartup < guard)
            {
                if (torchesAtHalf < 0 && Time.time - start >= 0.5f) torchesAtHalf = glow.LitTorches;
                if (glow.LightIntensity > 0f && glow.LitTorches < 4) lightBeforeTorches = true;
                if (glow.WritingAlpha > 0f && glow.LightIntensity < FullLight - 1e-3f) writingBeforeLight = true;
                yield return null;
            }
            bool done = glow.Done;
            yield return HeartPickupPlayModeTests.WaitScaled(1.2f); // tulisan memudar masuk 1 dtk setelah lampu penuh
            int torches = glow.LitTorches;
            float light = glow.LightIntensity, alpha = glow.WritingAlpha;
            string line = glow.Line;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, torchesAtHalf, "0,5 dtk: belum ada obor menyala");
            Assert.IsFalse(lightBeforeTorches, "lampu ruangan baru naik setelah 4 obor");
            Assert.IsFalse(writingBeforeLight, "tulisan baru muncul setelah lampu penuh");
            Assert.IsTrue(done);
            Assert.AreEqual(4, torches);
            Assert.AreEqual(FullLight, light, 1e-3f);
            Assert.AreEqual(1f, alpha, 1e-3f);
            Assert.AreEqual("baris uji", line);
        }

        [UnityTest]
        public IEnumerator RuleLight_OnlyAfterLightFull()
        {
            yield return new EnterPlayMode();
            var (room, glow) = MakeRoom();
            Vector2 corner = room.CellCenter(new Vector2Int(1, 1));
            yield return null;
            bool litBefore = LitAt(corner);
            glow.Begin(Fallen, null);
            bool ruleBeforeLight = false;
            float guard = Time.realtimeSinceStartup + 10f;
            while (!glow.Done && Time.realtimeSinceStartup < guard)
            {
                if (LitAt(corner) && glow.LightIntensity < FullLight - 1e-3f) ruleBeforeLight = true;
                yield return null;
            }
            bool litAfter = LitAt(corner);
            yield return new ExitPlayMode();
            Assert.IsFalse(litBefore, "gelap sebelum bersih");
            Assert.IsFalse(ruleBeforeLight, "dihitung terang hanya setelah lampu penuh");
            Assert.IsTrue(litAfter, "seluruh ruangan dihitung terang");
        }

        // Review Focus 1: ruangan bersih yang tidak aktif tidak membuat ruangan lain terang.
        [UnityTest]
        public IEnumerator RuleLight_OffWhenRoomInactive()
        {
            yield return new EnterPlayMode();
            var (room, glow) = MakeRoom();
            Vector2 elsewhere = new Vector2(Origin.x + 300f, 0f);
            yield return null;
            glow.Begin(Fallen, null);
            glow.Complete();
            bool litWhileActive = LitAt(elsewhere);
            room.SetLive(false);
            yield return null;
            bool litWhileInactive = LitAt(elsewhere);
            yield return new ExitPlayMode();
            Assert.IsTrue(litWhileActive, "sumber ruangan berradius tak terhingga saat aktif");
            Assert.IsFalse(litWhileInactive, "mati bersama ruangannya");
        }

        [UnityTest]
        public IEnumerator Complete_OnDisableMidSequence()
        {
            yield return new EnterPlayMode();
            var (room, glow) = MakeRoom();
            yield return null;
            glow.Begin(Fallen, "baris uji");
            yield return HeartPickupPlayModeTests.WaitScaled(1f);
            room.SetLive(false);
            yield return null;
            room.SetLive(true);
            yield return null;
            bool done = glow.Done;
            int torches = glow.LitTorches;
            float light = glow.LightIntensity, alpha = glow.WritingAlpha;
            int embers = Object.FindObjectsByType<EmberSpirit>(FindObjectsSortMode.None).Length;
            yield return new ExitPlayMode();
            Assert.IsTrue(done, "keluar di tengah urutan: langsung selesai");
            Assert.AreEqual(4, torches);
            Assert.AreEqual(FullLight, light, 1e-3f);
            Assert.AreEqual(1f, alpha, 1e-3f);
            Assert.AreEqual(0, embers, "bara yang masih terbang dibersihkan");
        }

        [UnityTest]
        public IEnumerator Embers_StartAtFallenPositions()
        {
            yield return new EnterPlayMode();
            var (room, glow) = MakeRoom();
            yield return null;
            glow.Begin(Fallen, null);
            EmberSpirit first = null;
            float guard = Time.realtimeSinceStartup + 3f;
            while (first == null && Time.realtimeSinceStartup < guard)
            {
                first = Object.FindFirstObjectByType<EmberSpirit>();
                yield return null;
            }
            Vector2 at = first != null ? (Vector2)first.transform.position : Vector2.zero;
            yield return new ExitPlayMode();
            Assert.IsNotNull(first);
            Assert.Less(Vector2.Distance(at, Fallen[1]), 0.6f, "bara pertama dari musuh yang terakhir tumbang");
        }

        [UnityTest]
        public IEnumerator NullLine_NoWriting()
        {
            yield return new EnterPlayMode();
            var (room, glow) = MakeRoom();
            yield return null;
            glow.Begin(Fallen, null);
            glow.Complete();
            bool done = glow.Done;
            float alpha = glow.WritingAlpha;
            string line = glow.Line;
            yield return new ExitPlayMode();
            Assert.IsTrue(done);
            Assert.IsNull(line);
            Assert.AreEqual(0f, alpha, 1e-3f, "tanpa tulisan di kedalaman tanpa naskah");
        }

        // Minor review ruangan: lampu ruangan sampai ke sudut, karena seluruh ruangan dihitung terang.
        [UnityTest]
        public IEnumerator RoomLight_CoversCorners()
        {
            yield return new EnterPlayMode();
            var (room, glow) = MakeRoom();
            var light = glow.transform.Find("RoomLight").GetComponent<Light2D>();
            float corner = Vector2.Distance(room.WorldRect.center, room.WorldRect.min);
            float outer = light.pointLightOuterRadius, inner = light.pointLightInnerRadius;
            yield return new ExitPlayMode();
            Assert.GreaterOrEqual(inner, corner, "sudut masih di area cahaya penuh");
            Assert.Greater(outer, inner);
        }

        // Minor review ruangan: tulisan dinding di bawah pemain dan mata musuh (order 10).
        [UnityTest]
        public IEnumerator Writing_DrawsBelowCharacters()
        {
            yield return new EnterPlayMode();
            var (room, glow) = MakeRoom();
            int order = glow.GetComponentInChildren<Canvas>(true).sortingOrder;
            yield return new ExitPlayMode();
            Assert.Less(order, 0, "di atas lantai, di bawah karakter");
        }
    }
}
