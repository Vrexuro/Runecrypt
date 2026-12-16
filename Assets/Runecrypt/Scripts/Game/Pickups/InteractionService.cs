using System;
using Runecrypt.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace Runecrypt.Game
{
    // Satu layanan per scene (spec Pickup §5.3): memilih benda interaktif terdekat di sekitar pemain, menampilkan
    // kartunya, dan menjalankan Interact saat F / West ditekan. Kartu masuk di 1,25 tile, keluar di 1,6 tile.
    // Dibuat otomatis oleh Interactable pertama, jadi semua scene (lantai, arena lama, test) mendapatkannya.
    public class InteractionService : MonoBehaviour
    {
        public const float EnterRadius = 1.25f, ExitRadius = 1.6f;

        public static InteractionService Instance { get; private set; }

        RunecryptControls controls;
        PickupCard card;

        // Glyph tombol: gamepad selama ada gamepad tercolok; keyboard tetap bisa dipakai (permintaan user 10 Des 2026).
        public static bool GamepadPrompts => PromptOverride ?? AnyLivePad();
        internal static bool? PromptOverride; // test: paksa petunjuk keyboard/gamepad
        // Editor bisa menyimpan gamepad "hantu" dari sesi lama yang tak pernah dihapus setelah dicabut dan tak pernah
        // mengirim data (lastUpdateTime 0 atau negatif). Gamepad asli mengirim state saat tercolok; yang dicabut dihapus Unity.
        internal static bool IsLive(Gamepad g) => g.added && g.lastUpdateTime > 0;

        static bool AnyLivePad()
        {
            foreach (var g in Gamepad.all) if (IsLive(g)) return true;
            return false;
        }

        public Interactable Focused { get; private set; }
        internal bool CardVisible => card != null && card.Visible;

        public static void Ensure()
        {
            if (Instance == null && Application.isPlaying) new GameObject("InteractionService").AddComponent<InteractionService>();
        }

        void Awake()
        {
            Instance = this;
            controls = new RunecryptControls();
            card = PickupCard.Create(transform);
        }

        void OnEnable() => controls.Enable();
        void OnDisable() => controls.Disable();

        void OnDestroy()
        {
            controls.Dispose();
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            // F dulu, baru fokus diperbarui: F mengambil benda yang kartunya terlihat di frame sebelumnya.
            // F yang menutup panel slot di frame ini tidak langsung membukanya lagi.
            if (controls.Gameplay.Interact.WasPressedThisFrame() && Time.frameCount != SlotChooser.ClosedFrame) TryInteract();
            Refocus();
        }

        void LateUpdate()
        {
            if (Focused != null) card.Show(Focused.Card, Focused.transform.position, GamepadPrompts);
            else card.Hide();
        }

        // Dipanggil saat F ditekan (dan oleh test). Selalu mengambil benda yang kartunya tampil.
        internal void TryInteract()
        {
            var player = PlayerController.Instance;
            if (Focused == null || player == null || player.Health.IsDead || !Focused.CanInteract || UpgradePanel.IsOpen || GamePause.IsPaused) return;
            var target = Focused;
            Focused = null;
            target.Interact(player);
        }

        void Refocus()
        {
            var player = PlayerController.Instance;
            if (player == null || player.Health.IsDead || !player.isActiveAndEnabled || SlotChooser.IsOpen || UpgradePanel.IsOpen) { Focused = null; return; }
            Vector2 p = player.transform.position;
            Interactable nearest = null;
            float best = EnterRadius;
            foreach (var it in Interactable.All)
            {
                if (!it.CanInteract) continue;
                float d = Vector2.Distance(p, it.transform.position) - it.ExtraReach;
                if (d <= best) { best = d; nearest = it; }
            }
            if (nearest != null) Focused = nearest;
            else if (Focused == null || !Focused.isActiveAndEnabled || !Focused.CanInteract
                     || Vector2.Distance(p, Focused.transform.position) - Focused.ExtraReach > ExitRadius) Focused = null;
        }
    }
}
