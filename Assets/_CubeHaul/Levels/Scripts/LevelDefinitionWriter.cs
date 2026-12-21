using System.Collections.Generic;
using System.Globalization;
using System.Text;
using CubeHaul.Domain;
using CubeHaul.Levels.Json;

namespace CubeHaul.Levels
{
    /// <summary>
    /// Writes a LevelDefinition back to JSON. <see cref="ToJson"/> gives the canonical layout of the TypeScript writer
    /// (Tools/level-format/src/format.ts) byte for byte: keys in schema order, the picture one row per line, one block
    /// per line. Reading a level file and writing it again gives the same file, which is how the tests show that
    /// nothing is lost on the way through the C# model.
    /// </summary>
    public static class LevelDefinitionWriter
    {
        /// <summary>
        /// The level as a JSON tree (keys in schema order; optional fields only when set). Never throws: missing parts of
        /// a hand-built level become JSON nulls or bad values, which <see cref="LevelValidator"/> then reports by path.
        /// </summary>
        public static JsonValue ToJsonValue(LevelDefinition level)
        {
            JsonValue root = JsonValue.NewObject();
            if (level.SchemaUri != null) root.Set("$schema", JsonValue.FromString(level.SchemaUri));
            root.Set("schemaVersion", Number(level.SchemaVersion));
            root.Set("levelId", Str(level.LevelId));
            root.Set("themeId", Str(level.ThemeId));
            root.Set("name", Str(level.Name));
            if (level.Picture != null) root.Set("picture", Picture(level.Picture));
            root.Set("edges", JsonValue.FromString(EdgesName(level.Edges)));
            root.Set("slotCount", Number(level.SlotCount));
            if (level.Rules != null) root.Set("rules", Rules(level.Rules));
            if (level.Tray != null) root.Set("tray", Tray(level.Tray));
            if (level.Generation != null) root.Set("generation", Generation(level.Generation));
            if (level.DifficultyMetadata != null) root.Set("difficultyMetadata", Difficulty(level.DifficultyMetadata));
            if (level.Extensions != null) root.Set("extensions", level.Extensions);
            return root;
        }

        /// <summary>Canonical text, identical to what the TypeScript tools write for the same level. Expects a valid level.</summary>
        public static string ToJson(LevelDefinition level)
        {
            JsonValue root = ToJsonValue(level);
            var lines = new List<string>();
            IReadOnlyList<KeyValuePair<string, JsonValue>> members = root.Members;
            for (int i = 0; i < members.Count; i++)
            {
                string key = members[i].Key;
                JsonValue v = members[i].Value;
                string comma = i < members.Count - 1 ? "," : "";
                if (key == "picture") WritePicture(lines, level.Picture, comma);
                else if (key == "tray") WriteTray(lines, level.Tray, comma);
                else if (key == "rules") WriteRules(lines, v, comma);
                else if (key == "generation" || key == "difficultyMetadata")
                {
                    lines.Add("  " + Quote(key) + ": {");
                    for (int j = 0; j < v.Members.Count; j++)
                        lines.Add("    " + Quote(v.Members[j].Key) + ": " + Inline(v.Members[j].Value) + (j < v.Members.Count - 1 ? "," : ""));
                    lines.Add("  }" + comma);
                }
                else if (key == "extensions") lines.Add("  " + Quote(key) + ": " + JsonWriter.Stringify(v, 2).Replace("\n", "\n  ") + comma);
                else lines.Add("  " + Quote(key) + ": " + JsonWriter.Stringify(v) + comma);
            }
            return "{\n" + string.Join("\n", lines) + "\n}\n";
        }

