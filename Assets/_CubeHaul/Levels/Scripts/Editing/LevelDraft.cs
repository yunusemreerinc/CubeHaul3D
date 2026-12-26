using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using CubeHaul.Domain;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;

namespace CubeHaul.Levels.Editing
{
    /// <summary>
    /// A level being made in the level editor (Task 21, docs/LEVEL_EDITOR.md), engine-free: everything the Unity
    /// window does goes through here, on the same algorithms the game and the tools use. A PNG becomes a small picture
    /// (<see cref="ImageScaler"/>, then cube-hunt's quantizer <see cref="ImageQuantizer"/>); its cells and colors can be
    /// edited; the level's settings (edges, slots, seed, shuffle, target win rate, columns) feed the generator
    /// (<see cref="LevelBaker"/>, the C# port of cube-hunt's buildLevel); <see cref="GreedySolver"/> (solveGreedy) checks
    /// it can be solved and <see cref="RandomPlayer"/> (randomWinRate) estimates how hard it is; JSON goes through
    /// <see cref="LevelDefinitionWriter"/> / <see cref="LevelDefinitionReader"/>, so what it writes is a level file the
    /// game reads. Any change to the picture or the settings drops the generated tray: a level is playable only once
    /// it is generated again. A tray made or changed by hand (Task 59, LevelDraft.Tray.cs) is the author's: it is kept, and what
    /// no longer adds up is listed in <see cref="Issues"/>.
    /// </summary>
    public sealed partial class LevelDraft
    {
        public const int DefaultMaxSide = 32;
        public const int DefaultMaxColors = 6;
        static readonly Regex Id = new Regex(@"^[a-z0-9][a-z0-9_-]{0,63}\z", RegexOptions.CultureInvariant);
        static readonly Regex HexColor = new Regex(@"^#[0-9a-fA-F]{6}\z", RegexOptions.CultureInvariant);

        byte[] source;
        int sourceWidth, sourceHeight;
        bool sourceBottomUp;
        PictureDefinition picture;
        OpenEdges edges = OpenEdges.All;
        int slotCount = 5;
        GenerationSettings generation = new GenerationSettings { Seed = 1, Shuffle = 0.2, TargetWinRate = 1, Columns = GenerationSettings.DefaultColumns, BigChance = GenerationSettings.DefaultBigChance, Candidates = GenerationSettings.DefaultCandidates };
        /// <summary>Mystery cubes (Task 42), in the order they were marked.</summary>
        readonly List<MysteryCubeDefinition> mystery = new List<MysteryCubeDefinition>();
        /// <summary>Iced cubes (Task 43), in the order they were marked.</summary>
        readonly List<IceCubeDefinition> ice = new List<IceCubeDefinition>();
        /// <summary>Key cubes (Task 44), in the order they were marked.</summary>
        readonly List<KeyCubeDefinition> keyCubes = new List<KeyCubeDefinition>();
        /// <summary>Locks (Task 44): on a cube a locked cube, on an empty cell a gate; in the order they were marked.</summary>
        readonly List<LockDefinition> locks = new List<LockDefinition>();
        /// <summary>Cubes under other cubes (Task 46), in the order they were put.</summary>
        readonly List<StackedCubeDefinition> stacked = new List<StackedCubeDefinition>();
        /// <summary>Road openings (Task 47), in the order they open on a tie (the level's order).</summary>
        readonly List<RoadOpeningDefinition> roads = new List<RoadOpeningDefinition>();
        /// <summary>Cubes a truck hauls in one trip (Task 48): 1 is the classic game, 2 to 4 big trucks.</summary>
        int cargoCapacity = 1;
        /// <summary>The challenge budget and tactics (Task 49), or null: a normal level.</summary>
        ChallengeRules challenge;
        /// <summary>What a level file held that the editor does not edit; written back as it was.</summary>
        string schemaUri;
        Json.JsonValue extensions;
        /// <summary>
        /// Are the generation settings part of the level? Not for a file that had a tray and no settings, until they are
        /// used: opening and saving such a file changes nothing in it.
        /// </summary>
        bool writesGeneration = true;
        static readonly Regex KeyName = new Regex(@"^[a-z][a-z0-9-]{0,31}\z", RegexOptions.CultureInvariant);

        public string LevelId { get; set; } = "my-level";
        public string ThemeId { get; set; } = "default";
        public string Name { get; set; } = "My Level";

        /// <summary>The picture (a copy is handed out; edit it through the methods here).</summary>
        public PictureDefinition Picture => picture?.DeepCopy();
        public int Width => picture?.Width ?? 0;
        public int Height => picture?.Height ?? 0;
        public IReadOnlyList<string> Palette => picture?.Palette ?? new string[0];
        public int CubeCount => picture?.CubeCount ?? 0;

        /// <summary>The generated tray and difficulty, or null until <see cref="Generate"/> (and after any change).</summary>
        public TrayDefinition Tray { get; private set; }
        public DifficultyMetadata Difficulty { get; private set; }
        /// <summary>How the generator got its tray (verified solvable or not, candidates tried), or null.</summary>
        public BuildResult LastBuild { get; private set; }
        public bool IsGenerated => Tray != null;
        public bool HasSource => source != null;
        /// <summary>Bumped on every change (the window redraws and drops stale results on it).</summary>
        public int Version { get; private set; }

        public OpenEdges Edges
        {
            get => edges;
            set
            {
                if (edges == value) return;
                edges = value;
                PlayChanged();
            }
        }

