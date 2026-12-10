using System.Collections.Generic;
using System.IO;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // M2 (Docs/plans/2026-11-18-m2-mesin-konten.md Task 9): 10 relic data, prefab Kobaran dan pickup relic,
    // serta anak-anak musuh (ikon status, penanda homing).
    // Dipanggil dari M1ActorBuilder supaya "Runecrypt/M1/Build All" tetap mereproduksi scene.
    public static class M2ContentBuilder
    {
        const string RelicDir = "Assets/Runecrypt/Data/Relics/";
        const string PrefabDir = "Assets/Runecrypt/Prefabs/";
        const string JuiceArt = "Assets/Runecrypt/Art/Juice/";
        const string UnlitMat = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        public class Assets
        {
            public List<RelicDefinition> relics;
            public BlazeRing blaze;
            public RelicPickup pickup;
        }

        public static Assets BuildAssets(FeedbackProfile pickupProfile)
        {
            Directory.CreateDirectory(RelicDir);
            var a = new Assets
            {
                relics = BuildRelics(),
                blaze = BuildBlaze(),
                pickup = BuildPickup(pickupProfile),
            };
            AssetDatabase.SaveAssets();
            return a;
        }

        // GDD §5.2 relic 1–12. Relic 13–15 butuh perilaku baru di luar stat, menyusul di M4.
        static List<RelicDefinition> BuildRelics()
        {
            var relics = BuildStatRelics();
            relics.AddRange(M4bProgressBuilder.BuildBehaviourRelics()); // M4b-2a: relic 13–15
            return relics;
        }

        static List<RelicDefinition> BuildStatRelics() => new List<RelicDefinition>
        {
            Relic("BaraKembar", "Twin Embers", "Each shot fires 2 fireballs spread 10 degrees apart.", false,
                M(Stat.ProjectileCount, StatOp.Add, 1f)),
            Relic("TaringObsidian", "Obsidian Fang", "Fireballs pierce 1 extra enemy.", false,
                M(Stat.Pierce, StatOp.Add, 1f)),
            Relic("CerminRetak", "Cracked Mirror", "Fireballs bounce off walls 2 times.", false,
                M(Stat.Bounce, StatOp.Add, 2f)),
            Relic("MataNgengat", "Moth Eye", "Fireballs slowly curve toward the nearest lit enemy.", false,
                M(Stat.HomingTurn, StatOp.Add, 180f)),
            Relic("SumbuPanjang", "Long Wick", "Range +30%, fireballs cast a wider light.", false,
                M(Stat.Range, StatOp.Percent, 0.3f), M(Stat.ProjectileLight, StatOp.Percent, 0.3f)),
            Relic("LilinGanda", "Double Candle", "Fire rate +20%.", false,
                M(Stat.FireRate, StatOp.Percent, 0.2f)),
            Relic("AbuPekat", "Choking Ash", "Blaze lasts 2 seconds longer.", false,
                M(Stat.BurnDuration, StatOp.Add, 2f)),
            Relic("ArangBerat", "Heavy Coal", "Fireballs 40% bigger and damage +20%, but 15% slower.", false,
                M(Stat.ProjectileSize, StatOp.Percent, 0.4f), M(Stat.Damage, StatOp.Percent, 0.2f),
                M(Stat.ProjectileSpeed, StatOp.Percent, -0.15f)),
            Relic("LenteraTulang", "Bone Lantern", "Your light radius +25%.", false,
                M(Stat.LightRadius, StatOp.Percent, 0.25f)),
            Relic("JantungTungku", "Furnace Heart", "Max HP +2 (one heart) and full heal.", true,
                M(Stat.MaxHp, StatOp.Add, 2f)),
            // M3a: relic 11 (GDD §5.2).
            Relic("MahkotaAsap", "Smoke Crown", "Steam radius and duration +50%.", false,
                M(Stat.SteamRadius, StatOp.Percent, 0.5f), M(Stat.SteamDuration, StatOp.Percent, 0.5f)),
            // M3b: relic 12 (GDD §5.2).
            Relic("GemaGuntur", "Thunder Echo", "Light Burst: radius +1 tile, lit 1 second longer.", false,
                M(Stat.LightBurstRadius, StatOp.Add, 1f), M(Stat.LightBurstDuration, StatOp.Add, 1f)),
        };

        static StatMod M(Stat s, StatOp op, float v) => new StatMod { stat = s, op = op, value = v };

        static readonly HashSet<string> RareRelics = new HashSet<string>
            { "BaraKembar", "CerminRetak", "MataNgengat", "JantungTungku", "RantaiNyala", "TengkorakPijar" };

        internal static RelicDefinition Relic(string file, string name, string desc, bool healFull, params StatMod[] mods)
        {
            var relic = M1ActorBuilder.LoadOrCreate<RelicDefinition>(RelicDir + file + ".asset", r =>
            {
                r.icon = Sprite("relic_orb");
                r.mods = mods;
                r.healFull = healFull;
            });
            relic.displayName = name; // teks tampil selalu diperbarui pada aset lama
            relic.rarity = RareRelics.Contains(file) ? RelicRarity.Rare : RelicRarity.Common; // M4b-2a
            relic.description = desc;
            EditorUtility.SetDirty(relic);
            return relic;
        }

        // Kobaran: cincin yang mengembang ke diameter 5 (radius 2,5) dan lampu yang menyala 0,5 detik.
        static BlazeRing BuildBlaze()
        {
            var go = new GameObject("BlazeRing");
            // M3s2 (spec Efek Skill §5.5): lidah api, gelombang kejut, lingkar hangus, asap, bara sisa.
            M3sSkillBuilder.DressBlaze(go);

            var light = M1Builder.MakePointLight("Light", go.transform, "#FF8A3D", 4.5f);
            light.gameObject.SetActive(false); // dinyalakan BlazeRing.Init sebelum damage
            // M2.6: kilatan besar (visual, tanpa aturan cahaya), percikan, dan guncangan sedang.
            M1JuiceBuilder.AddFlare(go.transform, "#FFB060", 5.5f, 2.2f, 0.2f);
            var burst = M1ActorBuilder.LoadOrCreate<FeedbackProfile>("Assets/Runecrypt/Data/Feedback/BlazeBurst.asset", _ => { });
            burst.shakeTrauma = 0.35f;
            burst.particlePrefab = M1JuiceBuilder.BuildBlazeSparks();
            M3sSkillBuilder.Sound(burst, "sfx_blaze"); // M3s2: dentum Kobaran
            EditorUtility.SetDirty(burst);
            var blaze = go.AddComponent<BlazeRing>();
            Set(blaze, "lightSource", light.GetComponent<LightSourceBehaviour>());
            Set(blaze, "burstProfile", burst);
            var lso = new SerializedObject(blaze);
            lso.FindProperty("lifetime").floatValue = 1.8f; // M3s2: lingkar hangus 1,6 dtk ikut objek ini
            lso.ApplyModifiedPropertiesWithoutUndo();
            return Save(go, "BlazeRing").GetComponent<BlazeRing>();
        }

        static RelicPickup BuildPickup(FeedbackProfile profile)
        {
            var go = new GameObject("RelicPickup");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite("relic_orb");
            sr.sharedMaterial = Mat(UnlitMat);
            sr.sortingOrder = 1;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            var pickup = go.AddComponent<RelicPickup>();
            Set(pickup, "pickupProfile", profile);
            M1Builder.MakePointLight("Light", go.transform, "#FFCC66", 1f).shadowsEnabled = false;
            return Save(go, "RelicPickup").GetComponent<RelicPickup>();
        }

        // Anak musuh M2. Dipanggil dari M1ActorBuilder.BuildEnemyPrefab sebelum prefab disimpan.
        public static void AddEnemyParts(GameObject go, Enemy enemy)
        {
            Set(enemy, "blindIcon", Icon(go, "BlindIcon", "icon_blind", new Vector2(0f, 0.75f)));
            Set(enemy, "stunIcon", Icon(go, "StunIcon", "icon_stun", new Vector2(0f, 0.75f)));
            Set(enemy, "homingMarker", Icon(go, "HomingMarker", "homing_marker", new Vector2(0.45f, 0.45f)));
        }

        static GameObject Icon(GameObject parent, string name, string sprite, Vector2 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite(sprite);
            sr.sharedMaterial = Mat(UnlitMat);
            sr.sortingOrder = 6;
            go.SetActive(false);
            return go;
        }

        static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static GameObject Save(GameObject go, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        internal static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(JuiceArt + name + ".png");
        static Material Mat(string path) => AssetDatabase.LoadAssetAtPath<Material>(path);
    }
}
