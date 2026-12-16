using UnityEngine;

namespace Runecrypt.Core
{
    // Data mini boss (spec M4c §5.5). Angka serangan ada di komponen prefab, bukan di sini.
    [CreateAssetMenu(menuName = "Runecrypt/Mini Boss")]
    public class MiniBossDefinition : ScriptableObject
    {
        public string displayName;
        [Tooltip("Rasio HP menurun, mis. {0.67, 0.33}. Rasio ≤ batas = fase berikutnya.")]
        public float[] phaseThresholds = { 0.5f };
        public float phaseInvulnerable = 1f;
        public float introSeconds = 1.5f;
        [Tooltip("M5b: hiasan pintu menuju ruangan boss ini (tirai Sang Pemadam), dipasang di pintu ruang tetangga.")]
        public GameObject doorPrefab;
        [Tooltip("M5c: lagu selama boss ini hidup; lapisannya mengikuti fase.")]
        public MusicTrack music;
        [Tooltip("M5c: bunyi saat boss muncul.")]
        public FeedbackProfile introProfile;
    }
}
