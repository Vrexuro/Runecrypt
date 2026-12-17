using Runecrypt.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Runecrypt.Game
{
    // Perpindahan scene run (spec M5a §5–7): waktu, jeda, dan menu dibersihkan sebelum scene berikutnya dimuat.
    public static class SceneFlow
    {
        public const string Title = "Judul", Floor = "M4_Lantai";

        public static void LoadTitle() { ResetState(); SceneManager.LoadScene(Title); }
        public static void LoadFloor() { ResetRun(); SceneManager.LoadScene(Floor); }

        // Setiap sesi Play mulai bersih (domain reload bisa dimatikan; layar akhir/jeda meninggalkan GamePause).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetState()
        {
            ResetRun();
            CutscenePlayer.ResetStatics(); // judul = pemain berikutnya: cutscene diputar penuh lagi
        }

        // Main lagi: pemain yang sama, jadi cutscene yang sudah ditonton tetap memakai versi pendek (spec M5b §9).
        internal static void ResetRun()
        {
            Time.timeScale = 1f;
            GamePause.IsPaused = false;
            PauseMenu.ResetStatics();
            CutscenePlayer.StopStatics();
            StoryPlayer.ResetStatics();
            CurseState.ResetStatics();
        }
    }
}
