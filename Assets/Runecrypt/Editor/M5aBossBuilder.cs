using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // M5a Task 5 (spec M5a §4): prefab Sang Pemadam. Sprite dari ArtSource/scripts/make_pemadam.py (Art/Bosses).
    // Bagian dari M4cMiniBossBuilder supaya memakai helper mini boss yang sama.
    public static partial class M4cMiniBossBuilder
    {
        // Relatif tengah ruang boss (khusus_boss.txt 30x17): 2 Kristal Es lalu 2 Tiang Petir, di antara blok pilar.
        static readonly Vector2[] PemadamProps = { new Vector2(-4f, 3f), new Vector2(4f, -3f), new Vector2(-4f, -3f), new Vector2(4f, 3f) };

        [MenuItem("Runecrypt/M5a/Build Sang Pemadam")]
        public static void BuildPemadam()
        {
            var jubah = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "JubahGuntur.prefab").GetComponent<Enemy>();
            var pelita = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "PelitaSesat.prefab").GetComponent<Enemy>();

            var def = EnemyDef("SangPemadam", "The Extinguisher", 360f, 1.2f, jubah);
            def.contactDamage = 2f;
            def.controlCooldown = ControlCooldown; // buta dibatasi seperti mini boss; stun lolos lewat PemadamBrain
            def.deathEffect = DeathFx("DeathPemadam", "pemadam_death_", 4, 8f);
            def.remains = null;
            EditorUtility.SetDirty(def);
            var data = Data("SangPemadam", "The Extinguisher", new[] { 0.66f, 0.33f });
            data.introSeconds = 2f;
            EditorUtility.SetDirty(data);

            var go = Body("SangPemadam", "pemadam_", 4, "pemadam_eyes_", 1.3f);
            AddEnemy(go, def, jubah);
            AddMiniBoss(go, data, null); // boss akhir: tanpa hati, run langsung selesai

            var violet = new Color(0.75f, 0.6f, 1f);
            var orb = Shot("DarkOrb", "dark_orb_0", 4f, Color.white, "EmberShot", "sfx_bone_shard", trail: violet,
                wall: FxProfile("DarkOrbWall", null, 0f, 0f, 0f, Puff("DarkSparkFx", "fx_spark_", 3, violet, 0.8f)));
            var ring = Pattern(go, orb, go.transform.Find("Eyes"), telegraph: 0.6f, cooldown: 2.2f, count: 16, waves: 2, gap: 0.4f, spin: 11f);
            Juice(ring, FxProfile("DarkRingCharge", "sfx_charge_up", 0.4f, 0f, 0f, null),
                FxProfile("DarkRingFire", "sfx_shockwave", 0.45f, 0f, 0.1f, null), null,
                Glow(go, "DarkRingGlow", violet, 3f, Vector2.zero));

            var mark = TintedMark("DarkMark", new Color(1f, 0.9f, 1f, 0.8f), 1.2f);
            var bigMark = TintedMark("DarkMarkBig", new Color(1f, 0.85f, 1f, 0.8f), 2f);
            var boom = FxProfile("DarkBlast", null, 0f, 0.03f, 0.45f, Ring("DarkBlastRing", violet, 2f, 0.3f));
            var slam = go.AddComponent<LobStrike>();
            SetValues(slam, ("telegraph", 0.9f), ("cooldown", 2.2f), ("damage", 1f), ("radius", 1.8f));
            Set(slam, "telegraphPrefab", mark);
            Set(slam, "blastPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "ColdFlame.prefab"));
            Set(slam, "blastProfile", boom);
            var big = go.AddComponent<LobStrike>();
            SetValues(big, ("telegraph", 1.2f), ("cooldown", 3f), ("damage", 2f), ("radius", 3f));
            SetBool(big, "aroundSelf", true);
            Set(big, "telegraphPrefab", bigMark);
            Set(big, "blastProfile", FxProfile("DarkBlastBig", "sfx_shockwave", 0.6f, 0.05f, 0.7f, Ring("DarkBlastRingBig", violet, 4f, 0.4f)));

            var brain = go.AddComponent<PemadamBrain>();
            Set(brain, "darkRing", ring);
            Set(brain, "slam", slam);
            Set(brain, "bigSlam", big);
            Set(brain, "pelitaPrefab", pelita);
            Set(brain, "iceCrystalPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "IceCrystal.prefab"));
            Set(brain, "pillarPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "LightningPillar.prefab"));
            var so = new SerializedObject(brain);
            var offs = so.FindProperty("propOffsets");
            offs.arraySize = PemadamProps.Length;
            for (int i = 0; i < PemadamProps.Length; i++) offs.GetArrayElementAtIndex(i).vector2Value = PemadamProps[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            Save(go, "SangPemadam");
            AssetDatabase.SaveAssets();
            Debug.Log("[M5aBossBuilder] Sang Pemadam dibangun.");
        }

        // Lingkaran telegraph dari cold_mark (terang supaya terbaca), skala = radius / radius Nyala Dingin.
        static GameObject TintedMark(string name, Color color, float scale)
        {
            var go = new GameObject(name);
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("cold_mark_0");
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = TelegraphOrder;
            sr.color = color;
            return Save(go, name);
        }
    }
}
