using System.Collections;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Runecrypt.Tests
{
    // Kartu info dan tombol ambil (spec Pickup §5.3). Tombol F disimulasikan lewat InteractionService.TryInteract().
    public class InteractionPlayModeTests
    {
        const float X = 100f;

        internal static RelicDefinition Def(string name)
        {
            var r = ScriptableObject.CreateInstance<RelicDefinition>();
            r.name = r.displayName = name;
            r.description = "uji";
            r.mods = new StatMod[0];
            return r;
        }

        internal static RelicPickup Relic(string name, Vector2 pos)
        {
            var go = new GameObject("Relic_" + name);
            go.transform.position = pos;
            go.AddComponent<CircleCollider2D>().isTrigger = true;
            var p = go.AddComponent<RelicPickup>();
            p.Init(Def(name));
            return p;
        }

        internal static PlayerController Player(Vector2 pos)
        {
            var p = CryptKitPlayModeTests.MakePlayer(pos);
            p.gameObject.layer = LayerMask.NameToLayer("Player");
            return p;
        }

        [UnityTest]
        public IEnumerator PadPrompts_IgnoreGhostPad_UntilItSendsInput()
        {
            yield return new EnterPlayMode();
            var pad = InputSystem.AddDevice<Gamepad>();
            bool ghost, live;
            try
            {
                // Editor bisa menyimpan gamepad "hantu" yang tak pernah mengirim data (laporan user 10 Des 2026).
                ghost = InteractionService.IsLive(pad);
                InputSystem.QueueStateEvent(pad, new GamepadState());
                InputSystem.Update();
                live = InteractionService.IsLive(pad);
            }
            finally { InputSystem.RemoveDevice(pad); }
            yield return new ExitPlayMode();
            Assert.IsFalse(ghost, "gamepad tanpa data tidak dihitung tercolok");
            Assert.IsTrue(live, "gamepad yang mengirim data dihitung tercolok");
        }

        [UnityTest]
        public IEnumerator Card_ShowsWithinRadius_HidesOutside()
        {
            yield return new EnterPlayMode();
            Player(new Vector2(X, 0f));
            var relic = Relic("A", new Vector2(X + 1.2f, 0f));
            yield return null; yield return null;
            var s = InteractionService.Instance;
            bool shown = s.Focused == relic && s.CardVisible;
            relic.transform.position = new Vector2(X + 1.5f, 0f);
            yield return null; yield return null;
            bool kept = s.Focused == relic && s.CardVisible;
            relic.transform.position = new Vector2(X + 1.7f, 0f);
            yield return null; yield return null;
            bool hidden = s.Focused == null && !s.CardVisible;
            relic.transform.position = new Vector2(X + 1.5f, 0f);
            yield return null; yield return null;
            bool notReshown = s.Focused == null;
            yield return new ExitPlayMode();
            Assert.IsTrue(shown, "1,2 tile: kartu tampil");
            Assert.IsTrue(kept, "1,5 tile: tetap tampil (hilang di 1,6)");
            Assert.IsTrue(hidden, "1,7 tile: kartu hilang");
            Assert.IsTrue(notReshown, "masuk lagi baru di 1,25 tile");
        }

        [UnityTest]
        public IEnumerator Interact_TakesRelic()
        {
            yield return new EnterPlayMode();
            var p = Player(new Vector2(X, 0f));
            var relic = Relic("A", new Vector2(X + 0.5f, 0f));
            yield return null; yield return null;
            InteractionService.Instance.TryInteract();
            InteractionService.Instance.TryInteract(); // tekan dua kali: tetap satu relic
            yield return null;
            int count = p.Relics.Count;
            bool gone = relic == null;
            yield return new ExitPlayMode();
            Assert.AreEqual(1, count);
            Assert.IsTrue(gone, "pickup hilang");
        }

        [UnityTest]
        public IEnumerator Relic_TouchDoesNotTake()
        {
            yield return new EnterPlayMode();
            var p = Player(new Vector2(X, 0f));
            p.GetComponent<Rigidbody2D>().useFullKinematicContacts = true;
            var relic = Relic("A", new Vector2(X, 0f));
            yield return ProjectilePlayModeTests.Steps(5);
            int count = p.Relics.Count;
            bool present = relic != null;
            yield return new ExitPlayMode();
            Assert.AreEqual(0, count, "sentuhan tidak mengambil relic");
            Assert.IsTrue(present);
        }

        // Review Focus 3: F selalu mengambil item yang kartunya tampil.
        [UnityTest]
        public IEnumerator Interact_TakesTheCardItem()
        {
            yield return new EnterPlayMode();
            var p = Player(new Vector2(X, 0f));
            var near = Relic("Dekat", new Vector2(X + 0.6f, 0f));
            var far = Relic("Jauh", new Vector2(X - 0.9f, 0f));
            yield return null; yield return null;
            var focused = InteractionService.Instance.Focused;
            InteractionService.Instance.TryInteract();
            yield return null;
            string taken = p.Relics.Count == 1 ? p.Relics[0].displayName : null;
            bool farStays = far != null;
            yield return new ExitPlayMode();
            Assert.AreEqual(near, focused, "kartu untuk yang terdekat");
            Assert.AreEqual("Dekat", taken);
            Assert.IsTrue(farStays);
        }
    }
}
