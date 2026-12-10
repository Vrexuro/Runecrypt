using Runecrypt.Game;
using UnityEditor;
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

        [MenuItem(Root + "+20 XP", true)]
        [MenuItem(Root + "Buka Popup Upgrade", true)]
        static bool InPlay() => Application.isPlaying && PlayerController.Instance != null;
    }
}
