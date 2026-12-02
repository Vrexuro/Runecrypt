using System.Collections;
using NUnit.Framework;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // M4a Task 7: banner gelombang muncul ±1,5 dtk lalu memudar (spec M4a §6.7, mockup opsi A).
    public class HudPlayModeTests
    {
        [UnityTest]
        public IEnumerator Banner_ShowsThenFades()
        {
            yield return new EnterPlayMode();
            var hud = new GameObject("Hud").AddComponent<HudView>();
            yield return null;
            hud.ShowBanner(2, 3);
            yield return null;
            string text = hud.BannerText;
            float shown = hud.BannerAlpha;
            float end = Time.realtimeSinceStartup + 2.6f;
            while (Time.realtimeSinceStartup < end) yield return null;
            float later = hud.BannerAlpha;
            yield return new ExitPlayMode();
            StringAssert.Contains("GELOMBANG 2", text);
            StringAssert.Contains("dari 3", text);
            Assert.Greater(shown, 0.5f, "terlihat saat gelombang mulai");
            Assert.AreEqual(0f, later, 1e-3f, "memudar setelah ±1,5 dtk");
        }
    }
}
