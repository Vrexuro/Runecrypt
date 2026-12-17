using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace Runecrypt.Game
{
    [Serializable]
    public struct StoryLine
    {
        public float from, to;
        public string text;
    }

    // Cerita pembuka satu class (spec M5c-2 §6): video tanpa teks dan naskahnya. Class baru = aset baru.
    [CreateAssetMenu(menuName = "Runecrypt/Story")]
    public class StoryDefinition : ScriptableObject
    {
        public VideoClip clip;
        public List<StoryLine> lines = new List<StoryLine>();

        public string LineAt(double time)
        {
            foreach (var l in lines) if (time >= l.from && time < l.to) return l.text;
            return "";
        }
    }
}
