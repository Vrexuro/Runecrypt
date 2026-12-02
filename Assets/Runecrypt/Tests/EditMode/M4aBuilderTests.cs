using NUnit.Framework;
using Runecrypt.EditorTools;

namespace Runecrypt.Tests
{
    // Review akhir M4a (Important 2): builder lantai tidak boleh membuang scene lain yang belum disimpan.
    public class M4aBuilderTests
    {
        const string Arena = "Assets/Runecrypt/Scenes/M1_Prototype.unity";

        [Test]
        public void RefusesWhenOtherSceneHasUnsavedWork()
        {
            Assert.IsFalse(SceneSafety.SafeToReplaceScenes(new[] { ("", true) }, Arena), "scene tanpa judul yang kotor");
            Assert.IsFalse(SceneSafety.SafeToReplaceScenes(new[] { ("Assets/Lain.unity", true) }, Arena));
        }

        [Test]
        public void AllowsCleanScenesAndOwnDirtyArena()
        {
            Assert.IsTrue(SceneSafety.SafeToReplaceScenes(new[] { ("Assets/Lain.unity", false) }, Arena));
            Assert.IsTrue(SceneSafety.SafeToReplaceScenes(new[] { (Arena, true) }, Arena), "arena kotor milik Build All disimpan builder");
        }
    }
}
