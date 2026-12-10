using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.EditorTools
{
    // M3b (Docs/plans/2026-12-01-m3b-sisi-petir.md Task 9): Ledakan Cahaya, Tiang Petir, Jubah Guntur, Mimik,
    // peti tidur sementara, dan kilat ruangan. Sprite dari codeart2d (ArtSource/codeart/, export_codeart.py).
    public static class M3bContentBuilder
    {
        const string Art = "Assets/Runecrypt/Art/Enemies/";
        const string DataDir = "Assets/Runecrypt/Data/";
        const string PrefabDir = "Assets/Runecrypt/Prefabs/";
        const string UnlitMat = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        const int TelegraphOrder = 9; // di atas efek pemain (<= 5), di bawah mata musuh (10); spec M2.6 §5.4
        const int EffectOrder = 5;

        public class Assets
        {
            public GameObject jubah, mimic, sleeper, pillar;
        }

        public static Assets Build(M1JuiceBuilder.Assets juice, LightRules rules, M2ContentBuilder.Assets m2)
        {
            var burstDef = BuildLightBurst();

            // Angka GDD §6.1; sisanya keputusan Claude, disetel saat playtest. Diset ulang setiap build.
            var jubahDef = M1ActorBuilder.LoadOrCreate<EnemyDefinition>(DataDir + "Enemies/JubahGuntur.asset", _ => { });
            jubahDef.displayName = "Thunder Shroud";
            jubahDef.maxHp = 16f; jubahDef.moveSpeed = 1.5f; jubahDef.contactDamage = 1f; jubahDef.contactInterval = 1f;
            jubahDef.element = Element.Lightning; jubahDef.cost = 2; jubahDef.xp = 2; jubahDef.chargeCooldown = 4f;
            jubahDef.dropOnDeath = null;
            jubahDef.deathEffect = BuildDeathFx("DeathJubah", "jubah_death_", 3);
            Common(jubahDef, juice, null);

            var mimicDef = M1ActorBuilder.LoadOrCreate<EnemyDefinition>(DataDir + "Enemies/Mimik.asset", _ => { });
            mimicDef.displayName = "Mimic";
            mimicDef.maxHp = 36f; mimicDef.moveSpeed = 1f; mimicDef.contactDamage = 1f; mimicDef.contactInterval = 0.8f;
            mimicDef.element = Element.None; mimicDef.cost = 3; mimicDef.xp = 3; // tidak masuk gelombang; biaya hanya untuk kelengkapan data
            mimicDef.dropOnDeath = BuildChestReward(m2);
            mimicDef.deathEffect = BuildDeathFx("DeathMimik", "mimik_death_", 3);
            Common(mimicDef, juice, BuildBloodRemains());

            var mimic = BuildMimic(mimicDef, rules);
            return new Assets
            {
                jubah = BuildJubah(jubahDef, rules, burstDef),
                mimic = mimic,
                sleeper = BuildSleeper(mimic),
                pillar = BuildPillar(burstDef),
            };
        }

        // Satu per scene: memegang Global Light 2D untuk kilat Ledakan Cahaya (RoomFlash).
        public static void BuildRoomFlash()
        {
            var global = GameObject.Find("Global Light 2D");
            var go = new GameObject("RoomFlash");
            var flash = go.AddComponent<RoomFlash>();
            if (global != null) Set(flash, "globalLight", global.GetComponent<Light2D>());
        }

        static void Common(EnemyDefinition d, M1JuiceBuilder.Assets juice, GameObject remains)
        {
            d.hitLit = juice.hitLit;
            d.hitDark = juice.hitDark;
            d.deathProfile = juice.deathTulang;
            d.remains = remains;
            EditorUtility.SetDirty(d);
        }

        static ReactionDefinition BuildLightBurst()
        {
            var go = new GameObject("LightBurst");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("light_burst_0");
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = EffectOrder;
            Flipbook(go, "light_burst_", 4, 10f, once: true); // cincin mulai dari frame pertama
            // Sprite 32 px = 2 unit; skala 3 = diameter 6 unit = radius 3 tile. LightBurst mengalikannya dengan relic.
            go.transform.localScale = new Vector3(3f, 3f, 1f);
            go.AddComponent<LightBurst>();
            var prefab = Save(go, "LightBurst");

            var def = M1ActorBuilder.LoadOrCreate<ReactionDefinition>(DataDir + "Reactions/LedakanCahaya.asset", _ => { });
            def.displayName = "Light Burst";
            def.elementA = Element.Fire; def.elementB = Element.Lightning;
            def.radius = 3f; def.damagePerTick = 10f; def.stunDuration = 0.5f; def.roomFlashDuration = 1.5f;
            def.duration = 0f; def.tickInterval = 0f; def.blindDuration = 0f;
            def.effectPrefab = prefab;
            def.spawnProfile = AssetDatabase.LoadAssetAtPath<FeedbackProfile>(DataDir + "Feedback/BlazeBurst.asset");
            EditorUtility.SetDirty(def);
            return def;
        }

        static GameObject BuildJubah(EnemyDefinition def, LightRules rules, ReactionDefinition burst)
        {
            var go = EnemyBody("JubahGuntur", "jubah_guntur_", "jubah_eyes_0");
            var boltGo = new GameObject("Bolt");
            boltGo.transform.SetParent(go.transform, false);
            var bolt = boltGo.AddComponent<LightningBolt>();
            var telegraph = Line(boltGo.transform, "BoltTelegraph", "bolt_telegraph_0", new Color(1f, 1f, 1f, 0.55f));
            var strike = Line(boltGo.transform, "BoltStrike", "bolt_0", Color.white);
            Set(bolt, "telegraphLine", telegraph);
            Set(bolt, "boltLine", strike);
            var brain = go.AddComponent<BlinkBrain>();
            Set(brain, "bolt", bolt);
            AddEnemy(go, def, rules, burst);
            return Save(go, "JubahGuntur");
        }

        static SpriteRenderer Line(Transform parent, string name, string sprite, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(sprite);
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = TelegraphOrder;
            sr.color = color;
            sr.enabled = false;
            return sr;
        }

        static GameObject BuildMimic(EnemyDefinition def, LightRules rules)
        {
            var go = EnemyBody("Mimik", "mimik_", "mimik_eyes_0");
            Flipbook(go.transform.Find("Eyes").gameObject, "mimik_eyes_", 4, 6f); // mata ikut naik-turun bersama tutup
            var markerGo = new GameObject("HopMarker");
            markerGo.transform.SetParent(go.transform, false);
            var marker = markerGo.AddComponent<SpriteRenderer>();
            marker.sprite = S("hop_marker_0");
            marker.sharedMaterial = Unlit;
            marker.sortingOrder = TelegraphOrder;
            marker.enabled = false;
            var brain = go.AddComponent<HopBrain>();
            Set(brain, "marker", marker);
            AddEnemy(go, def, rules, null);
            return Save(go, "Mimik");
        }

        // shortcut: peti tidur sementara sampai peti boss M5 (GDD §6.4).
        static GameObject BuildSleeper(GameObject mimic)
        {
            var go = new GameObject("MimicSleeper") { layer = LayerMask.NameToLayer("Props") };
            go.AddComponent<SpriteRenderer>().sprite = S("mimik_sleep_0");
            Flipbook(go, "mimik_sleep_", 3, 2.5f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(0.8f, 0.6f);
            var sleeper = go.AddComponent<MimicSleeper>();
            Set(sleeper, "mimicPrefab", mimic.GetComponent<Enemy>());
            return Save(go, "MimicSleeper");
        }

        static GameObject BuildChestReward(M2ContentBuilder.Assets m2)
        {
            var go = new GameObject("ChestReward");
            var reward = go.AddComponent<ChestReward>();
            var so = new SerializedObject(reward);
            var pool = so.FindProperty("relicPool");
            pool.arraySize = m2.relics.Count;
            for (int i = 0; i < m2.relics.Count; i++) pool.GetArrayElementAtIndex(i).objectReferenceValue = m2.relics[i];
            so.FindProperty("pickupPrefab").objectReferenceValue = m2.pickup;
            so.ApplyModifiedPropertiesWithoutUndo();
            return Save(go, "ChestReward");
        }

        static GameObject BuildBloodRemains()
        {
            var go = new GameObject("BloodRemains");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("blood_remains_0");
            sr.sortingOrder = -6; // sama dengan tumpukan abu Tulang Penjaga
            return Save(go, "BloodRemains");
        }

        static GameObject BuildPillar(ReactionDefinition burst)
        {
            var go = new GameObject("LightningPillar") { layer = LayerMask.NameToLayer("Props") };
            go.AddComponent<SpriteRenderer>().sprite = S("lightning_pillar_0");
            go.AddComponent<BoxCollider2D>().size = new Vector2(0.6f, 0.8f);
            var light = M1Builder.MakePointLight("ChargedLight", go.transform, "#C9B8FF", 1.25f); // keputusan Claude
            light.shadowsEnabled = false;
            light.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            var prop = go.AddComponent<ReactiveProp>();
            var so = new SerializedObject(prop);
            so.FindProperty("element").enumValueIndex = (int)Element.Lightning;
            var book = so.FindProperty("reactionBook");
            book.arraySize = 1;
            book.GetArrayElementAtIndex(0).objectReferenceValue = burst;
            so.FindProperty("respawnSeconds").floatValue = 5f; // GDD §5.1
            so.FindProperty("permanent").boolValue = true;
            so.FindProperty("chargedLight").objectReferenceValue = light.GetComponent<LightSourceBehaviour>();
            so.FindProperty("emptySprite").objectReferenceValue = S("lightning_pillar_1");
            so.ApplyModifiedPropertiesWithoutUndo();
            return Save(go, "LightningPillar");
        }

        // Kerangka musuh yang sama dengan M3a: tubuh lit 4 frame, mata unlit di order 10.
        static GameObject EnemyBody(string name, string body, string eyesSprite)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("Enemies") };
            go.AddComponent<SpriteRenderer>().sprite = S(body + "0");
            Flipbook(go, body, 4, 6f);
            var eyes = M1Builder.AddEyes(go.transform, "-");
            eyes.sprite = S(eyesSprite);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            go.AddComponent<CircleCollider2D>().radius = 0.4f;
            return go;
        }

        static void AddEnemy(GameObject go, EnemyDefinition def, LightRules rules, ReactionDefinition reaction)
        {
            var burn = M1Builder.MakePointLight("BurnLight", go.transform, "#FF8A3D", 0.75f);
            burn.shadowsEnabled = false;
            M3sSkillBuilder.AddBurnIcon(burn.transform); // ikon api M3s2, sama dengan musuh M3a
            var enemy = go.GetComponent<Enemy>(); // otak memakai RequireComponent(Enemy)
            if (enemy == null) enemy = go.AddComponent<Enemy>();
            Set(enemy, "definition", def);
            Set(enemy, "lightRules", rules);
            Set(enemy, "burnLight", burn.gameObject);
            Set(enemy, "hitFlash", M1JuiceBuilder.AddHitFlash(go));
            if (reaction != null)
            {
                var so = new SerializedObject(enemy);
                var book = so.FindProperty("reactionBook");
                book.arraySize = 1;
                book.GetArrayElementAtIndex(0).objectReferenceValue = reaction;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            M2ContentBuilder.AddEnemyParts(go, enemy);
        }

        static GameObject BuildDeathFx(string name, string prefix, int count)
        {
            var go = new GameObject(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(prefix + "0");
            sr.sharedMaterial = Unlit;
            sr.sortingOrder = 4;
            Flipbook(go, prefix, count, 10f, once: true);
            return Save(go, name);
        }

        static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png");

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

        static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static GameObject Save(GameObject go, string name)
        {
            var path = PrefabDir + name + ".prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
