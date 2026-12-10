using Runecrypt.Game;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // Alat playtest progres (spec M4b-1): beri XP dan buka popup upgrade di Play mode tanpa membunuh musuh.
    static class ProgressDebugMenu
    {
        const string Root = "Runecrypt/Debug/Progres/";

        [MenuItem(Root + "+20 XP")]
        static void GiveXp() => PlayerController.Instance.Progress.AddXp(20);

        [MenuItem(Root + "Buka Popup Upgrade")]
        static void Open() => Object.FindFirstObjectByType<UpgradePanel>().TryOpen();

        // Diagnosis colok/cabut: catat setiap perubahan perangkat (edit dan Play mode).
        [InitializeOnLoadMethod]
        static void HookDeviceChanges()
        {
            InputSystem.onDeviceChange += (d, c) =>
                Debug.Log($"[Input] change={c} device={d.name} gamepads={Gamepad.all.Count} prompts={(InteractionService.GamepadPrompts ? "PAD" : "KB")} playing={Application.isPlaying}");
        }

        // Diagnosis gamepad: layout apa yang dikenali Input System untuk perangkat yang tercolok.
        [MenuItem("Runecrypt/Debug/Input/Log Perangkat")]
        static void LogDevices()
        {
            foreach (var d in InputSystem.devices)
                Debug.Log($"[Input] {d.name} layout={d.layout} gamepad={d is Gamepad} enabled={d.enabled} added={d.added} lastUpdate={d.lastUpdateTime:F1} now={UnityEngine.InputSystem.LowLevel.InputState.currentTime:F1} iface={d.description.interfaceName} caps={d.description.capabilities}");
            foreach (var d in InputSystem.disconnectedDevices) Debug.Log($"[Input] disconnected: {d.name}");
            Debug.Log($"[Input] Gamepad.current={(Gamepad.current != null ? Gamepad.current.name : "null")} total={InputSystem.devices.Count}");
        }

        [MenuItem(Root + "+20 XP", true)]
        [MenuItem(Root + "Buka Popup Upgrade", true)]
        static bool InPlay() => Application.isPlaying && PlayerController.Instance != null;
    }
}
