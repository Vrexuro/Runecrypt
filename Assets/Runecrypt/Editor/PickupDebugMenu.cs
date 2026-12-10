using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // Alat playtest pickup (spec Pickup §5.3–5.4): taruh pickup di dekat pemain dan buka panel slot di Play mode,
    // untuk memeriksa kartu, panel, dan ikon tanpa mencari ruang harta.
    static class PickupDebugMenu
    {
        const string Root = "Runecrypt/Debug/Pickup/";
        const string Prefabs = "Assets/Runecrypt/Prefabs/", Skills = "Assets/Runecrypt/Data/Skills/";

        [MenuItem(Root + "Taruh Skill dan Relic")]
        static void Place()
        {
            var p = PlayerController.Instance;
            Spawn<SkillPickup>("SkillPickup", (Vector2)p.transform.position + Vector2.right).Init(Skill("NagaTimur"));
            var relics = AssetDatabase.FindAssets("t:RelicDefinition");
            if (relics.Length == 0) return;
            var relic = AssetDatabase.LoadAssetAtPath<RelicDefinition>(AssetDatabase.GUIDToAssetPath(relics[0]));
            Spawn<RelicPickup>("RelicPickup", (Vector2)p.transform.position + Vector2.left * 2.5f).Init(relic);
        }

        [MenuItem(Root + "Buka Panel Slot")]
        static void OpenChooser()
        {
            var p = PlayerController.Instance;
            if (p.Skills.Get(0) == null) p.Skills.TryAdd(Skill("CakramBara"));
            if (p.Skills.Get(1) == null) p.Skills.TryAdd(Skill("BintangRuntuh"));
            var pickup = Spawn<SkillPickup>("SkillPickup", (Vector2)p.transform.position + Vector2.right);
            pickup.Init(Skill("SabitBara"));
            SlotChooser.Open(pickup, p);
        }

        // M4b-2a: langsung beri relic 13–15 untuk memeriksa jejak dash, rantai Terbakar, dan tengkorak.
        [MenuItem(Root + "Beri Relic Perilaku")]
        static void GiveBehaviourRelics()
        {
            var p = PlayerController.Instance;
            foreach (var file in new[] { "SayapJelaga", "RantaiNyala", "TengkorakPijar" })
            {
                var r = AssetDatabase.LoadAssetAtPath<RelicDefinition>("Assets/Runecrypt/Data/Relics/" + file + ".asset");
                if (r != null && !System.Linq.Enumerable.Contains(p.Relics, r)) p.AddRelic(r);
            }
        }

        [MenuItem(Root + "Taruh Skill dan Relic", true), MenuItem(Root + "Buka Panel Slot", true), MenuItem(Root + "Beri Relic Perilaku", true)]
        static bool CanUse() => Application.isPlaying && PlayerController.Instance != null;

        static SkillDefinition Skill(string file) => AssetDatabase.LoadAssetAtPath<SkillDefinition>(Skills + file + ".asset");

        static T Spawn<T>(string prefab, Vector2 at) where T : Component
        {
            var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + prefab + ".prefab"), at, Quaternion.identity);
            go.SetActive(true);
            return go.GetComponent<T>();
        }
    }
}
