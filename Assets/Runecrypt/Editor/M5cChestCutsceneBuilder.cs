using System.Collections.Generic;
using System.Linq;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Runecrypt.EditorTools
{
    // M5c-2 (spec §7): tiga cutscene peti, paling lama 2,5 detik. Gambar dari ArtSource/scripts/make_peti_cutscene.py;
    // nama anchor, aktor, lampu, dan event mengikuti BossChest.PlayScene.
    public static class M5cChestCutsceneBuilder
    {
        const string Dir = "Assets/Runecrypt/Data/Cutscenes/";
        const string ChestPath = "Assets/Runecrypt/Prefabs/BossChest.prefab";
        const string UnlitMat = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        static readonly Color Pale = new Color(1f, 0.95f, 0.78f), Gold = new Color(1f, 0.8f, 0.4f);
        static readonly Color Red = new Color(1f, 0.25f, 0.2f), Violet = new Color(0.55f, 0.4f, 0.9f);

        [MenuItem("Runecrypt/M5c/Build Cutscene Peti")]
        public static void Build()
        {
            Asset("PetiHadiah", "chest_reward",
                new InvokeStep { key = "open" },
                Fx("chest_gift_0"),
                new ParallelStep(new FlashStep { seconds = 0.15f }, Light("glow", 3f, Gold, 0.15f)),
                new MoveActorStep { actor = "fx", anchor = "above", seconds = 0.45f },
                new WaitStep { seconds = 0.15f },
                new ParallelStep(new MoveActorStep { actor = "fx", anchor = "front", seconds = 0.3f }, Light("glow", 1.4f, Gold, 0.3f)),
                Active(false));

            Asset("PetiMimik", "chest_mimic",
                Chest("boss_chest_mimic_0"),
                Sfx("sfx_mimik_mark"),
                Light("glow", 0.5f, Red, 0.05f), // cahaya padam, tinggal dua mata merah
                new WaitStep { seconds = 0.45f },
                Chest("boss_chest_mimic_1"),
                new ShakeStep { trauma = 0.4f },
                Light("glow", 1.2f, Red, 0.1f),
                Chest("boss_chest_mimic_2"),
                Sfx("sfx_mimik_land"),
                new ShakeStep { trauma = 0.5f },
                new ParallelStep(new ActorShakeStep { actor = "chest", seconds = 0.45f, degrees = 5f }, Light("glow", 2f, Red, 0.2f)));

            var lamp = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Player.prefab").GetComponentInChildren<LightSourceBehaviour>(true).GetComponent<Light2D>();
            Asset("PetiKutukan", "chest_curse",
                new InvokeStep { key = "open" },
                Fx("curse_smoke_0"),
                Light("glow", 0.8f, Violet, 0.15f),
                new SpriteSwapStep { actor = "fx", sprite = M5bContentBuilder.S("curse_smoke_1") },
                new ShakeStep { trauma = 0.35f },
                new ParallelStep( // bara pemain tersedot ke dalam peti
                    new ParticlesStep { prefab = "EmberHandover", from = "player", to = "chest", seconds = 0.7f },
                    Light("player", 0.2f, Violet, 0.6f),
                    Light("glow", 1.8f, Violet, 0.6f)),
                new SpriteSwapStep { actor = "fx", sprite = M5bContentBuilder.S("curse_smoke_2") },
                new ParallelStep(
                    new ActorFadeStep { actor = "fx", alpha = 0f, seconds = 0.35f },
                    Light("player", lamp.intensity, lamp.color, 0.35f)));

            using (var scope = new PrefabUtility.EditPrefabContentsScope(ChestPath)) Wire(scope.prefabContentsRoot);
            AssetDatabase.SaveAssets();
            Debug.Log("[M5cChestCutsceneBuilder] Tiga cutscene peti dibangun.");
        }

        // Juga dipanggil M5bContentBuilder, supaya membangun ulang peti tidak menghilangkan cutscene-nya.
        internal static void Wire(GameObject chest)
        {
            var fx = chest.transform.Find("Fx");
            if (fx == null)
            {
                fx = new GameObject("Fx", typeof(SpriteRenderer)).transform;
                fx.SetParent(chest.transform, false);
            }
            fx.localPosition = new Vector3(0f, 1.1f);
            var sr = fx.GetComponent<SpriteRenderer>();
            sr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(UnlitMat);
            sr.sortingOrder = 6;
            fx.gameObject.SetActive(false);
            var so = new SerializedObject(chest.GetComponent<BossChest>());
            foreach (var (field, asset) in new[] { ("rewardScene", "PetiHadiah"), ("mimicScene", "PetiMimik"), ("curseScene", "PetiKutukan") })
                so.FindProperty(field).objectReferenceValue = AssetDatabase.LoadAssetAtPath<CutsceneDefinition>(Dir + asset + ".asset");
            var fxs = so.FindProperty("fxPrefabs");
            fxs.arraySize = 1;
            fxs.GetArrayElementAtIndex(0).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Fx/EmberHandover.prefab");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 1 detik, sama di ketiga aset supaya isinya tidak tertebak. Kamera hanya bergeser: zoom membuat piksel pecah.
        static IEnumerable<CutsceneStep> Opening() => new CutsceneStep[]
        {
            new ParallelStep(
                new CameraPanStep { anchor = "chest", seconds = 0.4f },
                new ActorShakeStep { actor = "chest", seconds = 0.4f, degrees = 2f },
                Light("glow", 1f, Pale, 0.4f)),
            Chest("boss_chest_glow_0"),
            new ParallelStep(new ActorShakeStep { actor = "chest", seconds = 0.3f, degrees = 4f }, Light("glow", 1.7f, Pale, 0.3f)),
            Chest("boss_chest_glow_1"),
            new ParallelStep(new ActorShakeStep { actor = "chest", seconds = 0.3f, degrees = 7f }, Light("glow", 2.6f, Pale, 0.3f)),
        };

        static void Asset(string file, string id, params CutsceneStep[] rest)
        {
            string path = Dir + file + ".asset";
            var d = AssetDatabase.LoadAssetAtPath<CutsceneDefinition>(path);
            if (d == null)
            {
                d = ScriptableObject.CreateInstance<CutsceneDefinition>();
                AssetDatabase.CreateAsset(d, path);
            }
            d.id = id;
            d.tapToSkip = true;
            d.steps = Opening().Concat(rest).Append(new InvokeStep { key = "result" }).ToList();
            EditorUtility.SetDirty(d);
        }

        static ParallelStep Fx(string sprite) => new ParallelStep(
            new SpriteSwapStep { actor = "fx", sprite = M5bContentBuilder.S(sprite) }, Active(true));

        static ActorActiveStep Active(bool on) => new ActorActiveStep { actor = "fx", active = on };

        static SpriteSwapStep Chest(string sprite) => new SpriteSwapStep { actor = "chest", sprite = M5bContentBuilder.S(sprite) };

        static SfxStep Sfx(string clip) => new SfxStep { clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Runecrypt/Audio/" + clip + ".wav"), volume = 0.8f };

        static LightTweenStep Light(string light, float intensity, Color color, float seconds) =>
            new LightTweenStep { light = light, intensity = intensity, color = color, seconds = seconds };
    }
}
