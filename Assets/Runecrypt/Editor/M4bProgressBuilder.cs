using System.Collections.Generic;
using System.IO;
using Runecrypt.Core;
using UnityEditor;

namespace Runecrypt.EditorTools
{
    // M4b-1 (Docs/plans/2026-12-10-m4b-progres-pemain.md Task 3): 6 upgrade api/cahaya bertingkat I–III.
    // Dipanggil dari M1ActorBuilder saat membangun prefab Player.
    public static class M4bProgressBuilder
    {
        const string Dir = "Assets/Runecrypt/Data/Upgrades/";

        [MenuItem("Runecrypt/M4b/Build Upgrades")]
        public static void Menu()
        {
            BuildUpgrades();
            AssetDatabase.SaveAssets();
        }

        public static List<UpgradeDefinition> BuildUpgrades()
        {
            Directory.CreateDirectory(Dir);
            return new List<UpgradeDefinition>
            {
                Up("ApiMembara", "Searing Fire", "Fireball damage +10%.", UpgradePath.Fire, M(Stat.Damage, StatOp.Percent, 0.10f)),
                Up("BaraTakPadam", "Undying Ember", "Burn damage +25%.", UpgradePath.Fire, M(Stat.BurnDamage, StatOp.Percent, 0.25f)),
                Up("NapasTungku", "Furnace Breath", "Blaze cooldown -10%.", UpgradePath.Fire, M(Stat.BlazeCooldown, StatOp.Percent, -0.10f)),
                Up("CahayaMelebar", "Wider Glow", "Your light radius +10%.", UpgradePath.Light, M(Stat.LightRadius, StatOp.Percent, 0.10f)),
                Up("SorotTersingkap", "Exposing Light", "Lit enemies take +5% more damage.", UpgradePath.Light, M(Stat.ExposedDamage, StatOp.Add, 0.05f)),
                Up("LidahTerang", "Bright Shot", "Fireballs cast 20% more light.", UpgradePath.Light, M(Stat.ProjectileLight, StatOp.Percent, 0.20f)),
            };
        }

        static StatMod M(Stat s, StatOp op, float v) => new StatMod { stat = s, op = op, value = v };

        static UpgradeDefinition Up(string file, string name, string desc, UpgradePath path, StatMod mod)
        {
            var u = M1ActorBuilder.LoadOrCreate<UpgradeDefinition>(Dir + file + ".asset", _ => { });
            u.displayName = name; // data selalu diperbarui pada aset lama
            u.description = desc;
            u.path = path;
            u.maxTier = 3;
            u.mods = new[] { mod };
            EditorUtility.SetDirty(u);
            return u;
        }
    }
}
