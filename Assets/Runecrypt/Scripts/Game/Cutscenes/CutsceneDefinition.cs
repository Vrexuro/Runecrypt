using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Game
{
    // Cutscene sebagai data (spec M5b §9): daftar langkah; shortSteps diputar bila sudah ditonton di sesi ini.
    [CreateAssetMenu(menuName = "Runecrypt/Cutscene")]
    public class CutsceneDefinition : ScriptableObject
    {
        public string id;
        [Tooltip("Sekali tekan langsung ke keadaan akhir (cutscene peti). Mati: tombol harus ditahan 1 detik.")]
        public bool tapToSkip;
        [SerializeReference] public List<CutsceneStep> steps = new List<CutsceneStep>();
        [SerializeReference] public List<CutsceneStep> shortSteps = new List<CutsceneStep>();
    }
}
