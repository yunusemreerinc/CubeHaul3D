using System.Collections.Generic;
using System.Linq;
using CubeHaul.Levels;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// The ten levels ported from cube-hunt, in its order (level-01 … level-10): the ones the TypeScript reference has
    /// golden fixtures for, so the parity and golden tests run on exactly these. Levels after them (Task 20: fish, car,
    /// bus, letters, numbers) are CubeHaul's own; they are checked by every rule test, the validator and the
    /// published-levels lock, but have nothing to compare with in TypeScript.
    /// </summary>
    static class CubeHuntLevels
    {
        /// <summary>
        /// The ten as exported from cube-hunt (level-01 … level-10, byte for byte): what the TypeScript fixtures were made
        /// from. The game's own files of them (Levels/Content) are 48 × 48 since every level is (docs/LEVEL_PACK.md §1.6);
        /// only Strawberry, which is not played, is the same in both.
        /// </summary>
        public const string Dir = "Assets/_CubeHaul/Tests/CubeHunt";

        static LevelRepository repo;

        public static LevelRepository Repo => repo ?? (repo = LevelRepository.LoadDirectory(ProjectPaths.Of(Dir)).ThrowIfErrors());

        public static readonly string[] Ids = { "strawberry", "mushroom", "sunset", "ringed-planet", "cat", "cactus", "rocket", "rubber-duck", "ice-cream", "watermelon" };

        public static IEnumerable<string> Files => Ids.Select((id, i) => $"level-{i + 1:00}-{id}.level.json");

        public static bool IsPorted(string levelId) => Ids.Contains(levelId);

        /// <summary>True for a level file of one of the ten (by its file name).</summary>
        public static bool IsPortedFile(string fileName) => Files.Contains(System.IO.Path.GetFileName(fileName));
    }
}
