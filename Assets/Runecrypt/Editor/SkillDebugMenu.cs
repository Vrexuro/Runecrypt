using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // Alat playtest M3s2: pakai satu skill di Play mode tanpa mencari pickup (masuk slot 1, lalu ditekan).
    // Skill yang ditahan (Busur) dilepas otomatis pada 1,05 dtk, jadi Tembakan Sempurna ikut teruji.
    static class SkillDebugMenu
    {
        const string Root = "Runecrypt/Debug/Pakai Skill/";

        [MenuItem(Root + "Cakram Bara")] static void Disc() => Use("CakramBara");
        [MenuItem(Root + "Sabit Bara")] static void Scythe() => Use("SabitBara");
        [MenuItem(Root + "Busur Arang")] static void Bow() => Use("BusurArang");
        [MenuItem(Root + "Bintang Runtuh")] static void Star() => Use("BintangRuntuh");
        [MenuItem(Root + "Naga Timur")] static void Dragon() => Use("NagaTimur");

        [MenuItem(Root + "Cakram Bara", true), MenuItem(Root + "Sabit Bara", true), MenuItem(Root + "Busur Arang", true),
         MenuItem(Root + "Bintang Runtuh", true), MenuItem(Root + "Naga Timur", true)]
        static bool CanUse() => Application.isPlaying && PlayerController.Instance != null;

        static void Use(string file)
        {
            var p = PlayerController.Instance;
            var def = AssetDatabase.LoadAssetAtPath<SkillDefinition>("Assets/Runecrypt/Data/Skills/" + file + ".asset");
            if (p == null || def == null) return;
            if (!p.Skills.Has(def) && !p.Skills.TryAdd(def)) p.Skills.Swap(0, def);
            int slot = p.Skills.Get(0) == def ? 0 : 1;
            p.Skills.StartCooldown(slot, -999f); // abaikan cooldown untuk uji
            if (!p.PressSkill(slot, Time.time)) return;
            var fx = def.effectPrefab.GetComponent<SkillEffect>();
            if (fx == null || !fx.IsHeld) return;
            double releaseAt = EditorApplication.timeSinceStartup + 1.05;
            void Tick()
            {
                if (EditorApplication.timeSinceStartup < releaseAt) return;
                EditorApplication.update -= Tick;
                if (PlayerController.Instance != null) PlayerController.Instance.ReleaseSkill(slot, Time.time);
            }
            EditorApplication.update += Tick;
        }
    }
}
