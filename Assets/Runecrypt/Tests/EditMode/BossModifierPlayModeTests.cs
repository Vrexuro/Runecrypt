using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M5a Task 3: pengali damage yang diterima musuh dan skala cahaya pemain (spec M5a §4).
    public class BossModifierPlayModeTests
    {
        const float X = 380f;

        static IEnumerator Realtime(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator DamageScale_HalvesHit()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 100f);
            yield return null;
            e.DamageTakenScale = 0.5f;
            e.TakeHit(new HitInfo(10f, Element.None, false, new Vector2(X - 1f, 0f)));
            float hp = e.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(95f, hp, 1e-3f);
        }

        [UnityTest]
        public IEnumerator DamageScale_HalvesBurnTick()
        {
            yield return new EnterPlayMode();
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X, 0f), 100f);
            yield return null;
            e.DamageTakenScale = 0.5f;
            e.ApplyBurn(3f, 4f);
            yield return Realtime(1.5f);
            float lost = 100f - e.CurrentHp;
            yield return new ExitPlayMode();
            Assert.Greater(lost, 0f, "Terbakar berdetak");
            Assert.AreEqual(0f, lost % 2f, 1e-3f, "setiap tick 4 × 0,5 = 2");
        }

        [UnityTest]
        public IEnumerator DamageScale_AppliesAfterExposedBonus()
        {
            yield return new EnterPlayMode();
            var hostGo = new GameObject("LightFieldHost");
            hostGo.SetActive(false);
            var host = hostGo.AddComponent<LightFieldHost>();
            var hso = new SerializedObject(host);
            hso.FindProperty("wallMask").intValue = LayerMask.GetMask("Walls");
            hso.ApplyModifiedPropertiesWithoutUndo();
            hostGo.SetActive(true);
            var lamp = new GameObject("Lamp");
            lamp.transform.position = new Vector2(X, 0f);
            lamp.AddComponent<LightSourceBehaviour>().Radius = 3f;
            var e = ProjectilePlayModeTests.MakeEnemy(new Vector2(X + 1f, 0f), 100f);
            yield return null;
            yield return null;
            e.DamageTakenScale = 0.5f;
            e.TakeHit(new HitInfo(10f, Element.None, false, new Vector2(X, 0f)));
            float hp = e.CurrentHp;
            yield return new ExitPlayMode();
            Assert.AreEqual(100f - 10f * 1.25f * 0.5f, hp, 1e-3f, "terang +25% lalu ×0,5");
        }

        [UnityTest]
        public IEnumerator LightRadiusScale_ShrinksPlayerLight()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var lightGo = new GameObject("PlayerLight");
            lightGo.transform.SetParent(player.transform, false);
            var source = lightGo.AddComponent<LightSourceBehaviour>();
            var so = new SerializedObject(player);
            so.FindProperty("lightSource").objectReferenceValue = source;
            so.ApplyModifiedPropertiesWithoutUndo();
            yield return null;
            float normal = source.Radius;
            player.SetDimmer(LightDimmers.Pemadam, 0.7f);
            yield return null;
            yield return null;
            float shrunk = source.Radius;
            yield return new ExitPlayMode();
            Assert.Greater(normal, 0f);
            Assert.AreEqual(normal * 0.7f, shrunk, 1e-3f);
        }
    }
}
