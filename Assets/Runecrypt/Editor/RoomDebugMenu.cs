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

        // Hitungan bersih dinaikkan ke 4/9 supaya ruang musuh berikutnya menjadi slot mini boss (spec M4c §5.1).
        [MenuItem(Root + "Ke Ruang Mini Boss 5")]
        static void GoToMiniBoss5() => GoToMiniBoss(4);

        [MenuItem(Root + "Ke Ruang Mini Boss 10")]
        static void GoToMiniBoss10() => GoToMiniBoss(9);

        static void GoToMiniBoss(int cleared)
        {
            var d = Object.FindFirstObjectByType<FloorDirector>();
            while (d.Progress.Cleared < cleared) d.Progress.MarkCleared();
            GoToEnemyRoom();
        }

        [MenuItem(Root + "Ke Ruang Boss")]
        static void GoToBoss()
        {
            var d = Object.FindFirstObjectByType<FloorDirector>();
            d.EnterRoom(d.Layout.Boss, DoorSide.Up);
        }

        // M5b: langsung ke Ruang Terdalam (cutscene penyatuan lalu sang guru), tanpa mengalahkan Sang Pemadam.
        [MenuItem(Root + "Ke Ruang Terdalam")]
        static void GoToDeepest()
        {
            var f = Object.FindFirstObjectByType<FinaleDirector>();
            if (f != null) f.StartCoroutine(f.EnterDeepest());
        }

        // Run baru di sesi yang sama: cutscene yang sudah ditonton memakai versi pendeknya.
        [MenuItem(Root + "Mulai Ulang Lantai")]
        static void Restart() => SceneFlow.LoadFloor();

        [MenuItem(Root + "Ke Ruang Harta")]
        static void GoToTreasure()
        {
            var d = Object.FindFirstObjectByType<FloorDirector>();
            d.EnterRoom(d.Layout.Rooms.First(r => r.Kind == RoomKind.Treasure), DoorSide.Up);
        }

        // Layar judul: pilih START tanpa keyboard, untuk memeriksa cerita pembuka.
        [MenuItem(Root + "Pilih START di Judul")]
        static void PickStart()
        {
            var menu = Object.FindFirstObjectByType<TitleMenu>();
            if (menu != null) menu.Choose(0);
        }

        [MenuItem(Root + "Buka Peti")]
        static void OpenChest()
        {
            var c = Interactable.All.FirstOrDefault(i => (i is BossChest || i is TreasureChest) && i.CanInteract);
            if (c != null) c.Interact(PlayerController.Instance);
        }

        // M5c-2: peti boss dengan isi tertentu muncul di dekat pemain dan langsung dibuka, untuk memeriksa cutscene-nya.
        [MenuItem(Root + "Uji Peti Hadiah")] static void TestReward() => TestChest(ChestOutcome.Reward);
        [MenuItem(Root + "Uji Peti Mimik")] static void TestMimic() => TestChest(ChestOutcome.Mimic);
        [MenuItem(Root + "Uji Peti Kutukan")] static void TestCurse() => TestChest(ChestOutcome.Curse);

        static void TestChest(ChestOutcome outcome)
        {
            var p = PlayerController.Instance;
            var d = Object.FindFirstObjectByType<FloorDirector>();
            var prefab = AssetDatabase.LoadAssetAtPath<BossChest>("Assets/Runecrypt/Prefabs/BossChest.prefab");
            foreach (var old in Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None))
                if (old.transform.parent == d.transform) Object.Destroy(old.gameObject); // sisa uji sebelumnya
            var chest = Object.Instantiate(prefab, p.transform.position + new Vector3(2.2f, 0.4f), Quaternion.identity, d.transform);
            chest.Init(outcome);
            chest.Interact(p);
        }

        // Peta Lentera: buka/tutup peta penuh seolah Tab ditahan, untuk screenshot tanpa keyboard.
        static bool mapHeld;
        [MenuItem(Root + "Tahan atau Lepas Peta Penuh")]
        static void ToggleFullMap()
        {
            mapHeld = !mapHeld;
            HudView.Instance.SetMapHeld(mapHeld);
        }

        [MenuItem(Root + "Kalahkan Musuh Hidup")]
        static void KillAlive()
        {
            foreach (var e in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None).Where(e => e.enabled))
                e.TakeHit(new HitInfo(999f, Element.None, false, e.transform.position));
            var p = PlayerController.Instance;
            if (p != null) p.Health.Heal(p.Health.Max); // pemain diam selama uji tidak boleh tumbang
        }

        [MenuItem(Root + "Ke Ruang Musuh Terdekat", true), MenuItem(Root + "Kalahkan Musuh Hidup", true),
         MenuItem(Root + "Ke Ruang Mini Boss 5", true), MenuItem(Root + "Ke Ruang Mini Boss 10", true),
         MenuItem(Root + "Ke Ruang Boss", true), MenuItem(Root + "Ke Ruang Terdalam", true),
         MenuItem(Root + "Buka Peti", true), MenuItem(Root + "Uji Peti Hadiah", true), MenuItem(Root + "Uji Peti Mimik", true), MenuItem(Root + "Uji Peti Kutukan", true), MenuItem(Root + "Ke Ruang Harta", true),
         MenuItem(Root + "Mulai Ulang Lantai", true)]
        static bool CanUse() => Application.isPlaying && Object.FindFirstObjectByType<FloorDirector>() != null;
    }
}
