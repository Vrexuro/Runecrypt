using System.Collections.Generic;

namespace Runecrypt.EditorTools
{
    // Builder yang membuka scene dengan mode Single membuang editan yang belum disimpan tanpa bertanya
    // (review akhir M4a, Important 2). Builder berhenti kalau ada scene kotor selain arena yang dibangunnya sendiri.
    public static class SceneSafety
    {
        public static bool SafeToReplaceScenes(IEnumerable<(string path, bool dirty)> scenes, string ownScenePath)
        {
            foreach (var (path, dirty) in scenes)
                if (dirty && path != ownScenePath) return false;
            return true;
        }
    }
}
