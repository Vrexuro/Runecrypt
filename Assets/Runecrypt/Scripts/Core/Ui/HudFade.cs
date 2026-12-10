using System.Collections.Generic;
using UnityEngine;

namespace Runecrypt.Core
{
    // HUD pojok memudar saat pemain atau musuh ada di belakangnya (spec HUD Inggris §6, §11.5). Satuan: piksel HUD.
    public static class HudFade
    {
        public const float Faded = 0.4f;

        public static float Target(Rect group, IEnumerable<Rect> occluders, float pad = 4f)
        {
            var area = new Rect(group.xMin - pad, group.yMin - pad, group.width + pad * 2f, group.height + pad * 2f);
            foreach (var o in occluders) if (area.Overlaps(o)) return Faded;
            return 1f;
        }
    }
}
