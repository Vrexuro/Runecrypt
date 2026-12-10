using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Rantai Nyala (spec M4b-2a §5): musuh yang mati saat Terbakar menularkan Terbakarnya ke 1 musuh terang
    // terdekat. Sasaran yang lalu mati ikut menularkan lagi, jadi rantainya terjadi dengan sendirinya.
    public class BurnChain : MonoBehaviour
    {
        [SerializeField] float radius = 4f;
        [SerializeField] float lineSeconds = 0.15f;
        [SerializeField] Material lineMaterial; // diisi builder; Shader.Find hanya cadangan untuk test
        [SerializeField] Color lineColor = new Color(1f, 0.54f, 0.24f, 1f);

        readonly List<Vector2> points = new List<Vector2>();
        readonly List<Enemy> candidates = new List<Enemy>();

        void OnEnable() => Enemy.AnyDied += OnEnemyDied;
        void OnDisable() => Enemy.AnyDied -= OnEnemyDied;

        void OnEnemyDied(Enemy dead)
        {
            if (dead == null || dead.Collapsed || !dead.IsBurning) return;
            Vector2 from = dead.transform.position;
            points.Clear();
            candidates.Clear();
            foreach (var e in Enemy.Active)
            {
                if (e == dead || e.CurrentHp <= 0f) continue;
                candidates.Add(e);
                points.Add(e.transform.position);
            }
            // Aturan cahaya 2 (GDD §5.5): efek pencari sasaran hanya memilih musuh terang.
            int i = TargetSelector.Nearest(from, points, radius, p => LightFieldHost.Field.IsLit(p));
            if (i < 0) return;
            candidates[i].ApplyBurn(dead.BurnDuration, dead.BurnDamagePerTick);
            DrawLink(from, points[i]);
        }

        void DrawLink(Vector2 a, Vector2 b)
        {
            var go = new GameObject("BurnChainLink");
            var line = go.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.SetPosition(0, a);
            line.SetPosition(1, b);
            line.startWidth = line.endWidth = 0.08f;
            line.sharedMaterial = lineMaterial != null ? lineMaterial : new Material(Shader.Find("Sprites/Default"));
            line.startColor = line.endColor = lineColor;
            line.sortingOrder = 50;
            Destroy(go, lineSeconds);
        }
    }
}
