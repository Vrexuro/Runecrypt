using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Sayap Jelaga (spec M4b-2a §5): setiap dash selesai meninggalkan 3 petak api di jalurnya.
    // Cooldown dash −30% ada di stat aset relic, bukan di sini.
    public class DashTrail : MonoBehaviour
    {
        [SerializeField] FirePatch patchPrefab;
        [SerializeField] int patches = 3;

        PlayerController player;

        void OnEnable()
        {
            player = GetComponentInParent<PlayerController>();
            if (player != null) player.Dashed += OnDashed;
        }

        void OnDisable()
        {
            if (player != null) player.Dashed -= OnDashed;
        }

        void OnDashed(Vector2 start, Vector2 end)
        {
            if (patchPrefab == null) return;
            foreach (var p in TrailPoints.Along(start, end, patches))
                Instantiate(patchPrefab, p, Quaternion.identity).gameObject.SetActive(true);
        }
    }
}
