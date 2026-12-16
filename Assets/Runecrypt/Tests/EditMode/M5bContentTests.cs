using System.Linq;
using NUnit.Framework;
using Runecrypt.Core;
using Runecrypt.Game;
using UnityEditor;
using UnityEngine;

namespace Runecrypt.Tests
{
    // M5b: aset hasil builder (spec M5b §5).
    public class M5bContentTests
    {
        [Test]
        public void Curse_IsDimmingCurse()
        {
            var c = AssetDatabase.LoadAssetAtPath<CurseDefinition>("Assets/Runecrypt/Data/Curses/KutukanRedup.asset");
            Assert.IsNotNull(c);
            Assert.AreEqual("DIMMING CURSE", c.displayName);
            Assert.AreEqual(0.8f, c.lightFactor, 1e-4f);
            Assert.IsNotNull(c.icon);
        }

        [Test]
        public void BossChest_PrefabWired()
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/BossChest.prefab");
            Assert.IsNotNull(go);
            var so = new SerializedObject(go.GetComponent<BossChest>());
            foreach (var f in new[] { "closedSprite", "openSprite", "rewardPrefab", "mimicPrefab", "curse" })
                Assert.IsNotNull(so.FindProperty(f).objectReferenceValue, f);
        }

        [Test]
        public void GateAndFurnace_PrefabsWired()
        {
            var gate = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/SealedGate.prefab");
            Assert.IsNotNull(gate);
            Assert.IsNotNull(gate.GetComponent<SealedGate>());
            Assert.IsNotNull(gate.GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>(), "rune bercahaya");
            var furnace = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Furnace.prefab");
            Assert.IsNotNull(furnace);
            var so = new SerializedObject(furnace.GetComponent<Furnace>());
            Assert.IsNotNull(so.FindProperty("offSprite").objectReferenceValue);
            Assert.IsNotNull(so.FindProperty("glow").objectReferenceValue);
            Assert.IsFalse(furnace.GetComponent<SpriteFlipbook>().enabled, "mati sampai dinyalakan");
        }

        static int PlayerOrder() => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Player.prefab")
            .GetComponentsInChildren<SpriteRenderer>(true).First(r => r.sprite != null && r.sprite.name.StartsWith("mage")).sortingOrder;

        [TestCase("BossChest")]
        [TestCase("TreasureChest")]
        public void Chest_IsSolid_AndGrounded(string prefab)
        {
            var chest = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/" + prefab + ".prefab");
            Assert.IsNotNull(chest);
            Assert.AreEqual(LayerMask.NameToLayer("Props"), chest.layer);
            var fields = new SerializedObject(chest.GetComponent<Interactable>());
            Assert.IsNotNull(fields.FindProperty("openProfile").objectReferenceValue, "bunyi buka");
            Assert.IsNotNull(fields.FindProperty("openSprite").objectReferenceValue);
            var body = chest.GetComponent<SpriteRenderer>();
            var box = chest.GetComponent<BoxCollider2D>();
            Assert.Greater(body.sprite.bounds.size.x, 1.5f, "lebih besar dari Mimik dan pemain");
            Assert.Less(body.sortingOrder, PlayerOrder(), "pemain di depan peti tidak tertutup");
            var shadow = chest.transform.Find("Shadow");
            Assert.IsNotNull(shadow, "menapak di lantai");
            Assert.Less(shadow.GetComponent<SpriteRenderer>().sortingOrder, body.sortingOrder);
            Assert.GreaterOrEqual(box.size.x, 1.4f);
        }

        // Dulu tungku tidak punya collider dan selalu digambar di atas pemain: pemain menembusnya.
        [Test]
        public void Furnace_IsSolid_AndOnlyItsChimneyDrawsOverThePlayer()
        {
            var furnace = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/Furnace.prefab");
            var body = furnace.GetComponent<SpriteRenderer>();
            var box = furnace.GetComponent<BoxCollider2D>();
            Assert.IsNotNull(box, "bisa ditembus");
            Assert.IsFalse(box.isTrigger);
            Assert.AreEqual(LayerMask.NameToLayer("Props"), furnace.layer, "EnemyNav dan tembakan membaca layer ini");
            Assert.GreaterOrEqual(box.size.x, body.sprite.bounds.size.x - 0.35f, "selebar alas");
            float bottom = box.offset.y - box.size.y / 2f, top = box.offset.y + box.size.y / 2f;
            Assert.AreEqual(body.sprite.bounds.min.y, bottom, 0.15f, "kaki tungku menapak di tepi bawah gambar");

            int player = PlayerOrder();
            Assert.Less(body.sortingOrder, player, "pemain di depan tungku tidak tertutup");
            var front = furnace.transform.Find("Top").GetComponent<SpriteRenderer>();
            Assert.Greater(front.sortingOrder, player, "cerobong menutupi pemain di belakangnya");
            Assert.Greater(top, 0.2f, "pemain di belakang hanya tertutup cerobong, bukan badan");
            Assert.Less(furnace.transform.Find("Shadow").GetComponent<SpriteRenderer>().sortingOrder, body.sortingOrder);
        }

        // Dulu gerbang 2x2 petak, tanpa bayangan, digambar di atas pemain, dan berdiri lepas dari dinding.
        [Test]
        public void SealedGate_IsSolid_Grounded_AndReachesTheWall()
        {
            var gate = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Runecrypt/Prefabs/SealedGate.prefab");
            var body = gate.GetComponent<SpriteRenderer>();
            var box = gate.GetComponent<BoxCollider2D>();
            Assert.IsFalse(box.isTrigger);
            Assert.AreEqual(LayerMask.NameToLayer("Props"), gate.layer);
            Assert.GreaterOrEqual(box.size.x, body.sprite.bounds.size.x - 0.8f, "selebar tiang");
            Assert.GreaterOrEqual(box.offset.y + box.size.y / 2f, 1.5f, "tidak ada celah di belakangnya");
            Assert.Less(body.sortingOrder, PlayerOrder(), "pemain di depan gerbang tidak tertutup");
            var shadow = gate.transform.Find("Shadow");
            Assert.IsNotNull(shadow, "menapak di lantai");
            Assert.Less(shadow.GetComponent<SpriteRenderer>().sortingOrder, body.sortingOrder);
            var so = new SerializedObject(gate.GetComponent<SealedGate>());
            Assert.AreEqual(4, so.FindProperty("opening").arraySize, "tersegel, menyala, retak, bergeser");
            Assert.IsFalse(gate.GetComponent<SpriteFlipbook>().enabled, "bara berdenyut setelah terbuka");
        }

        [Test]
        public void PemadamDoor_IsVeilWithAura()
        {
            var def = AssetDatabase.LoadAssetAtPath<MiniBossDefinition>("Assets/Runecrypt/Data/MiniBosses/SangPemadam.asset");
            Assert.IsNotNull(def.doorPrefab);
            Assert.IsNotNull(def.doorPrefab.GetComponent<BossDoorAura>());
            var palette = AssetDatabase.LoadAssetAtPath<RoomPalette>("Assets/Runecrypt/Data/Rooms/RoomPalette.asset");
            Assert.IsNotNull(palette.treasureDoorFrame, "bingkai emas");
        }
    }
}
