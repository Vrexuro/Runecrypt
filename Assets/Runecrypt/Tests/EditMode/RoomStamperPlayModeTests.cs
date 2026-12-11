using System.Collections;
using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;

namespace Runecrypt.Tests
{
    // M4a Task 5: pengecap ruangan dari peta teks (spec M4a §5 pendekatan B, §6.4).
    public class RoomStamperPlayModeTests
    {
        static readonly Vector2Int Origin = new Vector2Int(200, 0);

        internal static RoomPalette TestPalette()
        {
            var p = ScriptableObject.CreateInstance<RoomPalette>();
            p.floorTiles = new TileBase[] { ScriptableObject.CreateInstance<Tile>() };
            var wall = ScriptableObject.CreateInstance<Tile>();
            wall.colliderType = Tile.ColliderType.Grid; // tile uji tanpa sprite: collider dari sel grid
            p.wallTile = wall;
            p.treasureDoorFrame = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f, 4f); // M5b: bingkai emas
            return p;
        }

        static RoomInstance StampKapel(params DoorSide[] open) =>
            RoomStamper.Stamp(RoomMap.Parse(RoomMapTests.Kapel), TestPalette(), Origin, null, "UjiKapel", open);

        static Collider2D SolidAt(Vector2 world) =>
            Physics2D.OverlapPointAll(world).FirstOrDefault(c => !c.isTrigger);

        [UnityTest]
        public IEnumerator Stamp_PillarBlocksAndCastsShadow()
        {
            yield return new EnterPlayMode();
            StampKapel(DoorSide.Up);
            yield return new WaitForFixedUpdate();
            var hit = SolidAt(new Vector2(Origin.x + 8.5f, Origin.y + 11.5f)); // tengah pilar kiri atas
            bool shadow = hit != null && hit.GetComponentInParent<ShadowCaster2D>() != null;
            yield return new ExitPlayMode();
            Assert.IsTrue(shadow, "pilar padat dan berbayangan");
        }

        [UnityTest]
        public IEnumerator Stamp_ClosedSidesAreWalls()
        {
            yield return new EnterPlayMode();
            StampKapel(DoorSide.Up);
            yield return new WaitForFixedUpdate();
            bool leftClosed = SolidAt(new Vector2(Origin.x + 0.5f, Origin.y + 8.5f)) != null;
            bool upOpen = SolidAt(new Vector2(Origin.x + 15f, Origin.y + 16.5f)) == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(leftClosed, "pintu kiri tidak terhubung = tembok");
            Assert.IsTrue(upOpen, "pintu atas terbuka");
        }

        [UnityTest]
        public IEnumerator Stamp_SpawnCountMatchesMap()
        {
            yield return new EnterPlayMode();
            int n = StampKapel(DoorSide.Up).Spawns.Count;
            yield return new ExitPlayMode();
            Assert.AreEqual(6, n);
        }

        [UnityTest]
        public IEnumerator Gate_LockedBlocksDoorway()
        {
            yield return new EnterPlayMode();
            var room = StampKapel(DoorSide.Up);
            room.Gate(DoorSide.Up).Locked = true;
            yield return new WaitForFixedUpdate();
            bool blocked = SolidAt(new Vector2(Origin.x + 15f, Origin.y + 16.5f)) != null;
            room.Gate(DoorSide.Up).Locked = false;
            yield return new WaitForFixedUpdate();
            bool open = SolidAt(new Vector2(Origin.x + 15f, Origin.y + 16.5f)) == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(blocked, "terkunci menghalangi");
            Assert.IsTrue(open, "terbuka bisa dilewati");
        }

        // Review akhir M4a (Important 1): pemain yang menempel di pintu terkunci tetap bisa keluar begitu pintu dibuka.
        [UnityTest]
        public IEnumerator Gate_PlayerWaitingInDoorway_ExitsWhenUnlocked()
        {
            yield return new EnterPlayMode();
            var room = StampKapel(DoorSide.Up);
            var gate = room.Gate(DoorSide.Up);
            gate.Locked = true;
            int exits = 0;
            gate.PlayerExited += _ => exits++;
            CryptKitPlayModeTests.MakePlayer(gate.transform.position); // berdiri di celah pintu
            for (int i = 0; i < 5; i++) yield return new WaitForFixedUpdate();
            int whileLocked = exits;
            gate.Locked = false;
            // Diagnostik: test ini kadang gagal hanya di suite penuh (belum terjelaskan); pesan gagal membawa bukti.
            float fixedBefore = Time.fixedTime;
            for (int i = 0; i < 5; i++) yield return new WaitForFixedUpdate();
            int afterUnlock = exits;
            string diag = $"timeScale={Time.timeScale} fixedSteps={(Time.fixedTime - fixedBefore) / Time.fixedDeltaTime:0.#} sim={Physics2D.simulationMode} paused={Runecrypt.Core.GamePause.IsPaused}";
            yield return new ExitPlayMode();
            Assert.AreEqual(0, whileLocked, "terkunci: tidak keluar");
            Assert.Greater(afterUnlock, 0, "dibuka: keluar tanpa harus mundur dulu; " + diag);
        }

        [UnityTest]
        public IEnumerator SetLive_False_DisablesContent()
        {
            yield return new EnterPlayMode();
            var room = StampKapel(DoorSide.Up);
            room.SetLive(false);
            yield return new WaitForFixedUpdate();
            bool gone = SolidAt(new Vector2(Origin.x + 8.5f, Origin.y + 11.5f)) == null;
            room.SetLive(true);
            yield return new WaitForFixedUpdate();
            bool back = SolidAt(new Vector2(Origin.x + 8.5f, Origin.y + 11.5f)) != null;
            yield return new ExitPlayMode();
            Assert.IsTrue(gone && back);
        }
    }
}