        static void WritePicture(List<string> lines, PictureDefinition p, string comma)
        {
            lines.Add("  \"picture\": {");
            lines.Add("    \"width\": " + Int(p.Width) + ",");
            lines.Add("    \"height\": " + Int(p.Height) + ",");
            lines.Add("    \"palette\": " + Inline(PaletteValue(p.Palette)) + ",");
            lines.Add("    \"cells\": [");
            var rows = new List<string>();
            for (int y = 0; y < p.Height; y++)
            {
                var row = new StringBuilder("      ");
                for (int x = 0; x < p.Width; x++)
                {
                    if (x > 0) row.Append(',');
                    row.Append(Int(p.Cells[y * p.Width + x]).PadLeft(2));
                }
                rows.Add(row.ToString());
            }
            lines.Add(string.Join(",\n", rows));
            lines.Add("    ]");
            lines.Add("  }" + comma);
        }

        static void WriteTray(List<string> lines, TrayDefinition tray, string comma)
        {
            lines.Add("  \"tray\": {");
            lines.Add("    \"columns\": [");
            for (int c = 0; c < tray.Columns.Length; c++)
            {
                string cc = c < tray.Columns.Length - 1 ? "," : "";
                BlockDefinition[] col = tray.Columns[c];
                if (col.Length == 0)
                {
                    lines.Add("      []" + cc);
                    continue;
                }
                lines.Add("      [");
                for (int k = 0; k < col.Length; k++)
                    lines.Add("        " + CrateLine(col[k]) + (k < col.Length - 1 ? "," : ""));
                lines.Add("      ]" + cc);
            }
            lines.Add("    ]");
            lines.Add("  }" + comma);
        }

        /// <summary>A crate on one line; a multi-color one (Task 45) with its colors in order.</summary>
        static string CrateLine(BlockDefinition b)
        {
            if (b.Quota == null) return "{ \"id\": " + Int(b.Id) + ", \"color\": " + Int(b.Color) + ", \"count\": " + Int(b.Count) + " }";
            var parts = new string[b.Quota.Length];
            for (int j = 0; j < parts.Length; j++)
                parts[j] = "{ \"color\": " + Int(b.Quota[j].Color) + ", \"count\": " + Int(b.Quota[j].Count) + " }";
            return "{ \"id\": " + Int(b.Id) + ", \"colors\": [" + string.Join(", ", parts) + "] }";
        }

        /// <summary>
        /// "rules" (schema version 2): the mechanics on one line, then each mechanic's section; a list of cubes is written
        /// one cube per line, like the tray's crates.
        /// </summary>
        static void WriteRules(List<string> lines, JsonValue rules, string comma)
        {
            lines.Add("  \"rules\": {");
            IReadOnlyList<KeyValuePair<string, JsonValue>> members = rules.Members;
            for (int i = 0; i < members.Count; i++)
            {
                string key = members[i].Key;
                JsonValue v = members[i].Value;
                string mc = i < members.Count - 1 ? "," : "";
                string listName = key == Mechanics.RoadsName ? "openings" : "cubes";
                if ((key == Mechanics.MysteryName || key == Mechanics.IceName || key == Mechanics.StackedName || key == Mechanics.RoadsName) &&
                    v.IsObject && v.Has(listName) && v.Get(listName).IsArray)
                {
                    IReadOnlyList<JsonValue> cubes = v.Get(listName).Items;
                    lines.Add("    " + Quote(key) + ": {");
                    if (cubes.Count == 0) lines.Add("      " + Quote(listName) + ": []");
                    else
                    {
                        lines.Add("      " + Quote(listName) + ": [");
                        for (int k = 0; k < cubes.Count; k++)
                            lines.Add("        " + Inline(cubes[k]).Replace("{", "{ ").Replace("}", " }") + (k < cubes.Count - 1 ? "," : ""));
                        lines.Add("      ]");
                    }
                    lines.Add("    }" + mc);
                }
                else if (key == Mechanics.KeysName && v.IsObject && AllArrays(v))
                {
                    // Task 44: "cubes" and "locks", each entry on its own line.
                    IReadOnlyList<KeyValuePair<string, JsonValue>> lists = v.Members;
                    lines.Add("    " + Quote(key) + ": {");
                    for (int j = 0; j < lists.Count; j++)
                    {
                        IReadOnlyList<JsonValue> items = lists[j].Value.Items;
                        string lc = j < lists.Count - 1 ? "," : "";
                        if (items.Count == 0)
                        {
                            lines.Add("      " + Quote(lists[j].Key) + ": []" + lc);
                            continue;
                        }
                        lines.Add("      " + Quote(lists[j].Key) + ": [");
                        for (int k = 0; k < items.Count; k++)
                            lines.Add("        " + Inline(items[k]).Replace("{", "{ ").Replace("}", " }") + (k < items.Count - 1 ? "," : ""));
                        lines.Add("      ]" + lc);
                    }
                    lines.Add("    }" + mc);
                }
                else if ((key == Mechanics.BigTrucksName || key == Mechanics.ChallengeName) && v.IsObject)
                    // Tasks 48 and 49: one line, "{ "budget": 3, "actions": { "undo": 1 } }" (an empty object stays "{}").
                    lines.Add("    " + Quote(key) + ": " + Inline(v).Replace("{", "{ ").Replace("}", " }").Replace("{  }", "{}") + mc);
                else lines.Add("    " + Quote(key) + ": " + Inline(v) + mc);
            }
            lines.Add("  }" + comma);
        }

