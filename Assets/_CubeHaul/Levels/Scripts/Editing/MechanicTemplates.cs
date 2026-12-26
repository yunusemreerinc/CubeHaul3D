using System;
using System.Collections.Generic;
using System.Threading;
using CubeHaul.Domain;

namespace CubeHaul.Levels.Editing
{
    /// <summary>
    /// A small playable level to start from for each mechanic (Task 59): made with the same draft methods the editor's tools
    /// call, tray included, so it shows the mechanic at work and proves the tools can make it. Never published: a start for
    /// the author, and what the tests play.
    /// </summary>
    public static class MechanicTemplates
    {
        const int Size = 8;
        static readonly string[] Palette = { "#4f86c6", "#f2b134", "#d1495b" };

        // A framed square on a base: '.' empty, else the palette color.
        static readonly string[] Rows =
        {
            ".000000.",
            "00111100",
            "01122110",
            "01222210",
            "01222210",
            "01122110",
            "00111100",
            "00000000",
        };

        /// <summary>The template of this mechanic (JSON name; null: a classic level), with its tray. Not measured yet.</summary>
        public static LevelDraft Create(string mechanic, CancellationToken cancel = default)
        {
            LevelDraft d = Picture(mechanic);
            void Do(bool done, string what)
            {
                if (!done) throw new InvalidOperationException($"the {mechanic} template could not {what}");
            }
            switch (mechanic)
            {
                case null:
                    d.Generate(cancel);
                    return d;
                case Mechanics.MysteryName:
                    foreach ((int x, int y) in new[] { (3, 3), (4, 3), (3, 4), (4, 4) }) Do(d.SetMystery(x, y, MysteryReveal.Exposed), "hide a cube");
                    Do(d.SetMystery(2, 6, MysteryReveal.NeighborCollected), "hide a cube");
                    break;
                case Mechanics.IceName:
                    foreach ((int x, int y, int layers) in new[] { (2, 3, 1), (5, 3, 1), (3, 5, 2), (4, 5, 2) }) Do(d.SetIce(x, y, layers), "ice a cube");
                    break;
                case Mechanics.KeysName:
                    Do(d.SetKey(1, 7, "gold"), "place its key");
                    Do(d.SetLock(3, 3, "gold") && d.SetLock(4, 3, "gold"), "lock a cube");
                    Do(d.SetLock(0, 0, "gold"), "place its gate");
                    break;
                case Mechanics.RoadsName:
                    d.Edges = OpenEdges.Bottom;
                    Do(d.SetRoadOnCollect(0, 3, Side.Left, 0, 7), "open a road");
                    Do(d.SetRoadOnCollect(7, 3, Side.Right, 7, 7), "open a road");
                    break;
                case Mechanics.BigTrucksName:
                    Do(d.SetCargoCapacity(2), "size its trucks");
                    break;
                case Mechanics.ChallengeName:
                    Do(d.SetChallenge(3, new Dictionary<string, int> { [ChallengeActions.Hint] = 1, [ChallengeActions.Undo] = 1, [ChallengeActions.Shuffle] = 2 }), "set its budget");
                    break;
                case Mechanics.StackedName:
                    foreach ((int x, int y, int color) in new[] { (3, 3, 0), (4, 3, 0), (3, 4, 1), (4, 4, 1) }) Do(d.SetUnder(x, y, color), "stack a cube");
                    d.StartTray(cancel);
                    return d;
                case Mechanics.MultiColorName:
                    d.StartTray(cancel);
                    Do(d.MixCrates(1) == 1, "mix two crates");
                    return d;
                default:
                    throw new ArgumentException($"\"{mechanic}\" is not a mechanic", nameof(mechanic));
            }
            d.Generate(cancel);
            return d;
        }

        static LevelDraft Picture(string mechanic)
        {
            var cells = new int[Size * Size];
            for (int i = 0; i < cells.Length; i++)
            {
                char ch = Rows[i / Size][i % Size];
                cells[i] = ch == '.' ? Cells.Empty : ch - '0';
            }
            string id = mechanic == null ? "classic" : LevelDraft.IdFrom(mechanic);
            return LevelDraft.FromDefinition(new LevelDefinition
            {
                LevelId = "my-" + id + "-level",
                ThemeId = "default",
                Name = "My " + char.ToUpperInvariant(id[0]) + id.Substring(1) + " Level",
                Picture = new PictureDefinition(Size, Size, cells, Palette),
                Edges = OpenEdges.All,
                SlotCount = 5,
                Generation = new GenerationSettings { Seed = 1, Shuffle = 0.2, TargetWinRate = 1, Columns = 3, BigChance = GenerationSettings.DefaultBigChance, Candidates = GenerationSettings.DefaultCandidates },
            });
        }
    }
}
