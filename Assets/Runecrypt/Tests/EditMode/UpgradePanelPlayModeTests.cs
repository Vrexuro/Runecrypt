using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Popup upgrade (spec M4b-1 §5.4, §5.6, §5.8; rencana Task 4). Dunia tetap berjalan.
    public class UpgradePanelPlayModeTests
    {
        static readonly Vector2 Far = new Vector2(100f, 0f);

        static PlayerController MakePlayer()
        {
            new GameObject("Cam") { tag = "MainCamera" }.AddComponent<Camera>().transform.position = new Vector3(Far.x, Far.y, -10f);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Player.prefab");
            return Object.Instantiate(prefab, Far, Quaternion.identity).GetComponent<PlayerController>();
        }

        static UpgradePanel MakePanel() => new GameObject("UpgradePanel").AddComponent<UpgradePanel>();

        static int Fireballs() => Object.FindObjectsByType<Fireball>(FindObjectsSortMode.None).Length;

        [UnityTest]
        public IEnumerator Open_NeedsPoint()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer();
            var panel = MakePanel();
            yield return null;
            bool empty = panel.TryOpen();
            player.Progress.AddXp(8);
            bool withPoint = panel.TryOpen();
            int shown = panel.Shown.Count;
            float scale = Time.timeScale;
            bool paused = GamePause.IsPaused;
            panel.Close();
            yield return new ExitPlayMode();

            Assert.IsFalse(empty, "tanpa poin popup tidak terbuka");
            Assert.IsTrue(withPoint);
            Assert.AreEqual(3, shown);
            Assert.AreEqual(1f, scale, "dunia tetap berjalan");
            Assert.IsFalse(paused);
        }

        [UnityTest]
        public IEnumerator Reopen_ShowsSameCards()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer();
            var panel = MakePanel();
            yield return null;
            player.Progress.AddXp(8);
            panel.TryOpen();
            var first = new List<UpgradeDefinition>(panel.Shown);
            panel.Close();
            yield return null;
            panel.TryOpen();
            var second = new List<UpgradeDefinition>(panel.Shown);
            panel.Close();
            yield return new ExitPlayMode();

            CollectionAssert.AreEqual(first, second, "buka-tutup tidak mengacak ulang");
        }

        [UnityTest]
        public IEnumerator Choose_AppliesAndCloses()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer();
            var panel = MakePanel();
            yield return null;
            player.Progress.AddXp(8);
            panel.TryOpen();
            var picked = panel.Shown[0];
            bool ok = panel.Choose(0);
            bool open = UpgradePanel.IsOpen;
            int points = player.Progress.Points, tier = player.Upgrades.TierOf(picked);
            yield return new ExitPlayMode();

            Assert.IsTrue(ok);
            Assert.IsFalse(open);
            Assert.AreEqual(0, points);
            Assert.AreEqual(1, tier);
        }

        [UnityTest]
        public IEnumerator Choose_WithTwoPoints_StaysOpenWithNewOffer()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer();
            var panel = MakePanel();
            yield return null;
            player.Progress.AddXp(19); // 8 + 11 = dua level
            panel.TryOpen();
            panel.Choose(1);
            bool open = UpgradePanel.IsOpen;
            int shown = panel.Shown.Count, points = player.Progress.Points;
            panel.Close();
            yield return new ExitPlayMode();

            Assert.IsTrue(open, "masih ada poin: popup tetap terbuka");
            Assert.AreEqual(3, shown);
            Assert.AreEqual(1, points);
        }

        [UnityTest]
        public IEnumerator UpgradeKey_TogglesPanel()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer();
            var panel = MakePanel();
            yield return null;
            player.Progress.AddXp(8);
            panel.PressUpgradeForTests();
            bool opened = UpgradePanel.IsOpen;
            panel.PressUpgradeForTests();
            bool closed = !UpgradePanel.IsOpen;
            yield return new ExitPlayMode();

            Assert.IsTrue(opened);
            Assert.IsTrue(closed);
        }

        [UnityTest]
        public IEnumerator ChoosingCard_DoesNotFire()
        {
            yield return new EnterPlayMode();
            var mouse = InputSystem.AddDevice<Mouse>();
            int whileHeld, afterRepress;
            try
            {
                var player = MakePlayer();
                var panel = MakePanel();
                yield return null;
                player.Progress.AddXp(8);
                panel.TryOpen();
                yield return null;
                // Klik turun di frame yang sama dengan memilih kartu, lalu ditahan beberapa frame.
                InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
                InputSystem.Update();
                panel.Choose(0);
                for (int i = 0; i < 5; i++) yield return null;
                whileHeld = Fireballs();
                InputSystem.QueueStateEvent(mouse, new MouseState());
                InputSystem.Update();
                yield return null;
                InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
                InputSystem.Update();
                for (int i = 0; i < 3; i++) yield return null;
                afterRepress = Fireballs();
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
            }
            yield return new ExitPlayMode();

            Assert.AreEqual(0, whileHeld, "klik yang memilih kartu tidak ikut menembak");
            Assert.Greater(afterRepress, 0, "klik baru setelah dilepas menembak lagi");
        }

        // Mouse yang tergeletak diam di atas kartu pertama tidak merebut sorotan gamepad.
        [UnityTest]
        public IEnumerator Gamepad_WithRestingMouseOverCard_StillMoves()
        {
            yield return new EnterPlayMode();
            var mouse = InputSystem.AddDevice<Mouse>();
            var pad = InputSystem.AddDevice<Gamepad>();
            UpgradeDefinition second = null;
            int tier;
            try
            {
                var player = MakePlayer();
                var panel = MakePanel();
                yield return null;
                player.Progress.AddXp(8);
                panel.TryOpen();
                second = panel.Shown[1];
                yield return null;
                InputSystem.QueueStateEvent(mouse, new MouseState { position = panel.CardCenter(0) });
                yield return null; yield return null;
                InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.DpadRight));
                yield return null; yield return null;
                InputSystem.QueueStateEvent(pad, new GamepadState());
                yield return null;
                InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.South));
                yield return null; yield return null;
                tier = player.Upgrades.TierOf(second);
            }
            finally { InputSystem.RemoveDevice(pad); InputSystem.RemoveDevice(mouse); }
            yield return new ExitPlayMode();
            Assert.AreEqual(1, tier);
        }

        // Review akhir, temuan 1: A (gamepad) memilih kartu terakhir sekaligus Dash di frame yang sama.
        [UnityTest]
        public IEnumerator ClosingFrame_DoesNotDash()
        {
            yield return new EnterPlayMode();
            var pad = InputSystem.AddDevice<Gamepad>();
            float speed;
            try
            {
                var player = MakePlayer();
                MakePanel();
                for (int i = 0; i < 3; i++) yield return null;
                // Popup baru tertutup di frame berikutnya; A ditekan di frame itu juga.
                UpgradePanel.ClosedFrame = Time.frameCount + 1;
                InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.South));
                yield return null;
                yield return new WaitForFixedUpdate();
                speed = player.GetComponent<Rigidbody2D>().linearVelocity.magnitude;
            }
            finally
            {
                InputSystem.RemoveDevice(pad);
            }
            yield return new ExitPlayMode();
            Assert.Less(speed, 0.1f, "tombol yang menutup popup tidak ikut memicu dash");
        }

        // Review akhir, temuan 2: IsOpen statis tertinggal true bila anak panel hancur lebih dulu saat scene ditutup.
        [UnityTest]
        public IEnumerator DestroyedPanel_ClearsIsOpen()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer();
            var panel = MakePanel();
            yield return null;
            player.Progress.AddXp(8);
            panel.TryOpen();
            bool opened = UpgradePanel.IsOpen;
            Object.DestroyImmediate(panel.transform.GetChild(0).gameObject);
            Object.DestroyImmediate(panel.gameObject);
            bool after = UpgradePanel.IsOpen;
            yield return new ExitPlayMode();
            Assert.IsTrue(opened);
            Assert.IsFalse(after, "panel yang hancur tidak boleh mengunci input pemain");
        }

        [UnityTest]
        public IEnumerator Footer_ShowsPadButtons_WhenPadConnected()
        {
            yield return new EnterPlayMode();
            var pad = InputSystem.AddDevice<Gamepad>();
            string footer;
            try
            {
                var player = MakePlayer();
                var panel = MakePanel();
                yield return null;
                InputSystem.QueueStateEvent(pad, new GamepadState()); // gamepad asli mengirim state saat tercolok
                InputSystem.Update();
                player.Progress.AddXp(8);
                panel.TryOpen();
                footer = panel.FooterText;
            }
            finally { InputSystem.RemoveDevice(pad); }
            yield return new ExitPlayMode();
            Assert.AreEqual("[D-PAD] PICK  [A] CHOOSE  [B] CLOSE", footer);
        }

        // Laporan user 10 Des 2026: kartu tidak bisa dipilih dengan gamepad.
        [UnityTest]
        public IEnumerator Gamepad_DpadAndA_ChoosesCard()
        {
            yield return new EnterPlayMode();
            var pad = InputSystem.AddDevice<Gamepad>();
            UpgradeDefinition second = null;
            bool open; int tier;
            try
            {
                var player = MakePlayer();
                var panel = MakePanel();
                yield return null;
                player.Progress.AddXp(8);
                panel.TryOpen();
                second = panel.Shown[1];
                yield return null; yield return null;
                InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.DpadRight));
                yield return null; yield return null;
                InputSystem.QueueStateEvent(pad, new GamepadState());
                yield return null;
                InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.South));
                yield return null; yield return null;
                open = UpgradePanel.IsOpen;
                tier = player.Upgrades.TierOf(second);
            }
            finally { InputSystem.RemoveDevice(pad); }
            yield return new ExitPlayMode();
            Assert.IsFalse(open, "A memilih kartu dan menutup popup");
            Assert.AreEqual(1, tier, "D-pad kanan menyorot kartu kedua");
        }

        [UnityTest]
        public IEnumerator Movement_ContinuesWhileOpen()
        {
            yield return new EnterPlayMode();
            var keyboard = InputSystem.AddDevice<Keyboard>();
            float moved;
            try
            {
                var player = MakePlayer();
                var panel = MakePanel();
                yield return null;
                player.Progress.AddXp(8);
                panel.TryOpen();
                float x0 = player.transform.position.x;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                InputSystem.Update();
                yield return ProjectilePlayModeTests.Steps(10);
                moved = player.transform.position.x - x0;
                panel.Close();
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
            }
            yield return new ExitPlayMode();

            Assert.Greater(moved, 0.1f, "pemain tetap bisa bergerak saat popup terbuka");
        }

        [UnityTest]
        public IEnumerator PlayerDeath_ClosesPanelKeepsPoints()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer();
            var panel = MakePanel();
            yield return null;
            player.Progress.AddXp(8);
            panel.TryOpen();
            player.Health.TakeDamage(999f);
            yield return null;
            bool open = UpgradePanel.IsOpen;
            int points = player.Progress.Points;
            yield return new ExitPlayMode();

            Assert.IsFalse(open);
            Assert.AreEqual(1, points);
        }

        [UnityTest]
        public IEnumerator MapShown_BlocksAndCloses()
        {
            yield return new EnterPlayMode();
            var player = MakePlayer();
            var panel = MakePanel();
            yield return null;
            player.Progress.AddXp(8);
            panel.TryOpen();
            panel.MapShown = true;
            yield return null;
            bool closedByMap = !UpgradePanel.IsOpen;
            bool blocked = !panel.TryOpen();
            yield return new ExitPlayMode();

            Assert.IsTrue(closedByMap, "peta yang dibuka menutup popup");
            Assert.IsTrue(blocked, "popup tidak bisa dibuka saat peta tampil");
        }
    }
}