        static bool AllArrays(JsonValue o)
        {
            if (o.Members.Count == 0) return false;
            foreach (KeyValuePair<string, JsonValue> m in o.Members)
                if (!m.Value.IsArray) return false;
            return true;
        }

        static JsonValue Rules(LevelRules rules)
        {
            JsonValue o = JsonValue.NewObject();
            if (rules.Mechanics == null) o.Set("mechanics", JsonValue.Null);
            else
            {
                JsonValue list = JsonValue.NewArray();
                foreach (string m in rules.Mechanics) list.Add(Str(m));
                o.Set("mechanics", list);
            }
            if (rules.Mystery != null)
            {
                JsonValue mystery = JsonValue.NewObject();
                if (rules.Mystery.Cubes == null) mystery.Set("cubes", JsonValue.Null);
                else
                {
                    JsonValue cubes = JsonValue.NewArray();
                    foreach (MysteryCubeDefinition m in rules.Mystery.Cubes)
                    {
                        if (m == null)
                        {
                            cubes.Add(JsonValue.Null);
                            continue;
                        }
                        JsonValue cube = JsonValue.NewObject();
                        cube.Set("cell", Number(m.Cell));
                        cube.Set("reveal", JsonValue.FromString(MysteryRevealJson.ToJson(m.Reveal)));
                        cubes.Add(cube);
                    }
                    mystery.Set("cubes", cubes);
                }
                o.Set(Mechanics.MysteryName, mystery);
            }
            if (rules.Ice != null)
            {
                JsonValue ice = JsonValue.NewObject();
                if (rules.Ice.Cubes == null) ice.Set("cubes", JsonValue.Null);
                else
                {
                    JsonValue cubes = JsonValue.NewArray();
                    foreach (IceCubeDefinition c in rules.Ice.Cubes)
                    {
                        if (c == null)
                        {
                            cubes.Add(JsonValue.Null);
                            continue;
                        }
                        JsonValue cube = JsonValue.NewObject();
                        cube.Set("cell", Number(c.Cell));
                        cube.Set("layers", Number(c.Layers));
                        cubes.Add(cube);
                    }
                    ice.Set("cubes", cubes);
                }
                o.Set(Mechanics.IceName, ice);
            }
            if (rules.Keys != null)
            {
                JsonValue keys = JsonValue.NewObject();
                keys.Set("cubes", KeyList(rules.Keys.Cubes, k => k.Cell, k => k.Key));
                keys.Set("locks", KeyList(rules.Keys.Locks, l => l.Cell, l => l.Key));
                o.Set(Mechanics.KeysName, keys);
            }
            if (rules.Stacked != null)
            {
                JsonValue stacked = JsonValue.NewObject();
                if (rules.Stacked.Cubes == null) stacked.Set("cubes", JsonValue.Null);
                else
                {
                    JsonValue cubes = JsonValue.NewArray();
                    foreach (StackedCubeDefinition c in rules.Stacked.Cubes)
                    {
                        if (c == null)
                        {
                            cubes.Add(JsonValue.Null);
                            continue;
                        }
                        JsonValue cube = JsonValue.NewObject();
                        cube.Set("cell", Number(c.Cell));
                        cube.Set("color", Number(c.Color));
                        cubes.Add(cube);
                    }
                    stacked.Set("cubes", cubes);
                }
                o.Set(Mechanics.StackedName, stacked);
            }
            if (rules.Roads != null)
            {
                // Task 47: each opening { "cell", "side", then its condition, "collect" or "key" }.
                JsonValue roads = JsonValue.NewObject();
                if (rules.Roads.Openings == null) roads.Set("openings", JsonValue.Null);
                else
                {
                    JsonValue openings = JsonValue.NewArray();
                    foreach (RoadOpeningDefinition r in rules.Roads.Openings)
                    {
                        if (r == null)
                        {
                            openings.Add(JsonValue.Null);
                            continue;
                        }
                        JsonValue opening = JsonValue.NewObject();
                        opening.Set("cell", Number(r.Cell));
                        opening.Set("side", Str(SideJson.ToJson(r.Side)));
                        if (r.Collect.HasValue) opening.Set("collect", Number(r.Collect.Value));
                        if (r.Key != null) opening.Set("key", Str(r.Key));
                        openings.Add(opening);
                    }
                    roads.Set("openings", openings);
                }
                o.Set(Mechanics.RoadsName, roads);
            }
            if (rules.BigTrucks != null)
            {
                // Task 48: { "cargoCapacity" }.
                JsonValue big = JsonValue.NewObject();
                big.Set("cargoCapacity", Number(rules.BigTrucks.CargoCapacity));
                o.Set(Mechanics.BigTrucksName, big);
            }
            if (rules.Challenge != null)
            {
                // Task 49: { "budget", "actions": { tactic: cost } }, the tactics in ChallengeActions' order.
                JsonValue challenge = JsonValue.NewObject();
                challenge.Set("budget", Number(rules.Challenge.Budget));
                JsonValue actions = JsonValue.NewObject();
                if (rules.Challenge.Actions != null)
                {
                    foreach (string a in ChallengeActions.All)
                        if (rules.Challenge.Actions.TryGetValue(a, out int cost)) actions.Set(a, Number(cost));
                    // A name the format does not know (only a hand-built model has one) is kept, after the known ones.
                    foreach (KeyValuePair<string, int> a in rules.Challenge.Actions)
                        if (!ChallengeActions.IsKnown(a.Key)) actions.Set(a.Key, Number(a.Value));
                }
                challenge.Set("actions", actions);
                o.Set(Mechanics.ChallengeName, challenge);
            }
            return o;
        }

