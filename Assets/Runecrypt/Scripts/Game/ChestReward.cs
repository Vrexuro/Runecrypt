using System.Collections.Generic;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Hadiah peti yang dijatuhkan Mimik saat mati (GDD §6.4): satu relic yang belum dimiliki, dipilih dari
    // stream seed "chest". Kalau semua relic sudah dimiliki, diganti pemulihan HP penuh.
    // Bobot Biasa : Langka = 3 : 1 menyusul bersama kelangkaan relic di M4.
    public class ChestReward : MonoBehaviour
    {
        [SerializeField] List<RelicDefinition> relicPool = new List<RelicDefinition>();
        [SerializeField] RelicPickup pickupPrefab;

        void Start()
        {
            var player = PlayerController.Instance;
            if (player != null && !player.Health.IsDead)
            {
                var relic = RelicPicker.PickUnownedWeighted(relicPool, player.Relics, Run.Random.Stream("chest"));
                if (relic == null) player.Health.Heal(player.Health.Max);
                else if (pickupPrefab != null)
                {
                    var pickup = Instantiate(pickupPrefab, transform.position, Quaternion.identity, transform.parent);
                    pickup.Init(relic);
                    pickup.gameObject.SetActive(true);
                }
            }
            Destroy(gameObject);
        }
    }
}
