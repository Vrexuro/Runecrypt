using System.Collections;
using UnityEngine;

namespace Runecrypt.Game
{
    // Hujan Serpih (spec M4c §5.3): telegraph, lalu `count` tembakan EnemyShot melingkar rata.
    public class RadialBurst : BossAttack
    {
        [SerializeField] int count = 8;
        [SerializeField] EnemyShot shotPrefab;
        [Tooltip("Getar tubuh selama telegraph (opsional).")]
        [SerializeField] Transform shakeVisual;
        [SerializeField] float shakeAmount = 0.06f;

        Vector3 restPos;
        bool shaking;

        protected override IEnumerator Run()
        {
            if (shakeVisual != null) { restPos = shakeVisual.localPosition; shaking = true; }
            float end = Time.time + telegraph;
            while (Time.time < end)
            {
                if (shakeVisual != null) shakeVisual.localPosition = restPos + (Vector3)(Random.insideUnitCircle * shakeAmount);
                yield return null;
            }
            Cleanup();
            if (shotPrefab == null) yield break;
            float offset = Random.Range(0f, 360f / Mathf.Max(1, count));
            for (int i = 0; i < count; i++)
            {
                float a = (offset + 360f * i / count) * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var shot = Instantiate(shotPrefab, body.position + dir * 0.5f, Quaternion.identity);
                shot.gameObject.SetActive(true);
                shot.Launch(dir);
            }
        }

        protected override void Cleanup()
        {
            if (shaking) shakeVisual.localPosition = restPos;
            shaking = false;
        }
    }
}
