using System;
using UnityEngine;

namespace Runecrypt.Core
{
    public enum MusicRole { Always, Explore, Drums, Strings }

    // Satu lapisan lagu. Semua lapisan berjalan serempak; hanya volumenya yang berubah (spec M5c-1 §6).
    [Serializable]
    public class MusicLayer
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        public MusicRole role;
        [Tooltip("Hanya untuk Explore: variasi ke berapa.")] public int variant;
        [Tooltip("Berbunyi pada fase boss ini saja.")] public int minPhase = 0, maxPhase = 99;
    }

    [CreateAssetMenu(menuName = "Runecrypt/Music Track")]
    public class MusicTrack : ScriptableObject
    {
        [Tooltip("Semua klip wajib sama panjang sampai jumlah sampelnya.")]
        public MusicLayer[] layers = new MusicLayer[0];
        public bool loop = true;
    }
}
