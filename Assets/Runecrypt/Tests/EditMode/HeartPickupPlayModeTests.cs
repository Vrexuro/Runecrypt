using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Pickup hati dari guci (spec Pickup §5.1–5.2). Scene test kosong; objek di x ≥ 100.
    public class HeartPickupPlayModeTests
    {
        const float X = 100f;
        const string Prefabs = "Assets/Runecrypt/Prefabs/";

        static T Spawn<T>(string prefab, Vector2 pos) where T : Component =>
            Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + prefab + ".prefab"), pos, Quaternion.identity)
                .GetComponent<T>();

        // Waktu berskala (test hati tidak memakai hit-stop); batas waktu nyata supaya test tidak menggantung.
        internal static IEnumerator WaitScaled(float seconds)
        {
            float end = Time.time + seconds, guard = Time.realtimeSinceStartup + seconds + 5f;
            while (Time.time < end && Time.realtimeSinceStartup < guard) yield return null;
        }

        static PlayerController Player(Vector2 pos)
        {
            var p = CryptKitPlayModeTests.MakePlayer(pos);
            p.gameObject.layer = LayerMask.NameToLayer("Player");
            return p;
        }

        static HeartPickup Heart(Vector2 at)
        {
            var h = Spawn<HeartPickup>("HeartPickup", at);
            h.Launch(at, Vector2.zero); // mendarat di tempat
            return h;
        }

        static HeartPickup[] Hearts() => Object.FindObjectsByType<HeartPickup>(FindObjectsSortMode.None);

        [UnityTest]
        public IEnumerator Heart_LandsAwayFromUrn()
        {
            yield return new EnterPlayMode();
            var urn = Spawn<AshUrn>("AshUrn", new Vector2(X, 0f));
            urn.random = () => 0f; // jatuh; arah 0 rad (kanan), jarak 0,8
            urn.TakeHit(new HitInfo(99f, Element.Fire, false, urn.transform.position));
            var heart = Hearts().Single();
            bool landedEarly = heart.Landed;
            yield return WaitScaled(0.4f);
            float d = Vector2.Distance(heart.transform.position, urn.transform.position);
            bool landed = heart.Landed;
            yield return new ExitPlayMode();
            Assert.IsFalse(landedEarly, "masih melayang saat baru dilempar");
            Assert.IsTrue(landed, "mendarat setelah 0,35 dtk");
            Assert.That(d, Is.InRange(0.79f, 1.21f), "terlempar 0,8–1,2 tile dari guci");
        }

        [UnityTest]
        public IEnumerator Heart_NotCollectableUntilSettled()
        {
            yield return new EnterPlayMode();
            var heart = Spawn<HeartPickup>("HeartPickup", new Vector2(X, 0f));
            heart.Launch(new Vector2(X, 0f), Vector2.right);
            while (!heart.Landed) yield return null;
            bool early = heart.Collectable;
            yield return WaitScaled(0.3f);
            bool later = heart.Collectable;
            yield return new ExitPlayMode();
            Assert.IsFalse(early, "belum bisa diambil tepat saat mendarat");
            Assert.IsTrue(later, "bisa diambil 0,25 dtk setelah mendarat");
        }

        [UnityTest]
        public IEnumerator Heart_InjuredPlayerHealsOne()
        {
            yield return new EnterPlayMode();
            var p = Player(new Vector2(X, 0f));
            p.Health.TakeDamage(2f);
            var heart = Heart(new Vector2(X + 1.2f, 0f)); // di dalam magnet 1,5 tile
            yield return WaitScaled(1.5f);
            float hp = p.Health.Current;
            bool gone = heart == null;
            yield return new ExitPlayMode();
            Assert.AreEqual(5f, hp, 1e-4f, "+1 HP (setengah hati)");
            Assert.IsTrue(gone, "hati habis setelah diambil");
        }

        [UnityTest]
        public IEnumerator Heart_FullHpStaysAndIsNotPulled()
        {
            yield return new EnterPlayMode();
            var p = Player(new Vector2(X, 0f));
            var heart = Heart(new Vector2(X + 1f, 0f));
            yield return WaitScaled(1f);
            bool present = heart != null;
            float moved = present ? Vector2.Distance(heart.transform.position, new Vector2(X + 1f, 0f)) : -1f;
            float hp = p.Health.Current;
            yield return new ExitPlayMode();
            Assert.IsTrue(present, "HP penuh: hati tetap di lantai");
            Assert.AreEqual(0f, moved, 1e-3f, "tidak ditarik magnet");
            Assert.AreEqual(6f, hp, 1e-4f);
        }

        // Review Focus 1: hati yang menunggu langsung bisa diambil saat pemain terluka, tanpa mundur dulu.
        [UnityTest]
        public IEnumerator Heart_FullHpThenHurt_PickedWhileStanding()
        {
            yield return new EnterPlayMode();
            var p = Player(new Vector2(X, 0f));
            var heart = Heart(new Vector2(X, 0f));
            yield return WaitScaled(1f);
            bool waited = heart != null;
            p.Health.TakeDamage(1f);
            yield return WaitScaled(1f);
            float hp = p.Health.Current;
            bool gone = heart == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(waited, "HP penuh: tidak diambil");
            Assert.AreEqual(6f, hp, 1e-4f, "terluka 1 lalu pulih 1");
            Assert.IsTrue(gone);
        }

        // Review akhir (Important 1): dorongan HP penuh tidak boleh memasukkan hati ke dinding; hati tetap bisa diambil.
        [UnityTest]
        public IEnumerator Heart_FullHpNudge_StaysOutOfWall()
        {
            yield return new EnterPlayMode();
            var wall = new GameObject("Wall") { layer = LayerMask.NameToLayer("Walls") };
            wall.transform.position = new Vector2(X + 1.25f, 0f); // muka dinding di X + 0,75
            wall.AddComponent<BoxCollider2D>().size = Vector2.one;
            var p = Player(new Vector2(X, 0f));
            var heart = Heart(new Vector2(X + 0.45f, 0f)); // di antara pemain dan dinding, dalam jangkauan dorongan
            yield return WaitScaled(1f);
            bool inWall = Physics2D.OverlapCircle(heart.transform.position, 0.1f, LayerMask.GetMask("Walls")) != null;
            p.Health.TakeDamage(1f);
            yield return WaitScaled(1f);
            float hp = p.Health.Current;
            yield return new ExitPlayMode();
            Assert.IsFalse(inWall, "dorongan berhenti sebelum dinding");
            Assert.AreEqual(6f, hp, 1e-4f, "hati tetap bisa diambil setelah terluka");
        }

        [UnityTest]
        public IEnumerator Heart_DoesNotExpire()
        {
            yield return new EnterPlayMode();
            var heart = Heart(new Vector2(X, 0f));
            Time.timeScale = 10f; // 15 dtk waktu game dalam ±1,5 dtk nyata
            yield return WaitScaled(15f);
            Time.timeScale = 1f;
            bool present = heart != null;
            yield return new ExitPlayMode();
            Assert.IsTrue(present, "hati tidak hilang seiring waktu");
        }

        [UnityTest]
        public IEnumerator Urn_UsesHeartDropper()
        {
            yield return new EnterPlayMode();
            Player(new Vector2(X - 20f, 0f)); // HP penuh: peluang 20%
            var lucky = Spawn<AshUrn>("AshUrn", new Vector2(X, 0f));
            lucky.random = () => 0.19f;
            lucky.TakeHit(new HitInfo(99f, Element.Fire, false, lucky.transform.position));
            int afterLucky = Hearts().Length;
            var unlucky = Spawn<AshUrn>("AshUrn", new Vector2(X + 10f, 0f));
            unlucky.random = () => 0.21f;
            unlucky.TakeHit(new HitInfo(99f, Element.Fire, false, unlucky.transform.position));
            int afterUnlucky = Hearts().Length;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, afterLucky, "undian 0,19 < 20%: jatuh");
            Assert.AreEqual(1, afterUnlucky, "undian 0,21: tidak jatuh");
        }
        // Minor review pickup: ruangan dinonaktifkan di tengah pop tidak meninggalkan hati hantu.
        [UnityTest]
        public IEnumerator Heart_DisabledDuringPop_IsRemoved()
        {
            yield return new EnterPlayMode();
            var p = Player(new Vector2(X, 0f));
            p.Health.TakeDamage(1f);
            var heart = Heart(new Vector2(X, 0f));
            float guard = Time.realtimeSinceStartup + 3f;
            while (p.Health.Current < 6f && Time.realtimeSinceStartup < guard) yield return null;
            heart.gameObject.SetActive(false); // seperti ruangan ditinggal saat pop 0,1 dtk berjalan
            yield return null;
            bool gone = heart == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(gone, "hati yang sudah diambil hilang walau pop terputus");
        }
    }
}
