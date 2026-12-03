using System.Linq;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // Alat playtest ruangan terang (spec 2026-12-03): lompat ke ruang musuh terdekat yang belum bersih dan kalahkan
    // musuh yang hidup, untuk memeriksa obor, lampu, dan tulisan tanpa bertarung manual.
    static class RoomDebugMenu
    {
        const string Root = "Runecrypt/Debug/Ruangan/";

        [MenuItem(Root + "Ke Ruang Musuh Terdekat")]
        static void GoToEnemyRoom()
        {
            var d = Object.FindFirstObjectByType<FloorDirector>();
            var target = d.Layout.Rooms.Where(r => r.Kind == RoomKind.Enemy && !d.Visited.Contains(r))
                .OrderBy(r => r.Distance).FirstOrDefault();
            if (target != null) d.EnterRoom(target, DoorSide.Up);
        }

        [MenuItem(Root + "Kalahkan Musuh Hidup")]
        static void KillAlive()
        {
            foreach (var e in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Where(e => e.enabled))
                e.TakeHit(new HitInfo(999f, Element.None, false, e.transform.position));
            var p = PlayerController.Instance;
            if (p != null) p.Health.Heal(p.Health.Max); // pemain diam selama uji tidak boleh tumbang
        }

        [MenuItem(Root + "Ke Ruang Musuh Terdekat", true), MenuItem(Root + "Kalahkan Musuh Hidup", true)]
        static bool CanUse() => Application.isPlaying && Object.FindFirstObjectByType<FloorDirector>() != null;
    }
}