        public int SlotCount
        {
            get => slotCount;
            set
            {
                int v = Math.Max(LevelValidator.MinSlots, Math.Min(LevelValidator.MaxSlots, value));
                if (slotCount == v) return;
                slotCount = v;
                PlayChanged();
            }
        }

        public int Seed
        {
            get => generation.Seed;
            set { if (generation.Seed != value) { generation.Seed = value; GeneratorChanged(); } }
        }

        public double Shuffle
        {
            get => generation.Shuffle;
            set { double v = Math.Max(0, Math.Min(LevelValidator.MaxShuffle, value)); if (generation.Shuffle != v) { generation.Shuffle = v; GeneratorChanged(); } }
        }

        // A setting the file leaves out has its default: setting it to that is no change (the window only showing it is not one).
        public double TargetWinRate
        {
            get => generation.TargetWinRate ?? GenerationSettings.DefaultTargetWinRate;
            set { double v = Math.Max(0, Math.Min(1, value)); if (TargetWinRate != v) { generation.TargetWinRate = v; GeneratorChanged(); } }
        }

        /// <summary>The generator's tray columns. A tray made by hand has the columns it has: they are changed there, not here.</summary>
        public int Columns
        {
            get => generation.Columns ?? GenerationSettings.DefaultColumns;
            set { int v = Math.Max(LevelValidator.MinColumns, Math.Min(LevelValidator.MaxColumns, value)); if (Columns != v && !TrayIsHandMade) { generation.Columns = v; GeneratorChanged(); } }
        }

        public int Candidates
        {
            get => generation.Candidates ?? GenerationSettings.DefaultCandidates;
            set { int v = Math.Max(LevelValidator.MinCandidates, Math.Min(LevelValidator.MaxCandidates, value)); if (Candidates != v) { generation.Candidates = v; GeneratorChanged(); } }
        }

        // ---- Making a draft ----

        /// <summary>
        /// A draft from an image: shrunk so its longer side is <paramref name="maxSide"/> cells, then at most
        /// <paramref name="maxColors"/> colors; pixels below <paramref name="alphaThreshold"/> are empty cells.
        /// <paramref name="bottomUp"/>: the pixels' row 0 is the image's bottom (Unity's Texture2D).
        /// </summary>
        public static LevelDraft FromImage(byte[] rgba, int width, int height, bool bottomUp, string name,
            int maxSide = DefaultMaxSide, int maxColors = DefaultMaxColors, int alphaThreshold = ImageQuantizer.DefaultAlphaThreshold)
        {
            if (rgba == null) throw new ArgumentNullException(nameof(rgba));
            var draft = new LevelDraft { source = (byte[])rgba.Clone(), sourceWidth = width, sourceHeight = height, sourceBottomUp = bottomUp };
            draft.Name = string.IsNullOrWhiteSpace(name) ? "My Level" : name.Trim();
            draft.LevelId = IdFrom(draft.Name);
            draft.Requantize(maxSide, maxColors, alphaThreshold);
            return draft;
        }

        /// <summary>
        /// Gives a draft (read back from JSON, say) its source image again, without reading it: the picture and its
        /// edits stay; <see cref="Requantize"/> can then read the image anew.
        /// </summary>
        public void AttachSource(byte[] rgba, int width, int height, bool bottomUp)
        {
            if (rgba == null) throw new ArgumentNullException(nameof(rgba));
            if (width < 1 || height < 1 || rgba.Length < width * height * 4) throw new ArgumentException("rgba must hold width x height pixels", nameof(rgba));
            source = (byte[])rgba.Clone();
            sourceWidth = width;
            sourceHeight = height;
            sourceBottomUp = bottomUp;
        }

        /// <summary>The image again, at another size or color count (the cell edits are replaced).</summary>
        public void Requantize(int maxSide, int maxColors, int alphaThreshold = ImageQuantizer.DefaultAlphaThreshold)
        {
            if (source == null) throw new InvalidOperationException("no image to read again");
            maxSide = Math.Max(ImageScaler.MinSide, Math.Min(LevelValidator.MaxSide, maxSide));
            maxColors = Math.Max(1, Math.Min(LevelValidator.MaxPalette, maxColors));
            (int w, int h) = ImageScaler.GridSize(sourceWidth, sourceHeight, maxSide);
            byte[] small = ImageScaler.Resize(source, sourceWidth, sourceHeight, w, h, sourceBottomUp);
            picture = ImageQuantizer.Quantize(small, w, h, maxColors, alphaThreshold);
            mystery.Clear(); // a new picture: the old cells mean nothing on it
            ice.Clear();
            keyCubes.Clear();
            locks.Clear();
            stacked.Clear();
            roads.Clear();
            DropTray(); // a tray made by hand too: its colors were the old picture's
        }

