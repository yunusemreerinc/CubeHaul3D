using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Domain;

namespace CubeHaul.Levels.Editing
{
    /// <summary>What part of a level an issue is about (Task 59): what the editor marks when it is clicked.</summary>
    public enum IssuePlace
    {
        /// <summary>The level as a whole.</summary>
        Level,
        /// <summary>A cell of the picture: <see cref="IssueLocation.X"/>, <see cref="IssueLocation.Y"/>.</summary>
        Cell,
        /// <summary>A side of a cell (a road opening): the cell and <see cref="IssueLocation.Side"/>.</summary>
        Road,
        /// <summary>A tray crate: <see cref="IssueLocation.Column"/>, <see cref="IssueLocation.Row"/>.</summary>
        Crate,
        /// <summary>A palette color: <see cref="IssueLocation.Color"/>.</summary>
        Color,
        /// <summary>A setting: <see cref="IssueLocation.Setting"/>, the JSON name ("levelId", "bigTrucks", ...).</summary>
        Setting,
    }

    /// <summary>Where an issue is, in the editor's terms. <see cref="Stage"/> is the boss stage, or -1.</summary>
    public readonly struct IssueLocation : IEquatable<IssueLocation>
    {
        IssueLocation(IssuePlace place, int a, int b, Side side, string setting, int stage)
        {
            Place = place;
            this.a = a;
            this.b = b;
            Side = side;
            Setting = setting;
            Stage = stage;
        }

        readonly int a, b;

        public IssuePlace Place { get; }
        public int X => a;
        public int Y => b;
        public int Column => a;
        public int Row => b;
        public int Color => a;
        public Side Side { get; }
        public string Setting { get; }
        public int Stage { get; }

        public static readonly IssueLocation Level = new IssueLocation(IssuePlace.Level, -1, -1, default, null, -1);
        public static IssueLocation Cell(int x, int y) => new IssueLocation(IssuePlace.Cell, x, y, default, null, -1);
        public static IssueLocation Road(int x, int y, Side side) => new IssueLocation(IssuePlace.Road, x, y, side, null, -1);
        public static IssueLocation Crate(int column, int row) => new IssueLocation(IssuePlace.Crate, column, row, default, null, -1);
        public static IssueLocation OfColor(int color) => new IssueLocation(IssuePlace.Color, color, -1, default, null, -1);
        public static IssueLocation OfSetting(string name) => new IssueLocation(IssuePlace.Setting, -1, -1, default, name, -1);
        public IssueLocation InStage(int stage) => new IssueLocation(Place, a, b, Side, Setting, stage);

        public bool Equals(IssueLocation o) => Place == o.Place && a == o.a && b == o.b && Side == o.Side && Setting == o.Setting && Stage == o.Stage;
        public override bool Equals(object obj) => obj is IssueLocation o && Equals(o);
        public override int GetHashCode() => (((int)Place * 31 + a) * 31 + b) * 31 + Stage;

        public override string ToString()
        {
            string at = Place == IssuePlace.Cell ? $"cell ({X}, {Y})"
                : Place == IssuePlace.Road ? $"{SideJson.ToJson(Side)} side of cell ({X}, {Y})"
                : Place == IssuePlace.Crate ? $"crate {Row + 1} of column {Column + 1}"
                : Place == IssuePlace.Color ? $"color {Color}"
                : Place == IssuePlace.Setting ? Setting : "level";
            return Stage < 0 ? at : $"stage {Stage + 1}, {at}";
        }
    }

    /// <summary>One thing wrong (or worth knowing) about the level being edited, with where it is (Task 59).</summary>
    public sealed class DraftIssue
    {
        // The editor's own codes; the others are the validator's (IssueCodes).
        public const string NoPicture = "NO_PICTURE";
        public const string NoCubes = "NO_CUBES";
        public const string BadId = "BAD_ID";
        public const string NoTray = "NO_TRAY";
        /// <summary>Cubes no tray and no player can ever collect (<see cref="MechanicCheck"/>).</summary>
        public const string DeadEnd = "DEAD_END";

        public DraftIssue(bool isError, string code, string path, string message, IssueLocation location)
        {
            IsError = isError;
            Code = code;
            Path = path ?? "";
            Message = message;
            Location = location;
        }

        /// <summary>False: a warning, the level still plays.</summary>
        public bool IsError { get; }
        public string Code { get; }
        /// <summary>JSON Pointer into the level file, or "" (the editor's own issues).</summary>
        public string Path { get; }
        public string Message { get; }
        public IssueLocation Location { get; }

        public override string ToString() => $"{(IsError ? "error" : "warning")} {Code} at {Location}: {Message}";

