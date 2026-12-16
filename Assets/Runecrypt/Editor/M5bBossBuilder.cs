using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.EditorTools
{
    // M5b Task 5 (spec M5b §8): prefab Sang Guru / THE FALLEN KEEPER. Sprite dari ArtSource/scripts/codeart_guru.py (Art/Bosses).
    // Serangan meminjam aset Ossuarium, Pemungut, dan Sang Pemadam yang sudah dibangun (jalankan setelah BuildPemadam).
    public static partial class M4cMiniBossBuilder
    {
        [MenuItem("Runecrypt/M5b/Build Sang Guru")]
        public static void BuildGuru()
        {
            var jubah = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "JubahGuntur.prefab").GetComponent<Enemy>();
            // Angka awal, disetel saat playtest.
            var def = EnemyDef("SangGuru", "The Fallen Keeper", 480f, 1.4f, jubah);
            def.contactDamage = 2f;
            def.controlCooldown = ControlCooldown;
            def.deathEffect = DeathFx("DeathGuru", "guru_death_", 4, 8f);
            def.remains = null;
            EditorUtility.SetDirty(def);
            var data = Data("SangGuru", "THE FALLEN KEEPER", new[] { 0.66f, 0.33f });
            data.introSeconds = 0f; // cutscene Penyatuan sudah menjadi intro
            EditorUtility.SetDirty(data);

            var go = Body("SangGuru", "guru_", 4, "guru_eyes_", 1.6f);
            AddEnemy(go, def, jubah);
            AddMiniBoss(go, data, null); // tanpa hati

            // Tulang: ayunan busur dekat dan seruduk berlajur (dari Ossuarium/Pemungut).
            var arc = new GameObject("SwingArc");
            arc.transform.SetParent(go.transform, false);
            var arcSr = arc.AddComponent<SpriteRenderer>();
            arcSr.sprite = S("swing_arc_0");
            arcSr.sharedMaterial = Unlit;
            arcSr.sortingOrder = TelegraphOrder;
            arcSr.color = new Color(1f, 0.85f, 0.6f, 0.35f);
            arcSr.enabled = false;
            var swing = go.AddComponent<ArcSwing>();
            SetValues(swing, ("telegraph", 0.6f), ("cooldown", 1.8f), ("damage", 1f), ("radius", 2.2f), ("angle", 140f));
            Set(swing, "telegraphArc", arcSr);

            var pixel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runecrypt/Art/UI/hud_pixel.png");
            var charge = go.AddComponent<ChargeAttack>();
            SetValues(charge, ("telegraph", 0.8f), ("cooldown", 2.5f), ("damage", 1f), ("maxRoll", 1.5f), ("daze", 1f), ("rollMultiplier", 4f));
            // Lajur seruduk: jejak cakar asap merambat dari tubuh, tepinya tampil penuh sejak awal (pola Ossuarium).
            var lane = LanePart(go, "ChargeTelegraph", S("dark_lane_0"), new Color(1f, 1f, 1f, 0.85f), TelegraphOrder);
            lane.drawMode = SpriteDrawMode.Tiled;
            Set(charge, "telegraphLine", lane);
            var edge = new Color(0.72f, 0.52f, 1f, 0.9f);
            SetArray(charge, "laneEdges", new Object[] { LanePart(go, "LaneEdgeL", pixel, edge, TelegraphOrder),
                LanePart(go, "LaneEdgeR", pixel, edge, TelegraphOrder), LanePart(go, "LaneEdgeEnd", pixel, edge, TelegraphOrder) });
            Set(charge, "shakeVisual", go.transform.Find("Eyes"));
            Set(charge, "impactProfile", AssetDatabase.LoadAssetAtPath<FeedbackProfile>(DataDir + "Feedback/OssuariumImpact.asset"));

            // Sumbu: memadamkan Anglo dari jauh.
            var snuffer = go.AddComponent<LightSnuffer>();
            SetValues(snuffer, ("telegraph", 0.8f), ("cooldown", 0f), ("damage", 0f));

            // Kelam: Cincin Kelam dan Hantaman dari Sang Pemadam.
            var violet = new Color(0.75f, 0.6f, 1f);
            var orb = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "DarkOrb.prefab").GetComponent<EnemyShot>();
            var ring = Pattern(go, orb, go.transform.Find("Eyes"), telegraph: 0.6f, cooldown: 2.4f, count: 18, waves: 2, gap: 0.4f, spin: 10f);
            Juice(ring, AssetDatabase.LoadAssetAtPath<FeedbackProfile>(DataDir + "Feedback/DarkRingCharge.asset"),
                AssetDatabase.LoadAssetAtPath<FeedbackProfile>(DataDir + "Feedback/DarkRingFire.asset"), null,
                Glow(go, "DarkRingGlow", violet, 3.5f, Vector2.zero));
            var slam = go.AddComponent<LobStrike>();
            SetValues(slam, ("telegraph", 0.9f), ("cooldown", 2.2f), ("damage", 1f), ("radius", 1.8f));
            Set(slam, "telegraphPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "DarkMark.prefab"));
            Set(slam, "blastPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "ColdFlame.prefab"));
            Set(slam, "blastProfile", AssetDatabase.LoadAssetAtPath<FeedbackProfile>(DataDir + "Feedback/DarkBlast.asset"));

            var brain = go.AddComponent<GuruBrain>();
            Set(brain, "swing", swing);
            Set(brain, "charge", charge);
            Set(brain, "snuffer", snuffer);
            Set(brain, "darkRing", ring);
            Set(brain, "slam", slam);
            Set(brain, "phaseProfile", FxProfile("GuruPhase", "sfx_shockwave", 0.7f, 0.08f, 0.7f, Ring("GuruPhaseRing", Color.white, 4f, 0.35f)));
            Save(go, "SangGuru");
            AssetDatabase.SaveAssets();
            Debug.Log("[M5bBossBuilder] Sang Guru dibangun.");
        }
    }
}