        /// <summary>Key cubes or locks: each { "cell", "key" }, in that order.</summary>
        static JsonValue KeyList<T>(T[] list, System.Func<T, int> cell, System.Func<T, string> key) where T : class
        {
            if (list == null) return JsonValue.Null;
            JsonValue array = JsonValue.NewArray();
            foreach (T x in list)
            {
                if (x == null)
                {
                    array.Add(JsonValue.Null);
                    continue;
                }
                JsonValue o = JsonValue.NewObject();
                o.Set("cell", Number(cell(x)));
                string k = key(x);
                o.Set("key", k == null ? JsonValue.Null : Str(k));
                array.Add(o);
            }
            return array;
        }

        static JsonValue Picture(PictureDefinition p)
        {
            JsonValue o = JsonValue.NewObject();
            o.Set("width", Number(p.Width));
            o.Set("height", Number(p.Height));
            o.Set("palette", p.Palette == null ? JsonValue.Null : PaletteValue(p.Palette));
            if (p.Cells == null) o.Set("cells", JsonValue.Null);
            else
            {
                JsonValue cells = JsonValue.NewArray();
                foreach (int c in p.Cells) cells.Add(Number(c));
                o.Set("cells", cells);
            }
            return o;
        }

        static JsonValue PaletteValue(string[] palette)
        {
            JsonValue a = JsonValue.NewArray();
            if (palette != null)
                foreach (string hex in palette) a.Add(Str(hex));
            return a;
        }

