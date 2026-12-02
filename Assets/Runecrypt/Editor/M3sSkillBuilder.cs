using System.Collections.Generic;
using System.IO;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.EditorTools
{
    // M3s Skill Senjata (Docs/plans/2026-11-26-m3s-skill-senjata.md): aset skill, prefab efek, anak panah,
    // dan pickup. Sprite dari codeart2d (Art/Skills). Angka spec §5.3 diset ulang setiap build.
    public static class M3sSkillBuilder
    {
        const string Art = "Assets/Runecrypt/Art/Skills/";
        const string DataDir = "Assets/Runecrypt/Data/Skills/";
        const string PrefabDir = "Assets/Runecrypt/Prefabs/";
        const string FeedbackDir = "Assets/Runecrypt/Data/Feedback/";
        const string UnlitMat = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        const int EffectOrder = 4; // efek pemain <= 5, mata musuh 10 (spec M2.6 §5.4)

        public class Assets
        {
            public List<SkillDefinition> skills;
            public SkillPickup pickup;
        }

        // M3s2: Bara bersama (spec Efek Skill §5.3), dipakai panah Busur dan kawah Bintang Runtuh.
        public static EmberPatch EmberPatchPrefab { get; private set; }

        public static Assets Build()
        {
            Directory.CreateDirectory(DataDir);
            EmberPatchPrefab = BuildEmberPatch();
            HitSparksPrefab = BuildHitSparks();
            var shot = Profile("Shot");
            var arrow = BuildArrow();
            var skills = new List<SkillDefinition>
            {
                Def("SabitBara", "Sabit Bara", "Tebasan setengah lingkaran: 7 damage dan menghancurkan serpih es.",
                    Rarity.Common, 4f, "skill_scythe", BuildScythe(Sound(Feedback("ScytheCast", 0f, 0f), "sfx_scythe", "sfx_scythe_2", "sfx_scythe_3"))),
                Def("BusurArang", "Busur Arang", "Tahan untuk mengisi, lepas untuk anak panah yang menembus semua musuh (4-12 damage).",
                    Rarity.Rare, 5f, "skill_bow", BuildBow(arrow, shot)),
                Def("BintangRuntuh", "Bintang Runtuh", "Tandai titik bidik; meteor jatuh 0,75 dtk kemudian: 14 damage dalam 2 tile, lalu Bara menerangi kawahnya.",
                    Rarity.Rare, 7f, "skill_star", BuildStar()),
                Def("CakramBara", "Cakram Bara", "Lempar cakram api yang kembali ke tangan: 4 damage saat pergi dan 4 lagi saat kembali.",
                    Rarity.Common, 3f, "skill_disc", BuildDisc()),
                Def("NagaTimur", "Naga Timur", "Panggil naga api yang memburu musuh terang (atau terdekat) selama 3 dtk: 3 damage tiap gigitan.",
                    Rarity.Epic, 10f, "skill_dragon", BuildDragon()),
            };
            var a = new Assets { skills = skills, pickup = BuildPickup(Profile("EmberPickup")) };
            AssetDatabase.SaveAssets();
            return a;
        }

        static FeedbackProfile Profile(string name) => AssetDatabase.LoadAssetAtPath<FeedbackProfile>(FeedbackDir + name + ".asset");

        static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png");

        static Material Unlit => AssetDatabase.LoadAssetAtPath<Material>(UnlitMat);

        static SkillDefinition Def(string file, string name, string desc, Rarity rarity, float cooldown, string icon, GameObject effect)
        {
            var d = M1ActorBuilder.LoadOrCreate<SkillDefinition>(DataDir + file + ".asset", _ => { });
            d.displayName = name;
            d.description = desc;
            d.rarity = rarity;
            d.cooldown = cooldown;
            d.icon = S(icon + "_0");
            d.effectPrefab = effect;
            EditorUtility.SetDirty(d);
            return d;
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

        static SpriteRenderer Sprite(GameObject go, string sprite, int order = EffectOrder)
        {
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(sprite);
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = order;
            return sr;
        }

        static void Flipbook(GameObject go, string prefix, int count, float fps, bool once)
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

        // Sabit Bara (M3s2): sapuan berlapis 5 frame (0,13 dtk, radius 28 px ~ 1,8 tile), kilatan, percikan searah
        // sapuan; sayatan X di tiap sasaran; hit-stop terpanjang skill jarak dekat (0,07).
        static GameObject BuildScythe(FeedbackProfile profile)
        {
            var go = new GameObject("Skill_SabitBara");
            var sweep = Child(go, "Sweep");
            var sr = Sprite(sweep, "scythe_sweep_0", EffectOrder);
            Flipbook(sweep, "scythe_sweep_", 5, 5f / 0.13f, once: true);
            M1JuiceBuilder.AddFlare(sweep.transform, "#FFB060", 2f, 1.6f, 0.12f);
            var sparks = AddBurst(Child(sweep, "Sparks"), 16, 4f, 8f, 0.15f, 0.25f, 0.08f, "#FFF3B0", "#FF9A3C", 0f, EffectOrder, 1.6f);
            var shape = sparks.shape;
            shape.arc = 200f;
            shape.rotation = new Vector3(0f, 0f, -100f);
            shape.radiusThickness = 0f;
            sweep.SetActive(false);
            var scythe = go.AddComponent<EmberScythe>();
            Set(scythe, "castProfile", profile);
            Set(scythe, "hitProfile", HitFeedback("ScytheHit", 0.07f, 0.35f));
            Set(scythe, "sweep", sr);
            Set(scythe, "slashPrefab", BuildSlash());
            return Save(go, "Skill_SabitBara");
        }

        // Kobaran (M3s2, spec Efek Skill §5.5): sprite 96 px dengan cincin di radius 40 px = 2,5 tile (skala 1).
        public static void DressBlaze(GameObject go)
        {
            var tongues = Child(go, "Tongues");
            Sprite(tongues, "blaze_tongues_0", EffectOrder);
            Flipbook(tongues, "blaze_tongues_", 3, 24f, once: false);
            Fade(tongues, 0.35f, 0.25f, 1f);
            var shock = Child(go, "Shock");
            Sprite(shock, "blaze_shock_0", EffectOrder);
            Fade(shock, 0.22f, 0.15f, 1.05f);
            var scorch = Child(go, "Scorch");
            Sprite(scorch, "blaze_scorch_0", RemnantOrder);
            Fade(scorch, 1.6f, 1f, 1f);
            foreach (var ps in new[] {
                AddBurst(Child(scorch, "Embers"), 24, 0.05f, 0.2f, 0.8f, 1.4f, 0.07f, "#FFD060", "#FF7A2A", 0f, RemnantOrder, 2.5f),
                AddBurst(Child(scorch, "Smoke"), 18, 0.3f, 0.7f, 0.7f, 0.9f, 0.45f, "#4A4048", "#2A2428", -0.1f, RemnantOrder, 2.5f) })
            {
                var shape = ps.shape;
                shape.radiusThickness = 0f; // dari tepi cincin
            }
        }

        static void Fade(GameObject go, float duration, float startScale, float targetScale)
        {
            var fade = go.AddComponent<ExpandFade>();
            var so = new SerializedObject(fade);
            so.FindProperty("duration").floatValue = duration;
            so.FindProperty("startScale").floatValue = startScale;
            so.FindProperty("targetScale").floatValue = targetScale;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            var arr = so.FindProperty(field);
            arr.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Naga Timur (M3s2, spec Efek Skill §5.4): kepala bertanduk, 14 ruas, 4 kaki, ekor berjumbai, kumis, surai.
        static GameObject BuildDragon()
        {
            var go = new GameObject("Skill_NagaTimur");
            var rune = Child(go, "Rune");
            rune.transform.localScale = Vector3.one * 0.45f;
            Sprite(rune, "star_mark_0", 2);
            Flipbook(rune, "star_mark_", 4, 4f / 0.25f, once: true);
            rune.SetActive(false);

            var head = Child(go, "Head");
            Sprite(head, "dragon_head_0", 5);
            Flipbook(head, "dragon_head_", 2, 6f, once: false);
            VisualLight(head.transform, "Light", "#FFB060", 1.6f, 0.8f);
            var mane = AddBurst(Child(head, "Mane"), 0, 0.6f, 1.4f, 0.2f, 0.3f, 0.08f, "#FFF3B0", "#FF5A1F", -0.3f, EffectOrder, 0.12f);
            mane.transform.localPosition = new Vector3(-0.2f, 0.12f, 0f);
            var mm = mane.main;
            mm.loop = true;
            var me = mane.emission;
            me.SetBursts(new ParticleSystem.Burst[0]);
            me.rateOverTime = 30f;

            var segs = new SpriteRenderer[14];
            for (int i = 0; i < segs.Length; i++)
                segs[i] = Sprite(Child(go, "Seg" + i), "dragon_seg_" + (i < 4 ? 0 : i < 8 ? 1 : i < 11 ? 2 : 3), EffectOrder);
            var legs = new Transform[4];
            for (int i = 0; i < legs.Length; i++)
            {
                var leg = Child(go, "Leg" + i);
                Sprite(leg, "dragon_leg_0", 3);
                Flipbook(leg, "dragon_leg_", 2, 8f, once: false);
                legs[i] = leg.transform;
            }
            var tail = Child(go, "Tail");
            Sprite(tail, "dragon_tail_0", EffectOrder);
            Flipbook(tail, "dragon_tail_", 3, 10f, once: false);
            var whiskers = new LineRenderer[2];
            for (int i = 0; i < 2; i++)
            {
                var lr = Child(go, "Whisker" + i).AddComponent<LineRenderer>();
                lr.positionCount = 5;
                lr.useWorldSpace = true;
                lr.widthMultiplier = 1f / 16f;
                lr.sharedMaterial = Unlit;
                lr.startColor = lr.endColor = M1Builder.Hex("#FFE7A0");
                lr.sortingOrder = 5;
                whiskers[i] = lr;
            }
            var mark = Child(go, "Target");
            Sprite(mark, "target_mark_0", 5);
            Flipbook(mark, "target_mark_", 2, 8f, once: false);
            mark.SetActive(false);

            var dragon = go.AddComponent<EmberDragon>();
            Set(dragon, "head", head.transform);
            Set(dragon, "tail", tail.transform);
            Set(dragon, "rune", rune);
            Set(dragon, "targetMark", mark);
            Set(dragon, "segmentBurst", HitSparksPrefab);
            SetArray(dragon, "segments", segs);
            SetArray(dragon, "legs", legs);
            SetArray(dragon, "whiskers", whiskers);
            Set(dragon, "summonProfile", Sound(Feedback("DragonSummon", 0f, 0.15f), "sfx_dragon_summon"));
            Set(dragon, "biteProfile", Sound(HitFeedback("DragonBite", 0.035f, 0.14f), "sfx_dragon_bite", "sfx_dragon_bite_2", "sfx_dragon_bite_3"));
            var end = Feedback("DragonEnd", 0f, 0.2f);
            end.particlePrefab = HitSparksPrefab;
            EditorUtility.SetDirty(end);
            Set(dragon, "endProfile", end);
            return Save(go, "Skill_NagaTimur");
        }

        static GameObject BuildSlash()
        {
            var go = new GameObject("SlashX");
            Sprite(go, "slash_x_0", EffectOrder);
            Flipbook(go, "slash_x_", 3, 16f, once: true);
            return Save(go, "SlashX");
        }

        // Serpih es yang ditangkis (M3s2): kilat silang kebiruan + 10 kepingan es yang jatuh. Dipanggil M3aContentBuilder.
        public static GameObject BuildIceTink()
        {
            var go = new GameObject("IceTink");
            Sprite(go, "ice_tink_0", EffectOrder);
            Flipbook(go, "ice_tink_", 2, 10f, once: true);
            AddBurst(Child(go, "Shards"), 10, 1.5f, 4f, 0.4f, 0.55f, 0.09f, "#D6F2FF", "#5A9FC0", 1.6f, RemnantOrder);
            VisualLight(go.transform, "Light", "#AAE1FF", 1.6f, 1.2f).gameObject.AddComponent<FlareFade>();
            return Save(go, "IceTink");
        }

        public static FeedbackProfile IceTinkProfile()
        {
            var p = Sound(Feedback("IceTink", 0.03f, 0.05f), "sfx_ice_tink");
            p.pitchJitter = 0f; // "tink" selalu sama supaya terbaca (laporan SFX)
            return p;
        }

        // Anak panah Busur Arang: Fireball (memadamkan cahayanya sendiri sebelum kena) dengan cahaya 1,5.
        static Fireball BuildArrow()
        {
            var go = new GameObject("CharcoalArrow") { layer = LayerMask.NameToLayer("Projectiles") };
            Sprite(go, "charcoal_arrow_0", 3);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;
            var fb = go.AddComponent<Fireball>();
            M1Builder.MakePointLight("Light", go.transform, "#FFCC66", 1.5f);
            M1JuiceBuilder.AddTrail(go);
            Set(fb, "wallImpact", BuildArrowStuck()); // M3s2: menancap di dinding dan menjadi Bara
            return Save(go, "CharcoalArrow").GetComponent<Fireball>();
        }

        // M3s2: panah tertancap = Bara (EmberPatch, mulai sendiri 2 dtk) + sprite panah, percikan pantul, dan debu.
        static GameObject BuildArrowStuck()
        {
            var go = new GameObject("ArrowStuck");
            var arrow = Child(go, "Arrow");
            arrow.transform.localPosition = new Vector3(-0.25f, 0f, 0f);
            Sprite(arrow, "arrow_stuck_0", RemnantOrder);
            var sr = Sprite(Child(go, "Ember"), "ember_patch_0", RemnantOrder);
            Flipbook(sr.gameObject, "ember_patch_", 2, 6f, once: false);
            var rule = M1Builder.MakePointLight("Light", go.transform, "#FF9A3C", 1.5f);
            rule.shadowsEnabled = false;
            AddEmberDrift(Child(go, "Drift"), 6f, 0.6f, RemnantOrder);
            var bounce = Child(go, "Bounce");
            bounce.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
            var ps = AddBurst(bounce, 11, 1.5f, 4f, 0.25f, 0.35f, 0.07f, "#FFF3B0", "#FF9A3C", 1.5f, EffectOrder);
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 45f;
            AddBurst(Child(go, "Dust"), 6, 0.4f, 1.2f, 0.5f, 0.7f, 0.25f, "#4A4048", "#2A2428", -0.05f, RemnantOrder);
            var patch = go.AddComponent<EmberPatch>();
            Set(patch, "lightSource", rule.GetComponent<LightSourceBehaviour>());
            Set(patch, "light2D", rule);
            Set(patch, "sprite", sr);
            var so = new SerializedObject(patch);
            so.FindProperty("autoLife").floatValue = 2f;
            so.ApplyModifiedPropertiesWithoutUndo();
            return Save(go, "ArrowStuck");
        }

        // M3s2: busur bara mengikuti bidikan, bara tersedot, 3 titik muatan di atas kepala, kilat saat penuh.
        static GameObject BuildBow(Fireball arrow, FeedbackProfile shot)
        {
            var go = new GameObject("Skill_BusurArang");
            var arm = Child(go, "Bow");
            var spriteGo = Child(arm, "Sprite");
            spriteGo.transform.localPosition = new Vector3(0.45f, 0f, 0f);
            var bowSr = Sprite(spriteGo, "ember_bow_0", EffectOrder);
            VisualLight(spriteGo.transform, "Glow", "#FFB060", 1.2f, 0.7f);
            var suck = AddBurst(Child(spriteGo, "Suck"), 0, -2.2f, -1.6f, 0.18f, 0.24f, 0.06f, "#FFB060", "#FF7A2A", 0f, EffectOrder, 0.55f);
            var main = suck.main;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var em = suck.emission;
            em.SetBursts(new ParticleSystem.Burst[0]);
            em.rateOverTime = 28f;
            var full = Child(spriteGo, "FullFlash");
            M1JuiceBuilder.AddFlare(full.transform, "#FFF3B0", 2.2f, 2f, 0.12f);
            AddBurst(full, 14, 3f, 6f, 0.12f, 0.2f, 0.08f, "#FFFFFF", "#FFD060", 0f, EffectOrder);
            full.SetActive(false);
            var pips = Child(go, "Pips");
            pips.transform.localPosition = new Vector3(0f, 1.25f, 0f);
            var pipSr = Sprite(pips, "charge_pips_0", 5);

            var bow = go.AddComponent<CharcoalBow>();
            Set(bow, "arrowPrefab", arrow);
            var release = Feedback("BowRelease", 0f, 0.3f);
            release.particlePrefab = HitSparksPrefab;
            Sound(release, "sfx_bow_release");
            Set(bow, "releaseProfile", release);
            var fullSound = Sound(Feedback("BowFull", 0f, 0.12f), "sfx_bow_full");
            fullSound.pitchJitter = 0f; // ting muatan penuh tidak pernah berubah
            Set(bow, "fullProfile", fullSound);
            Set(bow, "drawProfile", Sound(Feedback("BowDraw", 0f, 0f), "sfx_bow_draw"));
            Set(bow, "bow", arm.transform);
            Set(bow, "bowSprite", bowSr);
            Set(bow, "pips", pipSr);
            Set(bow, "fullFlash", full);
            SetSprites(bow, "bowStages", "ember_bow_", 3);
            SetSprites(bow, "pipFrames", "charge_pips_", 5);
            return Save(go, "Skill_BusurArang");
        }

        static void SetSprites(Object target, string field, string prefix, int count)
        {
            var so = new SerializedObject(target);
            var arr = so.FindProperty(field);
            arr.arraySize = count;
            for (int i = 0; i < count; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = S(prefix + i);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- M3s2: bagian bersama ----------
        const int RemnantOrder = 1; // sisa di lantai (spec Efek Skill §5.2)

        static GameObject Child(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            return go;
        }

        // M3s2 (spec Efek Skill §5.6): bunyi khas dari ArtSource/scripts/make_sfx_skills.py; beberapa klip = varian acak.
        public static FeedbackProfile Sound(FeedbackProfile p, params string[] clips)
        {
            p.clips = System.Array.ConvertAll(clips, c => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Runecrypt/Audio/" + c + ".wav"));
            EditorUtility.SetDirty(p);
            return p;
        }

        static FeedbackProfile Feedback(string name, float hitStop, float shake)
        {
            var p = M1ActorBuilder.LoadOrCreate<FeedbackProfile>(FeedbackDir + name + ".asset", _ => { });
            p.hitStop = hitStop;
            p.shakeTrauma = shake;
            EditorUtility.SetDirty(p);
            return p;
        }

        // Semburan partikel sekali pakai berbentuk kotak pixel (material unlit tanpa tekstur).
        // Umur > 0,4 dtk berarti sisa, jadi wajib order <= 1 (spec §5.2).
        internal static ParticleSystem AddBurst(GameObject go, int count, float minSpeed, float maxSpeed, float minLife, float maxLife,
            float size, string hexA, string hexB, float gravity, int order, float radius = 0.1f)
        {
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(minLife, maxLife);
            main.startSpeed = new ParticleSystem.MinMaxCurve(minSpeed, maxSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.startColor = new ParticleSystem.MinMaxGradient(M1Builder.Hex(hexA), M1Builder.Hex(hexB));
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = radius;
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Unlit;
            r.sortingOrder = order;
            return ps;
        }

        // Percikan kena bersama (spec §5.1): garis percikan singkat + bara yang jatuh (sisa, order 1).
        public static GameObject HitSparksPrefab { get; private set; }

        static GameObject BuildHitSparks()
        {
            var go = new GameObject("SkillHitSparks");
            AddBurst(go, 10, 4f, 9f, 0.12f, 0.25f, 0.1f, "#FFFFFF", "#FFB060", 0f, EffectOrder);
            AddBurst(Child(go, "Embers"), 4, 1f, 2.5f, 0.4f, 0.55f, 0.07f, "#FFB060", "#C03A18", 1.2f, RemnantOrder);
            return Save(go, "SkillHitSparks");
        }

        static FeedbackProfile HitFeedback(string name, float hitStop, float shake)
        {
            var p = Feedback(name, hitStop, shake);
            p.particlePrefab = HitSparksPrefab;
            EditorUtility.SetDirty(p);
            return p;
        }

        // Cakram Bara: cakram berputar, percikan dari ujung pisau, jejak bara, cahaya visual.
        static GameObject BuildDisc()
        {
            var go = new GameObject("Skill_CakramBara");
            var vis = Child(go, "Visual");
            Sprite(vis, "cinder_disc_0", EffectOrder);
            Flipbook(vis, "cinder_disc_", 4, 24f, once: false);
            var sparks = AddBurst(Child(go, "Sparks"), 0, 2f, 3.5f, 0.1f, 0.16f, 0.07f, "#FFF3B0", "#FF9A3C", 0f, EffectOrder, 0.35f);
            var main = sparks.main;
            main.loop = true;
            var emission = sparks.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            emission.rateOverTime = 45f;
            var shape = sparks.shape;
            shape.radiusThickness = 0f; // dari tepi lingkaran (ujung pisau)
            M1JuiceBuilder.AddTrail(go);
            VisualLight(go.transform, "Light", "#FFB060", 1.6f, 0.9f);
            var brk = Child(go, "Break");
            AddBurst(brk, 10, 1f, 3f, 0.3f, 0.4f, 0.08f, "#FFB060", "#C03A18", 0.5f, EffectOrder);
            brk.SetActive(false);
            var disc = go.AddComponent<CinderDisc>();
            Set(disc, "visual", vis.transform);
            Set(disc, "breakFx", brk);
            Set(disc, "throwProfile", Sound(Feedback("DiscThrow", 0f, 0.08f), "sfx_disc_throw"));
            Set(disc, "hitProfile", HitFeedback("DiscHit", 0.035f, 0.14f));
            Set(disc, "catchProfile", Sound(Feedback("DiscCatch", 0f, 0.1f), "sfx_disc_catch"));
            return Save(go, "Skill_CakramBara");
        }

        // Bintang Runtuh: tanda, bayangan, meteor, hantaman (flare, percikan, batu, debu, gelombang kejut), kawah.
        static GameObject BuildStar()
        {
            var go = new GameObject("Skill_BintangRuntuh");
            var mark = Child(go, "Mark");
            Sprite(mark, "star_mark_0", EffectOrder);
            Flipbook(mark, "star_mark_", 4, 4f / 0.6f, once: true);
            var shadow = Child(go, "Shadow");
            Sprite(shadow, "star_shadow_0", RemnantOrder).color = new Color(1f, 1f, 1f, 0.5f);
            var meteor = Child(go, "Meteor");
            Sprite(meteor, "meteor_0", EffectOrder);
            Flipbook(meteor, "meteor_", 2, 12f, once: false);
            M1JuiceBuilder.AddTrail(meteor);
            VisualLight(meteor.transform, "Light", "#FFB060", 2.5f, 1.2f);

            var impact = Child(go, "Impact");
            M1JuiceBuilder.AddFlare(impact.transform, "#FFE8C8", 6f, 2.5f, 0.18f);
            AddBurst(Child(impact, "Sparks"), 34, 6f, 12f, 0.2f, 0.35f, 0.12f, "#FFF3B0", "#FF9A3C", 0f, EffectOrder);
            AddBurst(Child(impact, "Debris"), 16, 2f, 5f, 0.5f, 0.7f, 0.12f, "#7A7080", "#3A3442", 1.5f, RemnantOrder, 0.25f);
            AddBurst(Child(impact, "Embers"), 14, 1.5f, 4f, 0.5f, 0.7f, 0.08f, "#FFB060", "#C03A18", 0.8f, RemnantOrder, 0.3f);
            AddBurst(Child(impact, "Dust"), 18, 1.5f, 3f, 0.6f, 0.9f, 0.4f, "#4A4048", "#2A2428", -0.1f, RemnantOrder, 0.5f);
            var shock = Child(impact, "Shock");
            Sprite(shock, "star_shock_0", EffectOrder);
            var fade = shock.AddComponent<ExpandFade>();
            var so = new SerializedObject(fade);
            so.FindProperty("duration").floatValue = 0.22f;
            so.FindProperty("targetScale").floatValue = 1.15f; // sprite 72 px = 4,5 unit -> diameter ~5,2
            so.ApplyModifiedPropertiesWithoutUndo();
            impact.SetActive(false);

            var crater = Child(go, "Crater");
            var craterSr = Sprite(crater, "crater_0", RemnantOrder);
            AddEmberDrift(Child(crater, "Molten"), 8f, 0.5f, RemnantOrder);
            crater.SetActive(false);

            var star = go.AddComponent<FallingStar>();
            Set(star, "impactProfile", Sound(Feedback("StarImpact", 0.08f, 0.6f), "sfx_star_impact"));
            Set(star, "markProfile", Sound(Feedback("StarFall", 0f, 0f), "sfx_star_fall"));
            Set(star, "emberPatchPrefab", EmberPatchPrefab);
            Set(star, "mark", mark);
            Set(star, "shadow", shadow);
            Set(star, "meteor", meteor);
            Set(star, "impact", impact);
            Set(star, "crater", craterSr);
            Set(star, "craterCooled", S("crater_1"));
            return Save(go, "Skill_BintangRuntuh");
        }

        static Light2D VisualLight(Transform parent, string name, string hex, float radius, float intensity = 1f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = M1Builder.Hex(hex);
            l.intensity = intensity;
            l.pointLightInnerRadius = 0f;
            l.pointLightOuterRadius = radius;
            l.shadowsEnabled = false;
            return l;
        }

        // Bara kecil yang terus naik (partikel sisa, order 1).
        internal static ParticleSystem AddEmberDrift(GameObject go, float rate, float life, int order)
        {
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 1f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.1f);
            main.startColor = new ParticleSystem.MinMaxGradient(M1Builder.Hex("#FF7A2A"), M1Builder.Hex("#FFE7A0"));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = rate;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 15f;
            shape.radius = 0.12f;
            shape.rotation = new Vector3(-90f, 0f, 0f); // naik ke +Y
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Unlit;
            r.sortingOrder = order;
            return ps;
        }

        static EmberPatch BuildEmberPatch()
        {
            var go = new GameObject("EmberPatch");
            var sr = Sprite(go, "ember_patch_0", RemnantOrder);
            Flipbook(go, "ember_patch_", 2, 6f, once: false);
            var rule = M1Builder.MakePointLight("Light", go.transform, "#FF9A3C", 1.5f);
            rule.shadowsEnabled = false;
            var drift = new GameObject("Drift");
            drift.transform.SetParent(go.transform, false);
            AddEmberDrift(drift, 6f, 0.6f, RemnantOrder);
            var patch = go.AddComponent<EmberPatch>();
            Set(patch, "lightSource", rule.GetComponent<LightSourceBehaviour>());
            Set(patch, "light2D", rule);
            Set(patch, "sprite", sr);
            return Save(go, "EmberPatch").GetComponent<EmberPatch>();
        }

        // Ikon api kecil di atas kepala musuh; anak BurnLight sehingga menyala bersamanya (spec Efek Skill §5.1).
        public static void AddBurnIcon(Transform burnLight)
        {
            var icon = new GameObject("BurnIcon");
            icon.transform.SetParent(burnLight, false);
            icon.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            Sprite(icon, "burn_icon_0", 8); // di bawah serpih es (9) dan mata musuh (10)
            Flipbook(icon, "burn_icon_", 3, 10f, once: false);
        }

        // Titik tangan menyala (spec Efek Skill §5.3): anak Body, tersembunyi sampai dipakai skill.
        public static void WirePose(PlayerPose pose, Transform body)
        {
            var hand = new GameObject("Hand");
            hand.transform.SetParent(body, false);
            var sr = Sprite(hand, "hand_glow_0", 3);
            var light = VisualLight(hand.transform, "HandLight", "#FFB060", 0.6f);
            hand.SetActive(false);
            Set(pose, "body", body);
            Set(pose, "hand", sr);
            Set(pose, "handLight", light);
        }

        static SkillPickup BuildPickup(FeedbackProfile profile)
        {
            var go = new GameObject("SkillPickup");
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;
            var glow = new GameObject("Glow");
            glow.transform.SetParent(go.transform, false);
            var glowSr = Sprite(glow, "pickup_glow_0", 1);
            var icon = new GameObject("Icon");
            icon.transform.SetParent(go.transform, false);
            var iconSr = Sprite(icon, "skill_disc_0", 2);
            // Spec Pickup §5.6: sprite di lantai ±60%; cahaya titik tetap supaya terbaca di gelap.
            glow.transform.localScale = icon.transform.localScale = Vector3.one * 0.6f;
            var pickup = go.AddComponent<SkillPickup>();
            Set(pickup, "icon", iconSr);
            Set(pickup, "glow", glowSr);
            Set(pickup, "pickupProfile", profile);
            Set(pickup, "takeProfile", M25CryptBuilder.TakeProfile("SkillTake", 0.06f, 0.9f, "sfx_skill_equip"));
            M1Builder.MakePointLight("Light", go.transform, "#FFCC66", 1f).shadowsEnabled = false;
            return Save(go, "SkillPickup").GetComponent<SkillPickup>();
        }
    }
}
