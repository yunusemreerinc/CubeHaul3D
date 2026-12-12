using System;
using System.Collections.Generic;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Tutorial
{
    /// <summary>What a tutorial step waits for (Task 31, docs/TUTORIAL.md).</summary>
    public enum TutorialStepKind
    {
        /// <summary>
        /// A tap on a crate the step allows: its color (or any color with <see cref="TutorialStep.Color"/> -1) and only
        /// when the trucks can reach a cube of that color now. Every other tap is refused and explained.
        /// </summary>
        TapCrate,
        /// <summary>Watching: no tap is taken until a truck has hauled a cube away.</summary>
        WaitCollect,
        /// <summary>Playing freely by the classic rules until the picture is cleared.</summary>
        ClearBoard,
    }

    /// <summary>One step: what it waits for and the text it shows (a key, see <see cref="TutorialTexts"/>).</summary>
    public sealed class TutorialStep
    {
        public TutorialStep(string id, TutorialStepKind kind, string textKey, int color = -1, string wrongTapKey = null)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Kind = kind;
            TextKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
            Color = color;
            WrongTapKey = wrongTapKey;
        }

        public string Id { get; }
        public TutorialStepKind Kind { get; }
        /// <summary>The step's text, as a key to localize.</summary>
        public string TextKey { get; }
        /// <summary>For <see cref="TutorialStepKind.TapCrate"/>: the crate color asked for, or -1 for any reachable one.</summary>
        public int Color { get; }
        /// <summary>The text shown when a tap is refused in this step, as a key; null: none.</summary>
        public string WrongTapKey { get; }

        public override string ToString() => $"{Id} ({Kind})";
    }

    /// <summary>
    /// The tutorial (Task 31, docs/TUTORIAL.md): its own small level, kept apart from the game's levels (never in the
    /// level library, the published lock or a theme), and its steps. It is played by the classic rules, unchanged: the
    /// steps only choose which taps they take and when they move on. Engine-free.
    /// </summary>
    public sealed class TutorialScript
    {
        /// <summary>
        /// The tutorial's version: the save keeps the version the player finished (or skipped). A later tutorial that
        /// teaches something new raises it; a player who saw an older one is then not forced through it.
        /// </summary>
        public const int CurrentVersion = 1;

        public const int Red = 0, Blue = 1, Yellow = 2;

        /// <summary>
        /// The tutorial's level, 4 × 4, trucks coming in from the bottom only. From the top: a row of yellow, two rows of
        /// blue, a row of red. Three slots, three tray columns:
        /// <code>
        /// column 0: red ×2,  yellow ×4
        /// column 1: blue ×4, red ×2
        /// column 2: blue ×4
        /// </code>
        /// Red is the only color reachable at first. A red cube collected opens the blue above it. The first blue crate
        /// clears the lower blue row (the lowest reachable row goes first), so yellow stays out of reach until the second
        /// blue crate works on the upper row: while one blue crate has been placed, a yellow crate would only wait in
        /// its slot. At most one crate (the yellow one) can ever be waiting, so three slots never fill up: the tutorial
        /// cannot get stuck, whatever the player taps in its free last step.
        /// </summary>
        public const string LevelJson = @"{
  ""schemaVersion"": 1,
  ""levelId"": ""tutorial"",
  ""themeId"": ""default"",
  ""name"": ""How to play"",
  ""picture"": {
    ""width"": 4,
    ""height"": 4,
    ""palette"": [""#e8424f"", ""#3fb6f2"", ""#f2c230""],
    ""cells"": [
      2, 2, 2, 2,
      1, 1, 1, 1,
      1, 1, 1, 1,
      0, 0, 0, 0
    ]
  },
  ""edges"": ""bottom"",
  ""slotCount"": 3,
  ""tray"": {
    ""columns"": [
      [ { ""id"": 0, ""color"": 0, ""count"": 2 }, { ""id"": 1, ""color"": 2, ""count"": 4 } ],
      [ { ""id"": 2, ""color"": 1, ""count"": 4 }, { ""id"": 3, ""color"": 0, ""count"": 2 } ],
      [ { ""id"": 4, ""color"": 1, ""count"": 4 } ]
    ]
  }
}
";

        static TutorialScript defaultScript;

        public TutorialScript(int version, LevelDefinition level, IReadOnlyList<TutorialStep> steps)
        {
            if (version < 1) throw new ArgumentOutOfRangeException(nameof(version));
            Version = version;
            Level = level ?? throw new ArgumentNullException(nameof(level));
            if (steps == null || steps.Count == 0) throw new ArgumentException("a tutorial needs steps", nameof(steps));
            Steps = steps;
        }

        public int Version { get; }
        /// <summary>The level played (never changed by playing: each run makes its own game of it).</summary>
        public LevelDefinition Level { get; }
        public IReadOnlyList<TutorialStep> Steps { get; }

        /// <summary>The game's tutorial: five steps on <see cref="LevelJson"/>.</summary>
        public static TutorialScript Default => defaultScript ?? (defaultScript = Build());

        static TutorialScript Build()
        {
            LevelReadResult read = LevelDefinitionReader.Read(LevelJson);
            if (!read.Ok) throw new InvalidOperationException("the tutorial level does not read: " + string.Join("; ", read.Errors));
            return new TutorialScript(CurrentVersion, read.Level, new[]
            {
                // 1. A crate whose color matches cubes the trucks can reach.
                new TutorialStep("match", TutorialStepKind.TapCrate, TutorialTexts.StepMatch, Red, TutorialTexts.HintNotReachable),
                // 2. Its truck drives to a reachable cube and hauls it away.
                new TutorialStep("truck", TutorialStepKind.WaitCollect, TutorialTexts.StepTruck, -1, TutorialTexts.HintWatch),
                // 3. The cube gone, the cubes behind it can be reached.
                new TutorialStep("opened", TutorialStepKind.TapCrate, TutorialTexts.StepOpened, Blue, TutorialTexts.HintBlue),
                // 4. A crate whose color cannot be reached would block its slot: choose one that can go.
                new TutorialStep("blocked", TutorialStepKind.TapCrate, TutorialTexts.StepBlocked, -1, TutorialTexts.HintNotReachable),
                // 5. The rest by the classic rules.
                new TutorialStep("clear", TutorialStepKind.ClearBoard, TutorialTexts.StepClear),
            });
        }
    }

    /// <summary>
    /// The tutorial's texts, by key (Task 31): English for now. The keys stay as they are when the game is localized;
    /// a translation is another table for the same keys.
    /// </summary>
    public static class TutorialTexts
    {
        public const string Title = "tutorial.title";
        public const string StepMatch = "tutorial.step.match";
        public const string StepTruck = "tutorial.step.truck";
        public const string StepOpened = "tutorial.step.opened";
        public const string StepBlocked = "tutorial.step.blocked";
        public const string StepClear = "tutorial.step.clear";
        public const string HintNotReachable = "tutorial.hint.not_reachable";
        public const string HintBlue = "tutorial.hint.blue";
        public const string HintWatch = "tutorial.hint.watch";
        public const string DoneTitle = "tutorial.done.title";
        public const string DoneBody = "tutorial.done.body";
        public const string Skip = "tutorial.button.skip";
        public const string Continue = "tutorial.button.continue";
        public const string HomeButton = "tutorial.button.home";

        static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Title] = "How to play",
            [StepMatch] = "Tap the red crate: its trucks haul away red cubes they can reach.",
            [StepTruck] = "Watch: a truck drives to a red cube it can reach and hauls it away.",
            [StepOpened] = "That cube is gone, so the blue cubes behind it can be reached. Tap a blue crate.",
            [StepBlocked] = "Yellow can't be reached yet: its crate would only wait and block a slot. Tap a crate that can go.",
            [StepClear] = "Now clear the whole picture!",
            [HintNotReachable] = "No truck can reach those cubes yet. Pick a color that can be reached.",
            [HintBlue] = "Pick a blue crate.",
            [HintWatch] = "Watch the truck first.",
            [DoneTitle] = "Well done!",
            [DoneBody] = "You're ready. Every level is a new picture to clear.",
            [Skip] = "Skip",
            [Continue] = "Continue",
            [HomeButton] = "How to play",
        };

        /// <summary>Every key there is (tests: each has a text).</summary>
        public static IEnumerable<string> Keys => English.Keys;

        /// <summary>The text for a key; the key itself when there is none (a missing text shows, it does not crash).</summary>
        public static string Get(string key) => key != null && English.TryGetValue(key, out string text) ? text : key ?? "";
    }
}
