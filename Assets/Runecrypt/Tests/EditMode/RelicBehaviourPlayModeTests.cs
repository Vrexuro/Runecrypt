using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Relic berperilaku (spec M4b-2a §5): prefab perilaku dan event Dashed.
    public class RelicBehaviourPlayModeTests
    {
        const float X = 300f;

        class Marker : MonoBehaviour { }

        static RelicDefinition RelicWith(GameObject behaviour)
        {
            var r = ScriptableObject.CreateInstance<RelicDefinition>();
            r.displayName = "Test";
            r.behaviour = behaviour;
            return r;
        }

        [UnityTest]
        public IEnumerator AddRelic_SpawnsBehaviourAsChild()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            var prefab = new GameObject("Behaviour");
            prefab.AddComponent<Marker>();
            prefab.SetActive(false); // templat di scene, bukan aset; salinannya diaktifkan
            player.AddRelic(RelicWith(prefab));
            var markers = player.GetComponentsInChildren<Marker>(true);
            bool active = markers.Length == 1 && markers[0].gameObject.activeSelf;
            Vector3 local = markers.Length == 1 ? markers[0].transform.localPosition : Vector3.one;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, markers.Length);
            Assert.IsTrue(active);
            Assert.AreEqual(Vector3.zero, local);
        }

        [UnityTest]
        public IEnumerator RelicWithoutBehaviour_SpawnsNothing()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            int before = player.transform.childCount;
            player.AddRelic(RelicWith(null));
            int after = player.transform.childCount;
            yield return new ExitPlayMode();
            Assert.AreEqual(before, after);
        }

        [UnityTest]
        public IEnumerator Dash_RaisesDashedOnceWithStartAndEnd()
        {
            yield return new EnterPlayMode();
            var player = CryptKitPlayModeTests.MakePlayer(new Vector2(X, 0f));
            int count = 0;
            Vector2 start = default, end = default;
            player.Dashed += (s, e) => { count++; start = s; end = e; };
            yield return new WaitForFixedUpdate();
            player.StartDash(Vector2.right);
            float giveUp = Time.realtimeSinceStartup + 5f;
            float t0 = Time.time;
            while (Time.time < t0 + 0.6f && Time.realtimeSinceStartup < giveUp) yield return null;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, count);
            Assert.AreEqual(X, start.x, 0.05f);
            Assert.Greater(end.x, start.x + 1f);
        }
    }
}
