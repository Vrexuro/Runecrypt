using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Detak jantung saat HP tinggal sedikit (spec M5c-1 §8). Diam saat mati, jeda, cutscene, atau run selesai.
    [RequireComponent(typeof(PlayerController))]
    public class LowHpPulse : MonoBehaviour
    {
        [SerializeField] float threshold = 2f, interval = 0.9f;
        [SerializeField] FeedbackProfile profile;

        PlayerController player;
        float nextAt;

        void Awake() => player = GetComponent<PlayerController>();

        void Update()
        {
            float hp = player.Health.Current;
            if (hp <= 0f || hp > threshold || Time.timeScale == 0f || Time.time < nextAt || CutscenePlayer.IsPlaying
                || (RunSession.Current != null && RunSession.Current.IsOver)) return;
            nextAt = Time.time + interval;
            FeedbackPlayer.Play(profile, transform.position);
        }
    }
}
