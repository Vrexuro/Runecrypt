using System.Collections;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Ruangan terang (spec 2026-12-03): obor dinding, bara roh, dan urutan menyala. Objek di x ≥ 100.
    public class RoomLightPlayModeTests
    {
        const float X = 100f;
        const string Prefabs = "Assets/Runecrypt/Prefabs/";

        static T Prefab<T>(string name) where T : Component =>
            AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab").GetComponent<T>();

        [Test]
        public void Torch_StartsDark()
        {
            var torch = Prefab<WallTorch>("WallTorch");
            Assert.IsFalse(torch.Lit);
            Assert.IsFalse(torch.GetComponentInChildren<Light2D>(true).enabled, "lampu obor mati sejak awal");
            Assert.AreEqual("wall_torch_dead", torch.GetComponent<SpriteRenderer>().sprite.name);
        }

        [UnityTest]
        public IEnumerator Torch_IgniteLightsUp()
        {
            yield return new EnterPlayMode();
            var torch = Object.Instantiate(Prefab<WallTorch>("WallTorch"), new Vector2(X, 0f), Quaternion.identity);
            yield return null;
            torch.Ignite();
            yield return null;
            bool lit = torch.Lit, light = torch.GetComponentInChildren<Light2D>(true).enabled;
            string sprite = torch.GetComponent<SpriteRenderer>().sprite.name;
            yield return new ExitPlayMode();
            Assert.IsTrue(lit);
            Assert.IsTrue(light, "lampu obor menyala");
            Assert.AreNotEqual("wall_torch_dead", sprite, "sprite api");
        }

        [UnityTest]
        public IEnumerator Ember_ArrivesAfterRiseAndFlight()
        {
            yield return new EnterPlayMode();
            var spirit = Object.Instantiate(Prefab<EmberSpirit>("EmberSpirit"));
            Vector2 a = new Vector2(X, 0f), b = new Vector2(X + 4f, 6f);
            bool arrived = false;
            Vector2 at = Vector2.zero;
            spirit.Fly(a, b, 0.3f, 0.6f, () => { arrived = true; at = spirit.transform.position; });
            yield return HeartPickupPlayModeTests.WaitScaled(0.5f);
            bool early = arrived;
            yield return HeartPickupPlayModeTests.WaitScaled(0.7f);
            bool gone = spirit == null;
            yield return new ExitPlayMode();
            Assert.IsFalse(early, "masih terbang di 0,5 dtk");
            Assert.IsTrue(arrived, "tiba setelah ±0,9 dtk");
            Assert.Less(Vector2.Distance(at, b), 0.05f, "tiba di obor");
            Assert.IsTrue(gone, "bara hilang setelah tiba");
        }
    }
}