        static JsonValue Tray(TrayDefinition tray)
        {
            JsonValue o = JsonValue.NewObject();
            if (tray.Columns == null)
            {
                o.Set("columns", JsonValue.Null);
                return o;
            }
            JsonValue columns = JsonValue.NewArray();
            foreach (BlockDefinition[] col in tray.Columns)
            {
                if (col == null)
                {
                    columns.Add(JsonValue.Null);
                    continue;
                }
                JsonValue column = JsonValue.NewArray();
                foreach (BlockDefinition b in col)
                {
                    if (b == null)
                    {
                        column.Add(JsonValue.Null);
                        continue;
                    }
                    JsonValue block = JsonValue.NewObject();
                    block.Set("id", Number(b.Id));
                    if (b.Quota != null)
                    {
                        JsonValue colors = JsonValue.NewArray();
                        foreach (ColorQuota q in b.Quota)
                        {
                            JsonValue e = JsonValue.NewObject();
                            e.Set("color", Number(q.Color));
                            e.Set("count", Number(q.Count));
                            colors.Add(e);
                        }
                        block.Set("colors", colors);
                    }
                    else
                    {
                        block.Set("color", Number(b.Color));
                        block.Set("count", Number(b.Count));
                    }
                    column.Add(block);
                }
                columns.Add(column);
            }
            o.Set("columns", columns);
            return o;
        }

        static JsonValue Generation(GenerationSettings g)
        {
            JsonValue o = JsonValue.NewObject();
            o.Set("seed", Number(g.Seed));
            o.Set("shuffle", Number(g.Shuffle));
            if (g.TargetWinRate.HasValue) o.Set("targetWinRate", Number(g.TargetWinRate.Value));
            if (g.Columns.HasValue) o.Set("columns", Number(g.Columns.Value));
            if (g.BigChance.HasValue) o.Set("bigChance", Number(g.BigChance.Value));
            if (g.MinBlock.HasValue) o.Set("minBlock", Number(g.MinBlock.Value));
            if (g.MaxBlock.HasValue) o.Set("maxBlock", Number(g.MaxBlock.Value));
            if (g.Candidates.HasValue) o.Set("candidates", Number(g.Candidates.Value));
            return o;
        }

        static JsonValue Difficulty(DifficultyMetadata d)
        {
            JsonValue o = JsonValue.NewObject();
            o.Set("winRate", Number(d.WinRate));
            o.Set("label", JsonValue.FromString(System.Enum.IsDefined(typeof(DifficultyLabel), d.Label) ? DifficultyLabels.ToJson(d.Label) : ((int)d.Label).ToString(CultureInfo.InvariantCulture)));
            if (d.RandomGames.HasValue) o.Set("randomGames", Number(d.RandomGames.Value));
            if (d.Greedy != null)
            {
                JsonValue g = JsonValue.NewObject();
                g.Set("solved", JsonValue.FromBoolean(d.Greedy.Solved));
                g.Set("ticks", Number(d.Greedy.Ticks));
                g.Set("taps", Number(d.Greedy.Taps));
                o.Set("greedy", g);
            }
            return o;
        }

        // The TypeScript writer's inline(): JSON.stringify, then ", " after commas and ": " after colons.
        static string Inline(JsonValue v) => JsonWriter.Stringify(v).Replace(",", ", ").Replace(":", ": ");

        static string Quote(string s)
        {
            var sb = new StringBuilder();
            JsonWriter.WriteString(sb, s);
            return sb.ToString();
        }

        static string EdgesName(Domain.OpenEdges edges) =>
            System.Enum.IsDefined(typeof(Domain.OpenEdges), edges) ? OpenEdgesJson.ToJson(edges) : ((int)edges).ToString(CultureInfo.InvariantCulture);

        static string Int(int v) => v.ToString(CultureInfo.InvariantCulture);
        static JsonValue Number(double v) => JsonValue.FromNumber(v);
        static JsonValue Str(string s) => s == null ? JsonValue.Null : JsonValue.FromString(s);
    }
}
