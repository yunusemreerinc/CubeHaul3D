using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>
    /// What the player has done (Task 19, docs/PROGRESS.md): the level they are on and the levels they have completed.
    /// Levels are named by their <c>levelId</c>, never by their place in the list, so adding, moving or removing
    /// levels in a later version never shifts anyone's progress onto other levels. Ids of levels this version does not
    /// know are kept as they are (a level taken out and put back keeps its completion). Engine-free.
    /// </summary>
    public sealed class PlayerProgress
    {
        /// <summary>The save's schema version this build writes (ProgressCodec reads it and every older one).</summary>
        public const int CurrentSchemaVersion = 2;

        readonly List<string> completed = new List<string>();
        readonly HashSet<string> completedSet = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>The level the player last chose or reached, or null (none yet).</summary>
        public string SelectedLevelId { get; set; }

        /// <summary>Completed level ids, in the order they were first completed.</summary>
        public IReadOnlyList<string> CompletedLevelIds => completed;

        public int CompletedCount => completed.Count;

        /// <summary>
        /// The tutorial version the player finished or skipped (Task 31, docs/TUTORIAL.md); 0: not yet. Schema 2; a schema 1
        /// save reads as 0. It never completes a level or gives anything.
        /// </summary>
        public int TutorialVersion { get; set; }

        /// <summary>Records the tutorial as done at this version; false if it already was at that version or a later one.</summary>
        public bool MarkTutorialDone(int version)
        {
            if (version <= TutorialVersion) return false;
            TutorialVersion = version;
            return true;
        }

        public bool IsCompleted(string levelId) => levelId != null && completedSet.Contains(levelId);

        /// <summary>Marks a level completed; false if it already was (or the id is empty).</summary>
        public bool MarkCompleted(string levelId)
        {
            if (string.IsNullOrEmpty(levelId) || !completedSet.Add(levelId)) return false;
            completed.Add(levelId);
            return true;
        }

        public PlayerProgress Clone()
        {
            var copy = new PlayerProgress { SelectedLevelId = SelectedLevelId, TutorialVersion = TutorialVersion };
            foreach (string id in completed) copy.MarkCompleted(id);
            return copy;
        }

        public bool ContentEquals(PlayerProgress other)
        {
            if (other == null || !string.Equals(SelectedLevelId, other.SelectedLevelId, StringComparison.Ordinal) || completed.Count != other.completed.Count ||
                TutorialVersion != other.TutorialVersion) return false;
            for (int i = 0; i < completed.Count; i++)
                if (!string.Equals(completed[i], other.completed[i], StringComparison.Ordinal)) return false;
            return true;
        }

        public override string ToString() => $"on {SelectedLevelId ?? "(none)"}, {completed.Count} completed, tutorial {TutorialVersion}";
    }
}