        /// <summary>A draft of an existing level (its tray and difficulty kept while nothing changes).</summary>
        public static LevelDraft FromDefinition(LevelDefinition level)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            var draft = new LevelDraft
            {
                LevelId = level.LevelId,
                ThemeId = string.IsNullOrEmpty(level.ThemeId) ? "default" : level.ThemeId,
                Name = level.Name,
                picture = level.Picture.DeepCopy(),
                edges = level.Edges,
                slotCount = level.SlotCount,
                schemaUri = level.SchemaUri,
                extensions = level.Extensions,
                writesGeneration = level.Generation != null || level.Tray == null,
            };
            if (level.Generation != null) draft.generation = level.Generation.DeepCopy();
            // A tray written by hand with no generation settings (a multi-color tray, Task 45): the settings written back
            // keep its column count, so the level stays valid (S3).
            else if (level.Tray?.Columns != null)
                draft.generation.Columns = Math.Max(LevelValidator.MinColumns, Math.Min(LevelValidator.MaxColumns, level.Tray.Columns.Length));
            if (level.Rules != null && level.Rules.Has(Mechanics.MysteryName) && level.Rules.Mystery?.Cubes != null)
                foreach (MysteryCubeDefinition m in level.Rules.Mystery.Cubes)
                    if (m != null) draft.mystery.Add(m.DeepCopy());
            if (level.Rules != null && level.Rules.Has(Mechanics.IceName) && level.Rules.Ice?.Cubes != null)
                foreach (IceCubeDefinition c in level.Rules.Ice.Cubes)
                    if (c != null) draft.ice.Add(c.DeepCopy());
            if (level.Rules != null && level.Rules.Has(Mechanics.KeysName) && level.Rules.Keys != null)
            {
                if (level.Rules.Keys.Cubes != null)
                    foreach (KeyCubeDefinition k in level.Rules.Keys.Cubes)
                        if (k != null) draft.keyCubes.Add(k.DeepCopy());
                if (level.Rules.Keys.Locks != null)
                    foreach (LockDefinition l in level.Rules.Keys.Locks)
                        if (l != null) draft.locks.Add(l.DeepCopy());
            }
            if (level.Rules != null && level.Rules.Has(Mechanics.StackedName) && level.Rules.Stacked?.Cubes != null)
                foreach (StackedCubeDefinition c in level.Rules.Stacked.Cubes)
                    if (c != null) draft.stacked.Add(c.DeepCopy());
            if (level.Rules != null && level.Rules.Has(Mechanics.RoadsName) && level.Rules.Roads?.Openings != null)
                foreach (RoadOpeningDefinition o in level.Rules.Roads.Openings)
                    if (o != null) draft.roads.Add(o.DeepCopy());
            draft.cargoCapacity = level.CargoCapacity();
            draft.challenge = level.Challenge()?.DeepCopy();
            draft.Tray = level.Tray?.DeepCopy();
            draft.Difficulty = level.DifficultyMetadata?.DeepCopy();
            // The generator did not make a tray it could not make again: no settings, or crates and cubes it does not know.
            draft.TrayIsHandMade = draft.Tray != null && (level.Generation == null || draft.HasMultiColor || draft.HasStacked);
            return draft;
        }

        /// <summary>Reads a level file's JSON: a draft, or null and the reasons.</summary>
        public static LevelDraft FromJson(string text, out IReadOnlyList<LevelIssue> errors)
        {
            LevelReadResult r = LevelDefinitionReader.Read(text ?? "");
            errors = r.Errors;
            return r.Ok ? FromDefinition(r.Level) : null;
        }

        /// <summary>
        /// A draft the editor put aside itself (<see cref="ToJson"/>), back as it was with whatever is still wrong with it: a
        /// tray half made is not lost when the scripts reload. Null when it is no level at all. Files go through <see cref="FromJson"/>.
        /// </summary>
        public static LevelDraft Reopen(string text)
        {
            try
            {
                LevelDefinition level = LevelValidator.BuildUnchecked(Json.JsonParser.Parse(text ?? ""));
                return level?.Picture?.Cells == null ? null : FromDefinition(level);
            }
            catch (Json.JsonParseException)
            {
                return null;
            }
        }

        /// <summary>A level id from a name: lower case letters and digits, other runs of characters as one dash.</summary>
        public static string IdFrom(string name)
        {
            var sb = new System.Text.StringBuilder();
            foreach (char ch in (name ?? "").ToLowerInvariant())
            {
                if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9')) sb.Append(ch);
                else if (sb.Length > 0 && sb[sb.Length - 1] != '-') sb.Append('-');
            }
            string id = sb.ToString().Trim('-');
            if (id.Length > 64) id = id.Substring(0, 64).Trim('-');
            return id.Length == 0 ? "my-level" : id;
        }

        public static bool IsValidId(string id) => id != null && Id.IsMatch(id);

        /// <summary>A palette color: #rrggbb.</summary>
        public static bool IsColor(string hex) => hex != null && HexColor.IsMatch(hex);

        // ---- Editing the picture ----

