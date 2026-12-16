using System;
using Runecrypt.Core;
using UnityEngine;

namespace Runecrypt.Game
{
    // Volume musik dan SFX pilihan pemain, disimpan di PlayerPrefs (spec M5c-1 §6).
    public static class GameAudio
    {
        const string MusicKey = "volume.music", SfxKey = "volume.sfx";
        static int music = -1, sfx = -1; // -1: belum dibaca

        public static event Action Changed;

        public static int MusicLevel { get => Read(ref music, MusicKey); set => Write(ref music, MusicKey, value); }
        public static int SfxLevel { get => Read(ref sfx, SfxKey); set => Write(ref sfx, SfxKey, value); }
        public static float MusicGain => VolumeScale.Gain(MusicLevel);
        public static float SfxGain => VolumeScale.Gain(SfxLevel);

        static int Read(ref int level, string key)
        {
            if (level < 0) level = VolumeScale.Clamp(PlayerPrefs.GetInt(key, VolumeScale.Default));
            return level;
        }

        static void Write(ref int level, string key, int value)
        {
            level = VolumeScale.Clamp(value);
            PlayerPrefs.SetInt(key, level);
            Changed?.Invoke();
        }

        internal static void Reload() => music = sfx = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Reload(); Changed = null; }
    }
}
