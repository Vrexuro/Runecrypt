using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.EditorTools
{
    // M4c (Docs/plans/2026-12-03-m4c-mini-boss.md Task 8–9): prefab mini boss. Sprite dari codeart2d
    // (ArtSource/scripts/codeart_m4c.py lalu export_codeart.py). Juice dan LightRules dipinjam dari Tulang Penjaga,
    // jadi menu ini bisa dijalankan sendiri tanpa Build All. Angka di sini = spec M4c §5.2–5.4 (disetel saat playtest).
    public static partial class M4cMiniBossBuilder
    {
        const string Art = "Assets/Runecrypt/Art/Bosses/";
        const string EnemyArt = "Assets/Runecrypt/Art/Enemies/";
        const string DataDir = "Assets/Runecrypt/Data/";
        const string PrefabDir = "Assets/Runecrypt/Prefabs/";
        const string UnlitMat = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        const int TelegraphOrder = 9;

        [MenuItem("Runecrypt/M4c/Build Mini Boss")]
        public static void BuildAll()
        {
            var tulang = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "TulangPenjaga.prefab").GetComponent<Enemy>();
            var heart = BuildFullHeart();
            BuildOssuarium(tulang, heart);
            var jubah = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "JubahGuntur.prefab").GetComponent<Enemy>();
            var pelita = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "PelitaSesat.prefab").GetComponent<Enemy>();
            BuildPemungut(jubah, pelita, heart);
            AssetDatabase.SaveAssets();
            Debug.Log("[M4cMiniBossBuilder] Mini boss dibangun.");
        }

        // Hadiah mini boss: satu hati penuh (+2 HP), salinan HeartPickup.
        static HeartPickup BuildFullHeart()
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir + "HeartPickup.prefab"));
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = "HeartPickupFull";
            var so = new SerializedObject(go.GetComponent<HeartPickup>());
            so.FindProperty("heal").floatValue = 2f;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.transform.localScale = Vector3.one * 1.3f; // sedikit lebih besar dari hati biasa
            return Save(go, "HeartPickupFull").GetComponent<HeartPickup>();
        }

        static GameObject BuildOssuarium(Enemy tulang, HeartPickup heart)
        {
            var def = EnemyDef("Ossuarium", "Living Ossuary", 120f, 1.2f, tulang);
            def.deathEffect = DeathFx("DeathOssuarium", "ossuarium_death_", 3, 8f);
            def.remains = BigRemains(tulang.Definition.remains, "OssuariumRemains", 2.2f);
            def.controlCooldown = ControlCooldown;
            EditorUtility.SetDirty(def);

            var go = Body("Ossuarium", "ossuarium_idle_", 2, "ossuarium_eyes_", 1.1f);
            var enemy = AddEnemy(go, def, tulang);
            var boss = AddMiniBoss(go, Data("Ossuarium", "Living Ossuary", new[] { 0.67f, 0.33f }), heart);

            // Lajur seruduk (addendum 3 Des 2026): isi merah-jingga yang merambat, tepi tipis terang, tanda benturan.
            var pixel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Runecrypt/Art/UI/hud_pixel.png");
            var lineSr = LanePart(go, "ChargeTelegraph", pixel, new Color(1f, 0.32f, 0.15f, 0.35f), TelegraphOrder);
            var edgeColor = new Color(1f, 0.6f, 0.35f, 0.95f);
            var edges = new Object[]
            {
                LanePart(go, "LaneEdgeL", pixel, edgeColor, TelegraphOrder),
                LanePart(go, "LaneEdgeR", pixel, edgeColor, TelegraphOrder),
                LanePart(go, "LaneEdgeEnd", pixel, edgeColor, TelegraphOrder),
            };
            var impact = LanePart(go, "LaneImpact", AssetDatabase.LoadAssetAtPath<Sprite>(EnemyArt + "hop_marker_0.png"),
                new Color(1f, 0.45f, 0.25f, 0.9f), TelegraphOrder);
            var charge = go.AddComponent<ChargeAttack>();
            SetValues(charge, ("telegraph", 0.8f), ("cooldown", 1.5f), ("damage", 1f), ("maxRoll", 1.5f), ("daze", 1f),
                ("rollMultiplier", 4f));
            Set(charge, "telegraphLine", lineSr);
            SetArray(charge, "laneEdges", edges);
            Set(charge, "impactMark", impact);
            Set(charge, "shakeVisual", go.transform.Find("Eyes"));
            Set(charge, "impactProfile", FxProfile("OssuariumImpact", "sfx_boss_impact", 0.8f, 0.07f, 0.75f, ImpactFx()));

            // Serangan jarak jauh (spike 3 Des 2026): semburan kipas terbidik, spiral fase 2+, lingkaran saat benturan.
            var eyes = go.transform.Find("Eyes");
            var bone = new Color(0.95f, 0.9f, 0.8f);
            var orange = new Color(1f, 0.5f, 0.2f);
            var boneWall = FxProfile("BoneShardWall", null, 0f, 0f, 0f, Puff("BoneSparkFx", "fx_spark_", 3, bone, 0.8f));
            var slowShard = Shot("BoneShardShot", "bone_shard_0", 3.5f, Color.white, "BoneShard", "sfx_bone_shard",
                spin: 540f, trail: bone, wall: boneWall);
            var fastShard = Shot("BoneShardFast", "bone_shard_0", 5.5f, Color.white, "BoneShard", "sfx_bone_shard",
                spin: 720f, trail: bone, wall: boneWall);
            var boneBurst = Puff("BoneBurstFx", "fx_bone_burst_", 4, bone, 1.2f);
            var chargeUp = FxProfile("OssuariumChargeUp", "sfx_charge_up", 0.45f, 0f, 0f, null);
            var coreGlow = Glow(go, "CoreGlow", orange, 2.6f, new Vector2(0f, -0.1f));
            var volley = Pattern(go, fastShard, eyes, telegraph: 0.4f, cooldown: 0.8f, count: 5, waves: 3, gap: 0.25f, fan: 50f, aim: true);
            Juice(volley, chargeUp, FxProfile("BoneVolleyFire", "sfx_shard_burst", 0.4f, 0f, 0.12f, boneBurst), null, coreGlow);
            var spiral = Pattern(go, slowShard, eyes, telegraph: 0.5f, cooldown: 1f, count: 3, waves: 30, gap: 0.1f, spin: 14f);
            Juice(spiral, chargeUp, FxProfile("BoneSpiralFire", null, 0f, 0f, 0.03f, boneBurst),
                FxProfile("BoneSpiralOpen", "sfx_shockwave", 0.6f, 0.03f, 0.4f, Ring("ShockwaveOrange", orange, 2.5f, 0.35f)), coreGlow);
            Set(spiral, "floorRune", Rune(go, "SpiralRune", new Color(1f, 0.45f, 0.2f, 0.7f)));
            var impactRing = Pattern(go, slowShard, null, telegraph: 0f, cooldown: 0f, count: 12, waves: 1, gap: 0f);

            var core = M1Builder.MakePointLight("CoreLight", go.transform, "#FF8A3D", 1.5f);
            core.shadowsEnabled = false;
            core.transform.localPosition = new Vector3(0f, -0.1f, 0f);

            var brain = go.AddComponent<OssuariumBrain>();
            Set(brain, "summonPrefab", tulang);
            Set(brain, "bodyFlipbook", go.GetComponent<SpriteFlipbook>());
            SetSprites(brain, "crackedFrames", "ossuarium_cracked_", 2);
            SetSprites(brain, "coreFrames", "ossuarium_core_", 2);
            SetSprites(brain, "dazeFrames", "ossuarium_daze_", 1);
            Set(brain, "coreLight", core.gameObject);
            Set(brain, "shedProfile", Profile("OssuariumShed", 0.06f, 0.45f, "sfx_boss_shed"));
            Set(brain, "shardSprite", S("bone_shard_0"));
            Set(brain, "volley", volley);
            Set(brain, "spiral", spiral);
            Set(brain, "impactBurst", impactRing);
            SetValues(brain, ("phase3Cooldown", 1f));
            return Save(go, "Ossuarium");
        }

        // Titik tengah tiap lentera di galah (LANTERN_AT di codeart_m4c.py, kanvas 48 px, PPU 16).
        static readonly Vector2[] LanternAt = { new Vector2(1.156f, 0.625f), new Vector2(1.03f, -0.1875f), new Vector2(-0.53f, -0.4375f) };

        static GameObject BuildPemungut(Enemy jubah, Enemy pelita, HeartPickup heart)
        {
            var def = EnemyDef("Pemungut", "Wick Gatherer", 144f, 1f, jubah);
            def.deathEffect = DeathFx("DeathPemungut", "pemungut_death_", 3, 8f);
            def.remains = null; // jubah jatuh lemas: efek mati saja, tanpa sisa tulang
            def.controlCooldown = ControlCooldown;
            EditorUtility.SetDirty(def);

            var go = Body("Pemungut", "pemungut_idle_", 2, "pemungut_eyes_", 0.8f, eyesFrames: 1);
            AddEnemy(go, def, jubah);
            AddMiniBoss(go, Data("Pemungut", "Wick Gatherer", new[] { 0.5f }), heart);

            var flame = FreeFlame();
            var glass = Profile("LanternBreak", 0.04f, 0.5f, "sfx_glass_break", 0.15f);
            for (int i = 0; i < LanternAt.Length; i++)
            {
                var l = new GameObject("Lantern" + i) { layer = LayerMask.NameToLayer("Enemies") };
                l.transform.SetParent(go.transform, false);
                l.transform.localPosition = LanternAt[i];
                var sr = l.AddComponent<SpriteRenderer>();
                sr.sprite = S("lantern_0");
                sr.sharedMaterial = Unlit; // kaca lentera selalu tampak di gelap
                sr.sortingOrder = M1JuiceBuilder.EyesOrder;
                Flipbook(l, "lantern_", 2, 5f);
                var col = l.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.25f;
                var part = l.AddComponent<BreakablePart>();
                SetValues(part, ("hp", 6f), ("instantBreakDamage", 4f));
                Set(part, "freeFlamePrefab", flame);
                Set(part, "hitFlash", M1JuiceBuilder.AddHitFlash(l));
                Set(part, "breakProfile", glass);
            }

            var arc = new GameObject("SwingArc");
            arc.transform.SetParent(go.transform, false);
            var arcSr = arc.AddComponent<SpriteRenderer>();
            arcSr.sprite = S("swing_arc_0");
            arcSr.sharedMaterial = Unlit;
            arcSr.sortingOrder = TelegraphOrder;
            arcSr.color = new Color(1f, 0.85f, 0.6f, 0.35f);
            arcSr.enabled = false;
            var swing = go.AddComponent<ArcSwing>();
            SetValues(swing, ("telegraph", 0.6f), ("cooldown", 2f), ("damage", 1f), ("radius", 1.8f), ("angle", 120f));
            Set(swing, "telegraphArc", arcSr);

            var lob = go.AddComponent<LobStrike>();
            SetValues(lob, ("telegraph", 0.8f), ("cooldown", 2.5f), ("damage", 1f), ("radius", 1.5f));
            Set(lob, "telegraphPrefab", ColdMark());
            Set(lob, "blastPrefab", ColdFlame());
            Set(lob, "blastProfile", FxProfile("ColdBlast", null, 0f, 0f, 0.4f, Ring("ColdBlastRing", new Color(0.6f, 0.8f, 1f), 1.6f, 0.3f)));

            var amber = new Color(1f, 0.7f, 0.35f);
            var cold = new Color(0.6f, 0.8f, 1f);
            var ember = Shot("EmberShot", "free_flame_0", 4.5f, new Color(1f, 0.75f, 0.45f), "EmberShot", "sfx_bone_shard", scale: 0.6f,
                trail: amber, wall: FxProfile("EmberWall", null, 0f, 0f, 0f, Puff("EmberSparkFx", "fx_spark_", 3, amber, 0.8f)), light: "#FFB060");
            var slowEmber = Shot("EmberShotSlow", "free_flame_0", 3f, new Color(0.7f, 0.85f, 1f), "EmberShot", "sfx_bone_shard", scale: 0.6f,
                trail: cold, wall: FxProfile("ColdEmberWall", null, 0f, 0f, 0f, Puff("ColdSparkFx", "fx_spark_", 3, cold, 0.8f)));
            var lanternGlows = new System.Collections.Generic.List<SpriteRenderer>();
            foreach (var part in go.GetComponentsInChildren<BreakablePart>(true))
                lanternGlows.Add(Glow(part.gameObject, "LanternGlow", amber, 1.6f, Vector2.zero));
            var lanternVolley = Pattern(go, ember, null, telegraph: 0.5f, cooldown: 1.2f, count: 3, waves: 2, gap: 0.3f, fan: 24f, aim: true);
            Juice(lanternVolley, FxProfile("LanternFlare", "sfx_charge_up", 0.3f, 0f, 0f, null),
                FxProfile("EmberVolleyFire", "sfx_ember_volley", 0.35f, 0f, 0.08f, Puff("EmberPuffFx", "fx_bone_burst_", 4, amber, 1f)),
                null, lanternGlows.ToArray());
            SetArray(lanternVolley, "origins", System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(
                go.GetComponentsInChildren<BreakablePart>(true), b => (Object)b.transform)));
            var flameSpiral = Pattern(go, slowEmber, go.transform.Find("Eyes"), telegraph: 0.6f, cooldown: 1.5f, count: 4, waves: 24, gap: 0.12f, spin: -11f);
            Juice(flameSpiral, FxProfile("VortexChargeUp", "sfx_charge_up", 0.45f, 0f, 0f, null), null,
                FxProfile("VortexOpen", "sfx_shockwave", 0.6f, 0.03f, 0.45f, Ring("ShockwaveCold", cold, 3f, 0.4f)),
                Glow(go, "VortexGlow", cold, 2.4f, Vector2.zero));
            Set(flameSpiral, "floorRune", Rune(go, "VortexRune", new Color(0.6f, 0.8f, 1f, 0.7f)));

            var snuffer = go.AddComponent<LightSnuffer>();
            SetValues(snuffer, ("telegraph", 0.5f), ("cooldown", 0f), ("damage", 0f));

            var brain = go.AddComponent<PemungutBrain>();
            Set(brain, "summonPrefab", pelita);
            Set(brain, "bodyFlipbook", go.GetComponent<SpriteFlipbook>());
            SetSprites(brain, "idleFrames", "pemungut_idle_", 2);
            SetSprites(brain, "swingFrames", "pemungut_swing_", 2);
            Set(brain, "swingProfile", Profile("PemungutSwing", 0f, 0.45f, "sfx_staff_swing", 0f));
            Set(brain, "snuffProfile", Profile("PemungutSnuff", 0f, 0.5f, "sfx_snuff_hiss", 0f));
            Set(brain, "lanternVolley", lanternVolley);
            Set(brain, "flameSpiral", flameSpiral);
            return Save(go, "Pemungut");
        }

        // Nyala bebas dari lentera pecah: cahaya aturan radius 2 = Light2D radius 2 (spec M4c §5.4).
        static GameObject FreeFlame()
        {
            var light = M1Builder.MakePointLight("FreeFlame", null, "#FFB060", 2f);
            var go = light.gameObject;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("free_flame_0");
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = 2;
            Flipbook(go, "free_flame_", 2, 5f);
            return Save(go, "FreeFlame");
        }

        static GameObject ColdMark()
        {
            var go = new GameObject("ColdMark");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("cold_mark_0");
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = TelegraphOrder;
            sr.color = new Color(1f, 1f, 1f, 0.7f);
            return Save(go, "ColdMark");
        }

        static GameObject ColdFlame()
        {
            var go = new GameObject("ColdFlame");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("cold_flame_0");
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = TelegraphOrder;
            Flipbook(go, "cold_flame_", 3, 10f, once: true);
            var audio = go.AddComponent<AudioSource>(); // dentum saat muncul; LobStrike menghancurkannya setelah 1 dtk
            audio.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Runecrypt/Audio/sfx_cold_boom.wav");
            audio.playOnAwake = true;
            audio.volume = 0.5f;
            go.AddComponent<ScaledAudioSource>();
            return Save(go, "ColdFlame");
        }

        // ---------- bagian bersama mini boss ----------
        static EnemyDefinition EnemyDef(string file, string name, float hp, float speed, Enemy juiceFrom)
        {
            var d = M1ActorBuilder.LoadOrCreate<EnemyDefinition>(DataDir + "Enemies/" + file + ".asset", _ => { });
            d.displayName = name;
            d.maxHp = hp; d.moveSpeed = speed; d.contactDamage = 1f; d.contactInterval = 1f;
            d.element = Element.None; d.cost = 0; d.xp = 10; d.ignoresKnockback = true; d.dropOnDeath = null;
            d.hitLit = juiceFrom.Definition.hitLit;
            d.hitDark = juiceFrom.Definition.hitDark;
            d.deathProfile = juiceFrom.Definition.deathProfile;
            EditorUtility.SetDirty(d);
            return d;
        }

        static MiniBossDefinition Data(string file, string name, float[] thresholds)
        {
            if (!AssetDatabase.IsValidFolder(DataDir + "MiniBosses")) AssetDatabase.CreateFolder("Assets/Runecrypt/Data", "MiniBosses");
            var d = M1ActorBuilder.LoadOrCreate<MiniBossDefinition>(DataDir + "MiniBosses/" + file + ".asset", _ => { });
            d.displayName = name;
            d.phaseThresholds = thresholds;
            d.phaseInvulnerable = 1f;
            d.introSeconds = 1.5f;
            EditorUtility.SetDirty(d);
            return d;
        }

        static GameObject Body(string name, string bodyPrefix, int frames, string eyesPrefix, float radius, int eyesFrames = -1)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("Enemies") };
            go.AddComponent<SpriteRenderer>().sprite = S(bodyPrefix + "0");
            Flipbook(go, bodyPrefix, frames, 3f);
            var eyes = new GameObject("Eyes");
            eyes.transform.SetParent(go.transform, false);
            var esr = eyes.AddComponent<SpriteRenderer>();
            esr.sprite = S(eyesPrefix + "0");
            esr.sharedMaterial = Unlit;
            esr.sortingOrder = M1JuiceBuilder.EyesOrder;
            Flipbook(eyes, eyesPrefix, eyesFrames < 0 ? frames : eyesFrames, 3f); // mata ikut naik-turun bersama tubuh
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.mass = 20f; // berat: tidak terdorong musuh kecil
            go.AddComponent<CircleCollider2D>().radius = radius;
            return go;
        }

        static Enemy AddEnemy(GameObject go, EnemyDefinition def, Enemy rulesFrom)
        {
            var burn = M1Builder.MakePointLight("BurnLight", go.transform, "#FF8A3D", 0.75f);
            burn.shadowsEnabled = false;
            M3sSkillBuilder.AddBurnIcon(burn.transform);
            var enemy = go.AddComponent<Enemy>();
            Set(enemy, "definition", def);
            Set(enemy, "lightRules", new SerializedObject(rulesFrom).FindProperty("lightRules").objectReferenceValue);
            Set(enemy, "burnLight", burn.gameObject);
            Set(enemy, "hitFlash", M1JuiceBuilder.AddHitFlash(go));
            M2ContentBuilder.AddEnemyParts(go, enemy);
            return enemy;
        }

        static MiniBoss AddMiniBoss(GameObject go, MiniBossDefinition data, HeartPickup heart)
        {
            var boss = go.AddComponent<MiniBoss>();
            Set(boss, "definition", data);
            Set(boss, "heartPrefab", heart);
            return boss;
        }

        // Proyektil mini boss: unlit supaya terbaca di gelap (ruang expo terang), berhenti di dinding.
        static EnemyShot Shot(string name, string sprite, float speed, Color color, string profile, string sfx, float scale = 1f,
            float spin = 0f, Color? trail = null, FeedbackProfile wall = null, string light = null)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("EnemyShots") };
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(sprite);
            sr.sharedMaterial = Unlit;
            sr.color = color;
            sr.sortingOrder = TelegraphOrder;
            go.AddComponent<Rigidbody2D>().gravityScale = 0f;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.15f / scale;
            var shot = go.AddComponent<EnemyShot>();
            SetValues(shot, ("damage", 1f), ("speed", speed), ("range", 14f));
            var so = new SerializedObject(shot);
            so.FindProperty("element").enumValueIndex = (int)Element.None;
            so.ApplyModifiedPropertiesWithoutUndo();
            Set(shot, "shatterProfile", Profile(profile, 0f, 0.35f, sfx));
            SetValues(shot, ("spinSpeed", spin));
            if (wall != null) Set(shot, "wallProfile", wall);
            if (trail.HasValue)
            {
                var tr = go.AddComponent<TrailRenderer>();
                tr.sharedMaterial = Unlit;
                tr.time = 0.15f;
                tr.startWidth = 0.14f;
                tr.endWidth = 0f;
                tr.minVertexDistance = 0.05f;
                tr.sortingOrder = TelegraphOrder - 1;
                var c = trail.Value;
                tr.startColor = new Color(c.r, c.g, c.b, 0.8f);
                tr.endColor = new Color(c.r, c.g, c.b, 0f);
            }
            if (light != null)
            {
                // Cahaya visual saja (tanpa LightSourceBehaviour): nyala menerangi lantai yang dilewati, aturan cahaya tetap.
                var lg = new GameObject("Glow");
                lg.transform.SetParent(go.transform, false);
                var l2 = lg.AddComponent<Light2D>();
                l2.lightType = Light2D.LightType.Point;
                ColorUtility.TryParseHtmlString(light, out var lc);
                l2.color = lc;
                l2.intensity = 0.9f;
                l2.pointLightOuterRadius = 1.3f;
                l2.pointLightInnerRadius = 0f;
                l2.shadowsEnabled = false;
            }
            return Save(go, name).GetComponent<EnemyShot>();
        }

        // ---------- kemeriahan serangan (spike 3 Des 2026) ----------
        static FeedbackProfile FxProfile(string name, string clip, float volume, float hitStop, float shake, GameObject particle)
        {
            var p = Profile(name, hitStop, volume, clip, shake);
            p.particlePrefab = particle;
            EditorUtility.SetDirty(p);
            return p;
        }

        static void Juice(RadialBurst b, FeedbackProfile charge, FeedbackProfile fire, FeedbackProfile open, params SpriteRenderer[] glows)
        {
            if (charge != null) Set(b, "chargeProfile", charge);
            if (fire != null) Set(b, "fireProfile", fire);
            if (open != null) Set(b, "openProfile", open);
            SetArray(b, "chargeGlows", glows);
        }

        static SpriteRenderer Glow(GameObject parent, string name, Color color, float scale, Vector2 at)
        {
            var sr = LanePart(parent, name, S("fx_glow_0"), color, TelegraphOrder);
            sr.transform.localPosition = at;
            sr.transform.localScale = Vector3.one * scale;
            return sr;
        }

        static SpriteRenderer Rune(GameObject parent, string name, Color color)
        {
            var sr = LanePart(parent, name, S("fx_rune_ring_0"), color, 1); // di lantai, di bawah tubuh
            sr.transform.localScale = Vector3.one * 1.6f;
            return sr;
        }

        static GameObject Puff(string name, string prefix, int count, Color color, float scale)
        {
            var go = new GameObject(name);
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(prefix + "0");
            sr.sharedMaterial = Unlit;
            sr.color = color;
            sr.sortingOrder = TelegraphOrder;
            Flipbook(go, prefix, count, 16f, once: true);
            return Save(go, name);
        }

        static GameObject Ring(string name, Color color, float target, float duration)
        {
            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("fx_shockwave_1");
            sr.sharedMaterial = Unlit;
            sr.color = color;
            sr.sortingOrder = TelegraphOrder;
            var f = go.AddComponent<ExpandFade>();
            SetValues(f, ("duration", duration), ("targetScale", target), ("startScale", 0.3f));
            return Save(go, name);
        }

        // Benturan seruduk: gelombang kejut, kepulan debu, dan puing di lantai yang memudar perlahan.
        static GameObject ImpactFx()
        {
            var go = new GameObject("OssuariumImpactFx");
            var wave = new GameObject("Shockwave");
            wave.transform.SetParent(go.transform, false);
            var wsr = wave.AddComponent<SpriteRenderer>();
            wsr.sprite = S("fx_shockwave_1");
            wsr.sharedMaterial = Unlit;
            wsr.color = new Color(1f, 0.85f, 0.65f);
            wsr.sortingOrder = TelegraphOrder;
            SetValues(wave.AddComponent<ExpandFade>(), ("duration", 0.3f), ("targetScale", 2.2f), ("startScale", 0.4f));
            var dust = new GameObject("Dust");
            dust.transform.SetParent(go.transform, false);
            dust.transform.localScale = Vector3.one * 1.8f;
            var dsr = dust.AddComponent<SpriteRenderer>();
            dsr.sprite = S("fx_dust_0");
            dsr.sharedMaterial = Unlit;
            dsr.color = new Color(0.75f, 0.7f, 0.65f, 0.85f);
            dsr.sortingOrder = TelegraphOrder;
            Flipbook(dust, "fx_dust_", 4, 10f, once: true);
            var debris = new GameObject("Debris");
            debris.transform.SetParent(go.transform, false);
            var bsr = debris.AddComponent<SpriteRenderer>();
            bsr.sprite = S("fx_debris_0");
            bsr.sortingOrder = 1; // di lantai
            SetValues(debris.AddComponent<ExpandFade>(), ("duration", 1.8f), ("targetScale", 1.3f), ("startScale", 1.3f));
            return Save(go, "OssuariumImpactFx");
        }

        static RadialBurst Pattern(GameObject go, EnemyShot shot, Transform shake, float telegraph, float cooldown, int count,
            int waves, float gap, float fan = 360f, float spin = 0f, bool aim = false)
        {
            var b = go.AddComponent<RadialBurst>();
            SetValues(b, ("telegraph", telegraph), ("cooldown", cooldown), ("damage", 1f), ("waveGap", gap), ("fanAngle", fan), ("spin", spin));
            SetInt(b, "count", count);
            SetInt(b, "waves", waves);
            SetBool(b, "aimAtPlayer", aim);
            Set(b, "shotPrefab", shot);
            if (shake != null) Set(b, "shakeVisual", shake);
            return b;
        }

        static GameObject DeathFx(string name, string prefix, int count, float fps)
        {
            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(prefix + "0");
            sr.sortingOrder = 4;
            Flipbook(go, prefix, count, fps, once: true);
            return Save(go, name);
        }

        // Tumpukan abu-tulang Tulang Penjaga yang diperbesar (sisa di lantai).
        static GameObject BigRemains(GameObject source, string name, float scale)
        {
            if (source == null) return null;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(source);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = name;
            go.transform.localScale = Vector3.one * scale;
            return Save(go, name);
        }

        static FeedbackProfile Profile(string name, float hitStop, float volume, string clip, float shake = 0.35f)
        {
            var p = M25CryptBuilder.TakeProfile(name, hitStop, volume, clip);
            p.shakeTrauma = shake; // bawaan: guncangan sedang
            EditorUtility.SetDirty(p);
            return p;
        }

        // ---------- utilitas ----------
        static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png");
        static SpriteRenderer LanePart(GameObject parent, string name, Sprite sprite, Color color, int order)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent.transform, false);
            var sr = part.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = order;
            sr.color = color;
            sr.enabled = false;
            return sr;
        }

        static Material Unlit => AssetDatabase.LoadAssetAtPath<Material>(UnlitMat);

        static void Flipbook(GameObject go, string prefix, int count, float fps, bool once = false)
        {
            var fb = go.AddComponent<SpriteFlipbook>();
            var so = new SerializedObject(fb);
            var arr = so.FindProperty("frames");
            arr.arraySize = count;
            for (int i = 0; i < count; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = S(prefix + i);
            so.FindProperty("fps").floatValue = fps;
            so.FindProperty("playOnce").boolValue = once;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetSprites(Object target, string field, string prefix, int count)
        {
            var so = new SerializedObject(target);
            var arr = so.FindProperty(field);
            arr.arraySize = count;
            for (int i = 0; i < count; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = S(prefix + i);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        const float ControlCooldown = 5f; // stun/buta kena sekali tiap 5 dtk

        static void SetBool(Object target, string field, bool value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetValues(Object target, params (string field, float value)[] values)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in values) so.FindProperty(field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetInt(Object target, string field, int value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).intValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static GameObject Save(GameObject go, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
