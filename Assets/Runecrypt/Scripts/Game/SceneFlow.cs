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
        public static void LoadFloor() { ResetState(); SceneManager.LoadScene(Floor); }

        // Setiap sesi Play mulai bersih (domain reload bisa dimatikan; layar akhir/jeda meninggalkan GamePause).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetState()
        {
            Time.timeScale = 1f;
            GamePause.IsPaused = false;
            PauseMenu.ResetStatics();
            CutscenePlayer.ResetStatics();
            CurseState.ResetStatics();
        }
    }
}
