using Runecrypt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runecrypt.Game
{
    // Panel SETTINGS bersama untuk judul dan jeda (spec M5c-1 §7): MUSIC dan SOUND, masing-masing 10 kotak.
    // Perubahan langsung berlaku dan tersimpan (GameAudio).
    public class SettingsPanel : MonoBehaviour
    {
        static readonly string[] Names = { "MUSIC", "SOUND" };

        GameObject root;
        readonly RectTransform[] rows = new RectTransform[Names.Length];
        readonly Text[] labels = new Text[Names.Length];
        readonly RectTransform[][] cells = new RectTransform[Names.Length][];

        public bool Shown => root != null && root.activeSelf;
        internal int Row { get; private set; }
        int painted = -1;

        public void Build(Transform parent)
        {
            root = MenuKit.Box("Settings", parent, Vector2.zero, new Vector2(202f, 82f), MenuKit.Edge).gameObject;
            var panel = MenuKit.Box("Panel", root.transform, Vector2.zero, new Vector2(200f, 80f), MenuKit.Panel);
            MenuKit.Label(panel, new Vector2(0f, 26f), new Vector2(190f, 12f), PixelFonts.Batu, MenuKit.Bone, TextAnchor.MiddleCenter).text = "SETTINGS";
            for (int r = 0; r < Names.Length; r++)
            {
                rows[r] = MenuKit.Box("Row" + r, panel, new Vector2(0f, 2f - r * 18f), new Vector2(184f, 14f), Color.clear);
                labels[r] = MenuKit.Label(rows[r], new Vector2(-64f, 0f), new Vector2(50f, 12f), PixelFonts.Lilin, MenuKit.Bone, TextAnchor.MiddleLeft);
                labels[r].text = Names[r];
                cells[r] = new RectTransform[VolumeScale.Max];
                for (int i = 0; i < VolumeScale.Max; i++)
                    cells[r][i] = MenuKit.Box("Cell" + i, rows[r], new Vector2(-20f + i * 11f, 0f), new Vector2(8f, 8f), MenuKit.Edge);
            }
            root.SetActive(false);
        }

        public void Show() { Row = 0; painted = -1; root.SetActive(true); Paint(); }
        public void Hide() => root.SetActive(false);

        internal void Move(int dir)
        {
            if (dir == 0) return;
            Row = (Row + dir + Names.Length) % Names.Length;
            Paint();
        }

        internal void Adjust(int dir) { if (dir != 0) Set(Row, Level(Row) + dir); }

        // Klik kotak ke-step; kotak pertama yang sudah menyala sendirian mematikan semuanya.
        internal void SetStep(int row, int step)
        {
            Row = row;
            Set(row, step == 1 && Level(row) == 1 ? 0 : step);
        }

        static int Level(int row) => row == 0 ? GameAudio.MusicLevel : GameAudio.SfxLevel;

        void Set(int row, int level)
        {
            if (VolumeScale.Clamp(level) != Level(row))
            {
                if (row == 0) GameAudio.MusicLevel = level;
                else { GameAudio.SfxLevel = level; painted = row; MenuSfx.Move(); } // contoh bunyi pada volume baru
            }
            Paint();
        }

        // Dipanggil pemilik panel tiap frame selama Shown; true = pemain menekan Back.
        public bool Tick()
        {
            Move(MenuInput.Vertical());
            Adjust(MenuInput.Horizontal());
            int hover = MenuInput.Hover(rows);
            if (hover >= 0 && hover != Row) { Row = hover; Paint(); }
            if (hover >= 0 && MenuInput.Clicked())
            {
                int cell = MenuInput.Hover(cells[hover]);
                if (cell >= 0) SetStep(hover, cell + 1);
            }
            return MenuInput.Back();
        }

        void Paint()
        {
            if (painted >= 0 && painted != Row) MenuSfx.Move();
            painted = Row;
            for (int r = 0; r < Names.Length; r++)
            {
                labels[r].color = r == Row ? MenuKit.Gold : MenuKit.Bone;
                for (int i = 0; i < VolumeScale.Max; i++)
                    cells[r][i].GetComponent<Image>().color = i < Level(r) ? (r == Row ? MenuKit.Gold : MenuKit.Muted) : MenuKit.Edge;
            }
        }
    }
}