        /// <summary>Paints a cell (a palette index, or -1 to empty it). False if nothing changed.</summary>
        public bool SetCell(int x, int y, int color)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return false;
            if (color < Cells.Empty || color >= picture.Palette.Length) return false;
            int i = y * picture.Width + x;
            if (picture.Cells[i] == color) return false;
            picture.Cells[i] = color;
            if (color == Cells.Empty)
            {
                // No cube, no mystery, no ice, no key and nothing under it; a lock stays, as a gate (Task 44).
                mystery.RemoveAll(m => m.Cell == i);
                ice.RemoveAll(c => c.Cell == i);
                keyCubes.RemoveAll(k => k.Cell == i);
                stacked.RemoveAll(c => c.Cell == i);
            }
            PlayChanged();
            return true;
        }

        // ---- Mystery cubes (Task 42, docs/MECHANICS.md) ----

        /// <summary>The mystery cubes marked so far (copies), in order.</summary>
        public IReadOnlyList<MysteryCubeDefinition> MysteryCubes => mystery.Select(m => m.DeepCopy()).ToList();

        /// <summary>Has the level any mystery cube (it is then written as schema version 2)?</summary>
        public bool HasMystery => mystery.Count > 0;

        /// <summary>How this cell's cube is revealed, or <see cref="MysteryReveal.None"/> if it is not a mystery cube.</summary>
        public MysteryReveal MysteryAt(int x, int y)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return MysteryReveal.None;
            int i = y * picture.Width + x;
            return mystery.Find(m => m.Cell == i)?.Reveal ?? MysteryReveal.None;
        }

        /// <summary>
        /// Makes a cube a mystery cube revealed by <paramref name="reveal"/> (Exposed or NeighborCollected), or an ordinary
        /// cube again (<see cref="MysteryReveal.None"/>). Only cubes can be: false for an empty cell, an unknown rule, or no
        /// change. The tray stays (the cubes and their colors do not change), but its difficulty is dropped: it was measured
        /// without this rule. Whether the level can still be finished, and solved with its tray, is in <see cref="Problems"/>.
        /// </summary>
        public bool SetMystery(int x, int y, MysteryReveal reveal)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return false;
            if (reveal != MysteryReveal.None && !CanAdd(Mechanics.MysteryName)) return false; // not combined yet (docs/MECHANICS.md)
            if (reveal != MysteryReveal.None && reveal != MysteryReveal.Exposed && reveal != MysteryReveal.NeighborCollected) return false;
            int i = y * picture.Width + x;
            if (picture.Cells[i] == Cells.Empty) return false;
            MysteryCubeDefinition now = mystery.Find(m => m.Cell == i);
            if (reveal == MysteryReveal.None)
            {
                if (now == null) return false;
                mystery.Remove(now);
            }
            else if (now == null) mystery.Add(new MysteryCubeDefinition(i, reveal));
            else if (now.Reveal == reveal) return false;
            else now.Reveal = reveal;
            Difficulty = null;
            LastBuild = null;
            Version++;
            return true;
        }

        // ---- Iced cubes (Task 43, docs/MECHANICS.md) ----

        /// <summary>The iced cubes marked so far (copies), in order.</summary>
        public IReadOnlyList<IceCubeDefinition> IceCubes => ice.Select(c => c.DeepCopy()).ToList();

        /// <summary>Has the level any iced cube (it is then written as schema version 2)?</summary>
        public bool HasIce => ice.Count > 0;

        /// <summary>
        /// Has the tray a multi-color crate (Task 45)? Such a tray comes from a level file (the generator makes classic
        /// crates only); it is kept as it is, and generating again refuses rather than replace it.
        /// </summary>
        public bool HasMultiColor => Tray != null && Tray.HasMultiColor;

        /// <summary>Has the level any mechanic (mystery, ice, keys, multi-color crates, stacked cubes, road openings, big trucks or a challenge)?</summary>
        public bool HasMechanics => ActiveMechanics.Count > 0;

        /// <summary>The mechanics the level uses, by JSON name, in the order of <see cref="Mechanics.All"/>.</summary>
        public IReadOnlyList<string> ActiveMechanics
        {
            get
            {
                var list = new List<string>();
                if (HasMystery) list.Add(Mechanics.MysteryName);
                if (HasIce) list.Add(Mechanics.IceName);
                if (HasKeys) list.Add(Mechanics.KeysName);
                if (HasMultiColor) list.Add(Mechanics.MultiColorName);
                if (HasStacked) list.Add(Mechanics.StackedName);
                if (HasRoads) list.Add(Mechanics.RoadsName);
                if (HasBigTrucks) list.Add(Mechanics.BigTrucksName);
                if (HasChallenge) list.Add(Mechanics.ChallengeName);
                return list;
            }
        }

        /// <summary>
        /// The mechanic already in the level that <paramref name="mechanic"/> does not combine with
        /// (<see cref="Mechanics.CanCombine"/>), or null when it can be added.
        /// </summary>
        public string BlockedBy(string mechanic)
        {
            foreach (string active in ActiveMechanics)
                if (active != mechanic && !Mechanics.CanCombine(active, mechanic)) return active;
            return null;
        }

        /// <summary>May this mechanic be added to the level as it is?</summary>
        public bool CanAdd(string mechanic) => BlockedBy(mechanic) == null;

        /// <summary>This cell's cube's layers of ice (0 = not iced).</summary>
        public int IceAt(int x, int y)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return 0;
            int i = y * picture.Width + x;
            return ice.Find(c => c.Cell == i)?.Layers ?? 0;
        }

        /// <summary>
        /// Ices a cube under 1 to 3 layers, or frees it (0). Only cubes can be, and not in a level with mystery cubes (the
        /// two are not combined yet): false then, or for a layer count outside 0..3, or no change. The tray stays, its
        /// difficulty is dropped, as with <see cref="SetMystery"/>. Whether the ice can ever melt is in <see cref="Problems"/>.
        /// </summary>
        public bool SetIce(int x, int y, int layers)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return false;
            if (layers < 0 || layers > IceCube.MaxLayers) return false;
            if (layers > 0 && !CanAdd(Mechanics.IceName)) return false;
            int i = y * picture.Width + x;
            if (picture.Cells[i] == Cells.Empty) return false;
            IceCubeDefinition now = ice.Find(c => c.Cell == i);
            if (layers == 0)
            {
                if (now == null) return false;
                ice.Remove(now);
            }
            else if (now == null) ice.Add(new IceCubeDefinition(i, layers));
            else if (now.Layers == layers) return false;
            else now.Layers = layers;
            Difficulty = null;
            LastBuild = null;
            Version++;
            return true;
        }

        // ---- Keys and locks (Task 44, docs/MECHANICS.md) ----

        /// <summary>The key cubes marked so far (copies), in order.</summary>
        public IReadOnlyList<KeyCubeDefinition> KeyCubes => keyCubes.Select(k => k.DeepCopy()).ToList();

        /// <summary>The locks marked so far (copies), in order.</summary>
        public IReadOnlyList<LockDefinition> Locks => locks.Select(l => l.DeepCopy()).ToList();

        /// <summary>Has the level any key cube or lock (it is then written as schema version 2)?</summary>
        public bool HasKeys => keyCubes.Count > 0 || locks.Count > 0;

        /// <summary>A key's name: a lowercase letter, then up to 31 lowercase letters, digits or '-'.</summary>
        public static bool IsKeyName(string key) => key != null && KeyName.IsMatch(key);

        /// <summary>The key this cell's cube holds, or null.</summary>
        public string KeyAt(int x, int y)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return null;
            int i = y * picture.Width + x;
            return keyCubes.Find(k => k.Cell == i)?.Key;
        }

        /// <summary>The key of the lock on this cell (a locked cube, or a gate on an empty cell), or null.</summary>
        public string LockAt(int x, int y)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return null;
            int i = y * picture.Width + x;
            return locks.Find(l => l.Cell == i)?.Key;
        }

        /// <summary>
        /// Gives a cube the key <paramref name="key"/>, or takes its key away (null). Only cubes can hold one, each key by one
        /// cube only, and not in a level with mystery or iced cubes (not combined yet): false then, for a name that is not a
        /// key name, or no change. The tray stays, its difficulty is dropped, as with <see cref="SetIce"/>.
        /// </summary>
        public bool SetKey(int x, int y, string key)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return false;
            if (key != null && (!IsKeyName(key) || !CanAdd(Mechanics.KeysName))) return false;
            int i = y * picture.Width + x;
            if (picture.Cells[i] == Cells.Empty) return false;
            KeyCubeDefinition now = keyCubes.Find(k => k.Cell == i);
            if (key == null)
            {
                if (now == null) return false;
                keyCubes.Remove(now);
            }
            else if (keyCubes.Exists(k => k.Cell != i && k.Key == key)) return false;
            else if (now == null) keyCubes.Add(new KeyCubeDefinition(i, key));
            else if (now.Key == key) return false;
            else now.Key = key;
            Changed();
            return true;
        }

        /// <summary>
        /// Locks a cell with the key <paramref name="key"/> (a cube: a locked cube; an empty cell: a gate), or unlocks it
        /// (null). Not in a level with mystery or iced cubes: false then, for a name that is not a key name, or no change.
        /// A key no cube holds yet, or a lock that can never open, is in <see cref="Problems"/>.
        /// </summary>
        public bool SetLock(int x, int y, string key)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return false;
            if (key != null && (!IsKeyName(key) || !CanAdd(Mechanics.KeysName))) return false;
            int i = y * picture.Width + x;
            LockDefinition now = locks.Find(l => l.Cell == i);
            if (key == null)
            {
                if (now == null) return false;
                locks.Remove(now);
            }
            else if (now == null) locks.Add(new LockDefinition(i, key));
            else if (now.Key == key) return false;
            else now.Key = key;
            Changed();
            return true;
        }

        // ---- Big trucks (Task 48, docs/MECHANICS.md) ----

        /// <summary>Cubes a truck hauls in one trip: 1 (classic) unless big trucks are on.</summary>
        public int CargoCapacity => cargoCapacity;

        /// <summary>Has the level big trucks (it is then written as schema version 2)?</summary>
        public bool HasBigTrucks => cargoCapacity > 1;

        /// <summary>
        /// Sets the trucks' cargo capacity: 1 turns big trucks off, 2 to 4 on. Not in a level with another mechanic (not
        /// combined yet): false then, for a capacity out of range, or no change. The cubes do not change, so the tray stays;
        /// its difficulty is dropped (the same tray plays differently with bigger trucks).
        /// </summary>
        public bool SetCargoCapacity(int capacity)
        {
            if (picture == null || capacity < 1 || capacity > BigTruckRules.MaxCargoCapacity || capacity == cargoCapacity) return false;
            if (capacity > 1 && !CanAdd(Mechanics.BigTrucksName)) return false;
            cargoCapacity = capacity;
            Difficulty = null;
            LastBuild = null;
            Version++;
            return true;
        }

        // ---- Challenge budget (Task 49, docs/CHALLENGE.md) ----

        /// <summary>The challenge (a copy), or null: a normal level.</summary>
        public ChallengeRules Challenge => challenge?.DeepCopy();

        /// <summary>Is the level a challenge (it is then written as schema version 2)?</summary>
        public bool HasChallenge => challenge != null;

        /// <summary>
        /// Makes the level a challenge: a budget of 0 to 99 tactic points and the tactics allowed, each with a cost of 1 to
        /// 99 (an unknown tactic is refused). Not in a level with another mechanic (not combined yet): false then, or for
        /// anything out of range. The game itself does not change, so the tray and its difficulty stay.
        /// </summary>
        public bool SetChallenge(int budget, IEnumerable<KeyValuePair<string, int>> actions)
        {
            if (picture == null || budget < ChallengeRules.MinBudget || budget > ChallengeRules.MaxBudget) return false;
            if (!CanAdd(Mechanics.ChallengeName)) return false;
            var rules = new ChallengeRules { Budget = budget };
            if (actions != null)
                foreach (KeyValuePair<string, int> a in actions)
                {
                    if (!ChallengeActions.IsKnown(a.Key) || a.Value < ChallengeRules.MinCost || a.Value > ChallengeRules.MaxCost) return false;
                    rules.Actions[a.Key] = a.Value;
                }
            challenge = rules;
            Version++;
            return true;
        }

        /// <summary>Back to a normal level. False if it was not a challenge.</summary>
        public bool ClearChallenge()
        {
            if (challenge == null) return false;
            challenge = null;
            Version++;
            return true;
        }

        // ---- Stacked cubes (Task 46, docs/MECHANICS.md) ----

        /// <summary>The cubes put under others so far (copies), in order.</summary>
        public IReadOnlyList<StackedCubeDefinition> StackedCubes => stacked.Select(c => c.DeepCopy()).ToList();

        /// <summary>Has the level any cube under another (it is then written as schema version 2)?</summary>
        public bool HasStacked => stacked.Count > 0;

        /// <summary>The color of the cube under this cell's cube, or -1 (none).</summary>
        public int UnderAt(int x, int y)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return Cells.Empty;
            int i = y * picture.Width + x;
            return stacked.Find(c => c.Cell == i)?.Color ?? Cells.Empty;
        }

        /// <summary>
        /// Puts a cube of palette color <paramref name="color"/> under this cell's cube (the picture's cube is then the top
        /// one), or takes it away (-1). Only under a cube, one per cell, and not in a level with mystery, iced or locked
        /// cubes (not combined yet): false then, for a color outside the palette, or no change. The cubes change, so the
        /// tray no longer adds up: it stays as it is (the generator does not count stacked cubes; such a tray is written by
        /// hand) and <see cref="Problems"/> says what it is short of; its difficulty is dropped.
        /// </summary>
        public bool SetUnder(int x, int y, int color)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return false;
            if (color < Cells.Empty || color >= picture.Palette.Length) return false;
            if (color != Cells.Empty && !CanAdd(Mechanics.StackedName)) return false;
            int i = y * picture.Width + x;
            if (picture.Cells[i] == Cells.Empty) return false;
            StackedCubeDefinition now = stacked.Find(c => c.Cell == i);
            if (color == Cells.Empty)
            {
                if (now == null) return false;
                stacked.Remove(now);
            }
            else if (now == null) stacked.Add(new StackedCubeDefinition(i, color));
            else if (now.Color == color) return false;
            else now.Color = color;
            Changed();
            return true;
        }

        // ---- Road openings (Task 47, docs/ROADS.md): they combine with keys ----

        /// <summary>The road openings so far (copies), in order.</summary>
        public IReadOnlyList<RoadOpeningDefinition> RoadOpenings => roads.Select(o => o.DeepCopy()).ToList();

        /// <summary>Has the level any road opening (it is then written as schema version 2)?</summary>
        public bool HasRoads => roads.Count > 0;

        /// <summary>The opening on this side of this cell, or null (a copy).</summary>
        public RoadOpeningDefinition RoadAt(int x, int y, Side side)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return null;
            int i = y * picture.Width + x;
            return roads.Find(o => o.Cell == i && o.Side == side)?.DeepCopy();
        }

        /// <summary>
        /// Makes the <paramref name="side"/> side of the boundary cell (x, y) a road opening: walled at the start, open for
        /// good once the cube in (<paramref name="collectX"/>, <paramref name="collectY"/>) is collected. Replaces the
        /// condition of an opening already there. Only on the picture's edge on that side, not on an edge open from the
        /// start, only for a cube, and not in a level with mystery, iced or stacked cubes (keys are fine): false then, or for no
        /// change. The tray stays, its difficulty is dropped. An opening that can never open is in <see cref="Problems"/>.
        /// </summary>
        public bool SetRoadOnCollect(int x, int y, Side side, int collectX, int collectY)
        {
            if (picture == null || collectX < 0 || collectY < 0 || collectX >= picture.Width || collectY >= picture.Height) return false;
            int c = collectY * picture.Width + collectX;
            if (picture.Cells[c] == Cells.Empty) return false;
            return SetRoad(x, y, side, c, null);
        }

        /// <summary>As <see cref="SetRoadOnCollect"/>, opened instead by earning key <paramref name="key"/> (a key name).</summary>
        public bool SetRoadOnKey(int x, int y, Side side, string key) => IsKeyName(key) && SetRoad(x, y, side, null, key);

        /// <summary>Walls this side of this cell for good again (no opening). False if there was none.</summary>
        public bool ClearRoad(int x, int y, Side side)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return false;
            int i = y * picture.Width + x;
            if (roads.RemoveAll(o => o.Cell == i && o.Side == side) == 0) return false;
            Changed();
            return true;
        }

        bool SetRoad(int x, int y, Side side, int? collect, string key)
        {
            if (picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height) return false;
            if (!CanAdd(Mechanics.RoadsName)) return false; // combined with keys only (docs/MECHANICS.md)
            bool onEdge = side == Side.Top ? y == 0 : side == Side.Bottom ? y == picture.Height - 1 : side == Side.Left ? x == 0 : x == picture.Width - 1;
            bool openAlready = side == Side.Bottom || (side == Side.Top ? edges == OpenEdges.All : edges != OpenEdges.Bottom);
            if (!onEdge || openAlready) return false;
            int i = y * picture.Width + x;
            RoadOpeningDefinition now = roads.Find(o => o.Cell == i && o.Side == side);
            if (now == null) roads.Add(new RoadOpeningDefinition(i, side, collect, key));
            else if (now.Collect == collect && now.Key == key) return false;
            else
            {
                now.Collect = collect;
                now.Key = key;
            }
            Changed();
            return true;
        }

        /// <summary>A rule changed, not the cubes: the tray stays, but its difficulty was measured without the change.</summary>
        void Changed()
        {
            Difficulty = null;
            LastBuild = null;
            Version++;
        }

        public int CellAt(int x, int y) => picture == null || x < 0 || y < 0 || x >= picture.Width || y >= picture.Height ? Cells.Empty : picture.Cells[y * picture.Width + x];

        /// <summary>Changes a palette color (#rrggbb). False if it is not a color or nothing changed.</summary>
        public bool SetPaletteColor(int index, string hex)
        {
            if (picture == null || index < 0 || index >= picture.Palette.Length || !IsColor(hex)) return false;
            hex = hex.ToLowerInvariant();
            if (picture.Palette[index] == hex) return false;
            picture.Palette[index] = hex;
            PlayChanged();
            return true;
        }

        /// <summary>Adds a color to the palette; its index, or -1 (not a color, or the palette is full).</summary>
        public int AddColor(string hex)
        {
            if (picture == null || !IsColor(hex) || picture.Palette.Length >= LevelValidator.MaxPalette) return -1;
            picture.Palette = picture.Palette.Concat(new[] { hex.ToLowerInvariant() }).ToArray();
            PlayChanged();
            return picture.Palette.Length - 1;
        }

        /// <summary>Paints every cube of color <paramref name="from"/> in <paramref name="into"/> and drops <paramref name="from"/>.</summary>
        public bool MergeColor(int from, int into)
        {
            if (picture == null || from == into || from < 0 || into < 0 || from >= picture.Palette.Length || into >= picture.Palette.Length) return false;
            for (int i = 0; i < picture.Cells.Length; i++)
                if (picture.Cells[i] == from) picture.Cells[i] = into;
            foreach (StackedCubeDefinition c in stacked)
                if (c.Color == from) c.Color = into;
            if (TrayIsHandMade) RecolorTray(c => c == from ? into : c);
            RemoveColor(from);
            PlayChanged();
            return true;
        }

        /// <summary>Drops the colors no cell uses (the others renumbered in order). How many were dropped.</summary>
        public int RemoveUnusedColors()
        {
            if (picture == null) return 0;
            int removed = 0;
            for (int c = picture.Palette.Length - 1; c >= 0; c--)
                // A crate made by hand still carries the color: dropping it would break the crate.
                if (!picture.Cells.Contains(c) && !stacked.Exists(s => s.Color == c) && !(TrayIsHandMade && Tray.TrucksOf(c) > 0))
                {
                    RemoveColor(c);
                    removed++;
                }
            if (removed > 0) PlayChanged();
            return removed;
        }

        void RemoveColor(int color)
        {
            picture.Palette = picture.Palette.Where((_, k) => k != color).ToArray();
            for (int i = 0; i < picture.Cells.Length; i++)
                if (picture.Cells[i] > color) picture.Cells[i]--;
            foreach (StackedCubeDefinition c in stacked)
                if (c.Color > color) c.Color--;
            if (TrayIsHandMade) RecolorTray(c => c > color ? c - 1 : c);
        }

        // ---- The level ----

        /// <summary>The level as it stands: with its tray and difficulty once generated, with its generation settings always.</summary>
        public LevelDefinition ToDefinition()
        {
            if (picture == null) throw new InvalidOperationException("no picture yet: import an image or a level");
            return new LevelDefinition
            {
                SchemaUri = SchemaFor(HasMechanics),
                // Mechanics need schema version 2 and its rules (Tasks 42–48); a classic level stays version 1.
                SchemaVersion = HasMechanics ? LevelDefinition.MechanicsSchemaVersion : LevelDefinition.CurrentSchemaVersion,
                LevelId = LevelId,
                ThemeId = ThemeId,
                Name = Name,
                Picture = picture.DeepCopy(),
                Edges = edges,
                SlotCount = slotCount,
                Rules = Rules(),
                Generation = writesGeneration ? generation.DeepCopy() : null,
                Tray = Tray?.DeepCopy(),
                DifficultyMetadata = Difficulty?.DeepCopy(),
                Extensions = extensions,
            };
        }

        /// <summary>The level's rules: every mechanic it uses with its data, or null for a classic level.</summary>
        LevelRules Rules()
        {
            IReadOnlyList<string> active = ActiveMechanics;
            if (active.Count == 0) return null;
            return new LevelRules
            {
                Mechanics = active.ToArray(),
                Mystery = HasMystery ? new MysteryRules(mystery.ToArray()) : null,
                Ice = HasIce ? new IceRules(ice.ToArray()) : null,
                Keys = HasKeys ? new KeyRules(keyCubes.ToArray(), locks.ToArray()) : null,
                Stacked = HasStacked ? new StackedRules(stacked.ToArray()) : null,
                Roads = HasRoads ? new RoadRules(roads.ToArray()) : null,
                BigTrucks = HasBigTrucks ? new BigTruckRules(cargoCapacity) : null,
                Challenge = challenge?.DeepCopy(),
            };
        }

        /// <summary>The file's "$schema" as it was, pointed at the version the level is now written in.</summary>
        string SchemaFor(bool mechanics)
        {
            const string v1 = "level-definition.v1.schema.json", v2 = "level-definition.v2.schema.json";
            if (schemaUri == null) return null;
            string from = mechanics ? v1 : v2;
            return schemaUri.EndsWith(from, StringComparison.Ordinal) ? schemaUri.Substring(0, schemaUri.Length - from.Length) + (mechanics ? v2 : v1) : schemaUri;
        }

        /// <summary>
        /// What is wrong with the level as a file (the game's validator), plus what keeps it from being played: no
        /// cubes, no tray yet, a tray the greedy check could not verify.
        /// </summary>
        public List<string> Problems()
        {
            var problems = new List<string>();
            foreach (DraftIssue i in Issues())
                if (i.IsError && i.Code != DraftIssue.DeadEnd) problems.Add(i.Path.Length > 0 ? $"{i.Path}: {i.Message}" : i.Message);
            if (picture == null) return problems;
            if (IsGenerated && LastBuild != null && !LastBuild.Verified) problems.Add("the generated tray could not be verified solvable: try another seed or shuffle");
            // The editor's own check plays with every color known (the player's hints never do, Task 42).
            if (HasMechanics && problems.Count == 0)
            {
                LevelDefinition level = ToDefinition();
                MechanicCheck.Result dead = MechanicCheck.Analyze(level);
                string what = HasMystery ? "mystery cubes" : HasIce ? "iced cubes" : HasRoads ? "road openings" : HasKeys ? "locked cubes" : HasStacked ? "stacked cubes" : HasBigTrucks ? "big trucks" : HasChallenge ? "challenge" : "multi-color crates";
                if (!dead.AllClear)
                    problems.Add($"its {what} leave a dead end: {dead.Stranded} cubes can never be collected, whatever the tray");
                else if (IsGenerated)
                {
                    SolveCheck check = GreedySolver.Check(level);
                    if (check.Verdict == SolveVerdict.Unsupported) problems.Add("cannot be verified: " + check.Reason);
                    else if (!check.Solved) problems.Add($"with its {what} the simple player does not clear the board: move them, or generate again");
                }
            }
            return problems;
        }

        /// <summary>
        /// Generates the tray from the picture and settings (cube-hunt's buildLevel: candidates tried until one is
        /// verified solvable and near the target win rate), with its difficulty. A second or so for a big picture.
        /// </summary>
        public BakeResult Generate(CancellationToken cancel = default)
        {
            BakeResult baked = LevelBaker.Bake(ForGenerator(), cancel);
            Take(baked);
            return baked;
        }

        /// <summary>The level the generator is given: as it stands, with no tray. For baking it on another thread.</summary>
        public LevelDefinition ForGenerator()
        {
            LevelDefinition level = ToDefinition();
            level.Generation = generation.DeepCopy();
            level.Tray = null;
            level.DifficultyMetadata = null;
            return level;
        }

        /// <summary>Takes the tray and difficulty baked from <see cref="ForGenerator"/> (the draft must not have changed since).</summary>
        public void Take(BakeResult baked)
        {
            if (baked == null) throw new ArgumentNullException(nameof(baked));
            Tray = baked.Level.Tray.DeepCopy();
            Difficulty = baked.Level.DifficultyMetadata?.DeepCopy();
            LastBuild = baked.Build;
            TrayIsHandMade = false;
            writesGeneration = true;
            Version++;
        }

        /// <summary>solveGreedy on the generated tray: does the simple player clear the board? Null before a tray.</summary>
        public SolveResult? CheckGreedy() => IsGenerated ? GreedySolver.Solve(ToDefinition()) : (SolveResult?)null;

        /// <summary>randomWinRate on the generated tray: the share of random games won (an estimate of difficulty). Null before a tray.</summary>
        public double? RandomWinRate(int games = RandomPlayer.DefaultGames, long seed = 1, CancellationToken cancel = default) =>
            IsGenerated ? RandomPlayer.WinRate(ToDefinition(), games, seed, cancel) : (double?)null;

        /// <summary>The level file's text (canonical, as the game and the tools write it).</summary>
        public string ToJson() => LevelDefinitionWriter.ToJson(ToDefinition());

        /// <summary>
        /// The picture, the edges or the slots changed. A generated tray no longer fits and is dropped; one made by hand is
        /// the author's and stays, with only its measured difficulty gone.
        /// </summary>
        void PlayChanged()
        {
            if (!TrayIsHandMade)
            {
                DropTray();
                return;
            }
            Difficulty = null;
            LastBuild = null;
            Version++;
        }

        /// <summary>A setting only the generator reads changed: a tray made by hand does not depend on it.</summary>
        void GeneratorChanged()
        {
            writesGeneration = true;
            if (TrayIsHandMade) Version++;
            else DropTray();
        }

        void DropTray()
        {
            Tray = null;
            TrayIsHandMade = false;
            Difficulty = null;
            LastBuild = null;
            writesGeneration = true; // without a tray the settings are the level's only way to one
            Version++;
        }

        public override string ToString() => string.Format(CultureInfo.InvariantCulture, "{0} ({1}x{2}, {3} colors, {4} cubes{5})",
            LevelId, Width, Height, Palette.Count, CubeCount, IsGenerated ? ", generated" : "");
    }
}
