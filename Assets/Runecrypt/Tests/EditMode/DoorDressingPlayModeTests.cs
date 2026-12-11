using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;
using static Runecrypt.Tests.FloorDirectorPlayModeTests;

namespace Runecrypt.Tests
{
    // M5b Task 8: pintu ke ruang harta berbingkai emas; pintu ke ruang boss bertirai dan memadamkan obor (spec M5b §12).
    public class DoorDressingPlayModeTests
    {
        const float X = 800f;

        static DoorGate GateTo(FloorDirector d, RoomKind kind, out FloorRoom from)
        {
            foreach (var room in d.Layout.Rooms)
                foreach (var g in d.Instances.First(i => i.name.StartsWith($"Room_{room.Cell.x}_{room.Cell.y}_")).Gates)
                {
                    var next = d.Layout.At(room.Cell + FloorLayout.Step(g.Side));
                    if (next != null && next.Kind == kind) { from = room; return g; }
                }
            from = null;
            return null;
        }

        [UnityTest]
        public IEnumerator TreasureDoor_HasGoldFrame()
        {
            yield return new EnterPlayMode();
            var d = Make();
            yield return null;
            var gate = GateTo(d, RoomKind.Treasure, out _);
            bool framed = gate != null && gate.transform.Find("GoldFrame") != null;
            var other = GateTo(d, RoomKind.Enemy, out _);
            bool plain = other != null && other.transform.Find("GoldFrame") == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(framed, "pintu ke ruang harta berbingkai emas");
            Assert.IsTrue(plain, "pintu biasa tanpa bingkai");
        }

        [UnityTest]
        public IEnumerator BossDoor_UsesDefinitionPrefab()
        {
            yield return new EnterPlayMode();
            var curtain = new GameObject("CurtainTest");
            curtain.SetActive(false);
            var d = Make(configure: f =>
            {
                var boss = MiniTemplate();
                boss.Definition.doorPrefab = curtain;
                f.ConfigureFinalBoss(boss);
            });
            yield return null;
            var gate = GateTo(d, RoomKind.Boss, out _);
            var dressed = gate != null ? gate.transform.Find("CurtainTest(Clone)") : null;
            bool active = dressed != null && dressed.gameObject.activeSelf;
            yield return new ExitPlayMode();
            Assert.IsNotNull(dressed, "tirai dari MiniBossDefinition.doorPrefab");
            Assert.IsTrue(active);
        }

        static (BossDoorAura aura, WallTorch torch, WallTorch far) MakeAura()
        {
            var aura = new GameObject("Aura").AddComponent<BossDoorAura>();
            aura.transform.position = new Vector2(X, 0f);
            var torch = new GameObject("Torch").AddComponent<WallTorch>();
            torch.transform.position = new Vector2(X + 2f, 0f);
            torch.SetLitInstant();
            var far = new GameObject("FarTorch").AddComponent<WallTorch>();
            far.transform.position = new Vector2(X + 6f, 0f);
            far.SetLitInstant();
            return (aura, torch, far);
        }

        [UnityTest]
        public IEnumerator BossDoor_Near_SnuffsTorchesAndDims()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1f, 0f));
            var (_, torch, far) = MakeAura();
            yield return null;
            yield return null;
            float scale = player.LightRadiusScale;
            bool snuffed = torch.Suppressed, farLit = !far.Suppressed;
            yield return new ExitPlayMode();
            Assert.AreEqual(0.9f, scale, 1e-4f);
            Assert.IsTrue(snuffed, "obor dalam 3 petak padam");
            Assert.IsTrue(farLit, "obor jauh tetap menyala");
        }

        [UnityTest]
        public IEnumerator BossDoor_Leave_Restores()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X + 1f, 0f));
            var (aura, torch, _) = MakeAura();
            yield return null;
            yield return null;
            player.transform.position = new Vector2(X + 10f, 0f);
            player.GetComponent<Rigidbody2D>().position = new Vector2(X + 10f, 0f);
            yield return null;
            yield return null;
            float scale = player.LightRadiusScale;
            bool relit = !torch.Suppressed && torch.Lit;
            player.transform.position = new Vector2(X + 1f, 0f);
            player.GetComponent<Rigidbody2D>().position = new Vector2(X + 1f, 0f);
            yield return null;
            yield return null;
            aura.gameObject.SetActive(false); // ruangan dinonaktifkan saat pemain pindah
            float afterDisable = player.LightRadiusScale;
            yield return new ExitPlayMode();
            Assert.AreEqual(1f, scale, 1e-4f);
            Assert.IsTrue(relit);
            Assert.AreEqual(1f, afterDisable, 1e-4f, "nonaktif mencabut peredup");
        }
    }
}
