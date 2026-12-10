using System;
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
        IDisposable anyButton;

        // Glyph tombol mengikuti perangkat terakhir yang dipakai.
        public static bool GamepadLast { get; private set; }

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
            anyButton = InputSystem.onAnyButtonPress.Call(c => GamepadLast = c.device is Gamepad);
        }

        void OnEnable() => controls.Enable();
        void OnDisable() => controls.Disable();

        void OnDestroy()
        {
            anyButton?.Dispose();
            controls.Dispose();
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            // F dulu, baru fokus diperbarui: F mengambil benda yang kartunya terlihat di frame sebelumnya.
            // F yang menutup panel slot di frame ini tidak langsung membukanya lagi.
            if (controls.Gameplay.Interact.WasPressedThisFrame() && Time.frameCount != SlotChooser.ClosedFrame) TryInteract();
            Refocus();
            // Stik juga menandai gamepad (onAnyButtonPress hanya untuk tombol).
            var pad = Gamepad.current;
            if (pad != null && (pad.leftStick.ReadValue().sqrMagnitude > 0.25f || pad.rightStick.ReadValue().sqrMagnitude > 0.25f))
                GamepadLast = true;
        }

        void LateUpdate()
        {
            if (Focused != null) card.Show(Focused.Card, Focused.transform.position, GamepadLast);
            else card.Hide();
        }

        // Dipanggil saat F ditekan (dan oleh test). Selalu mengambil benda yang kartunya tampil.
        internal void TryInteract()
        {
            var player = PlayerController.Instance;
            if (Focused == null || player == null || player.Health.IsDead || !Focused.CanInteract || UpgradePanel.IsOpen) return;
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
                float d = Vector2.Distance(p, it.transform.position);
                if (d <= best) { best = d; nearest = it; }
            }
            if (nearest != null) Focused = nearest;
            else if (Focused == null || !Focused.isActiveAndEnabled || !Focused.CanInteract
                     || Vector2.Distance(p, Focused.transform.position) > ExitRadius) Focused = null;
        }
    }
}