        /// <summary>
        /// Where a validator path points in this level: a cell, a road, a crate, a color or a setting; the level itself when
        /// it names nothing smaller. Paths of things that are not there (an entry past the end) fall back to their setting.
        /// </summary>
        public static IssueLocation Locate(LevelDefinition level, string path)
        {
            string[] p = (path ?? "").Split('/'); // p[0] is ""
            if (level?.Picture == null || p.Length < 2) return IssueLocation.Level;
            IssueLocation Cell(int cell) => cell >= 0 && cell < level.Picture.Width * level.Picture.Height
                ? IssueLocation.Cell(cell % level.Picture.Width, cell / level.Picture.Width) : IssueLocation.OfSetting(p[Math.Min(2, p.Length - 1)]);
            int at = p.Length > 3 ? Index(p[3]) : -1, at4 = p.Length > 4 ? Index(p[4]) : -1;
            switch (p[1])
            {
                case "picture" when p.Length > 3 && p[2] == "cells": return Cell(at);
                case "picture" when p.Length > 3 && p[2] == "palette": return IssueLocation.OfColor(at);
                case "tray" when p.Length > 4 && at >= 0 && at4 >= 0: return IssueLocation.Crate(at, at4);
                case "rules" when p.Length > 4:
                    LevelRules r = level.Rules;
                    if (p[2] == Mechanics.MysteryName && Has(r?.Mystery?.Cubes, at4)) return Cell(r.Mystery.Cubes[at4].Cell);
                    if (p[2] == Mechanics.IceName && Has(r?.Ice?.Cubes, at4)) return Cell(r.Ice.Cubes[at4].Cell);
                    if (p[2] == Mechanics.StackedName && Has(r?.Stacked?.Cubes, at4)) return Cell(r.Stacked.Cubes[at4].Cell);
                    if (p[2] == Mechanics.KeysName && p[3] == "cubes" && Has(r?.Keys?.Cubes, at4)) return Cell(r.Keys.Cubes[at4].Cell);
                    if (p[2] == Mechanics.KeysName && p[3] == "locks" && Has(r?.Keys?.Locks, at4)) return Cell(r.Keys.Locks[at4].Cell);
                    if (p[2] == Mechanics.RoadsName && Has(r?.Roads?.Openings, at4))
                    {
                        RoadOpeningDefinition o = r.Roads.Openings[at4];
                        IssueLocation cell = Cell(o.Cell);
                        return cell.Place == IssuePlace.Cell ? IssueLocation.Road(cell.X, cell.Y, o.Side) : cell;
                    }
                    return IssueLocation.OfSetting(p[2]);
                case "rules": return IssueLocation.OfSetting(p.Length > 2 ? p[2] : "rules");
                default: return IssueLocation.OfSetting(p[1]);
            }
        }

        static bool Has<T>(T[] list, int k) where T : class => list != null && k >= 0 && k < list.Length && list[k] != null;

        static int Index(string s) => int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int k) ? k : -1;
    }

    public sealed partial class LevelDraft
    {
        /// <summary>
        /// Everything wrong with the level now, each with where it is, without playing it (fast enough for every change): the
        /// editor's own checks, the game's validator (errors and warnings) and the dead ends its mechanics leave. Whether the
        /// tray can be won is <see cref="LevelVerifier"/>'s question. Empty of errors: a file the game reads.
        /// </summary>
        public List<DraftIssue> Issues()
        {
            var issues = new List<DraftIssue>();
            void Error(string code, string message, IssueLocation at) => issues.Add(new DraftIssue(true, code, "", message, at));
            if (picture == null)
            {
                Error(DraftIssue.NoPicture, "no picture yet: import an image or a level", IssueLocation.Level);
                return issues;
            }
            if (!IsValidId(LevelId)) Error(DraftIssue.BadId, $"level id \"{LevelId}\" must be lower-case letters, digits, '-' or '_' (up to 64)", IssueLocation.OfSetting("levelId"));
            if (!IsValidId(ThemeId)) Error(DraftIssue.BadId, $"theme id \"{ThemeId}\" must be lower-case letters, digits, '-' or '_'", IssueLocation.OfSetting("themeId"));
            if (picture.Palette.Length == 0 || CubeCount == 0) Error(DraftIssue.NoCubes, "the picture has no cubes (every pixel was see-through?)", IssueLocation.OfSetting("picture"));
            if (issues.Count == 0)
            {
                LevelDefinition level = ToDefinition();
                LevelReadResult read = LevelValidator.Validate(level);
                foreach (LevelIssue e in read.Errors) issues.Add(new DraftIssue(true, e.Code, e.Path, e.Message, DraftIssue.Locate(level, e.Path)));
                foreach (LevelIssue w in read.Warnings) issues.Add(new DraftIssue(false, w.Code, w.Path, w.Message, DraftIssue.Locate(level, w.Path)));
                if (read.Ok && HasMechanics)
                {
                    MechanicCheck.Result dead = MechanicCheck.Analyze(level);
                    if (!dead.AllClear)
                        Error(DraftIssue.DeadEnd, $"{dead.Stranded} cubes can never be collected, whatever the tray", dead.FirstStranded >= 0
                            ? IssueLocation.Cell(dead.FirstStranded % picture.Width, dead.FirstStranded / picture.Width) : IssueLocation.Level);
                }
            }
            if (!IsGenerated) Error(DraftIssue.NoTray, "no tray yet: generate one", IssueLocation.OfSetting("tray"));
            return issues;
        }
    }
}
