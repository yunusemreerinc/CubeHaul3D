using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>The grid and its tools (Task 59): colors, and the mechanic of a cell or of a cell's edge.</summary>
    public sealed partial class LevelEditorWindow
    {
        enum GridTool { Paint, Mystery, Ice, Key, Lock, Under, Road }

        static readonly GUIContent[] ToolNames =
        {
            new GUIContent("Paint", "Left: a cube of the brush's color. Right: erase."),
            new GUIContent("Mystery", "Left: hide the cube's color. Right: show it."),
            new GUIContent("Ice", "Left: freeze the cube. Right: melt it."),
            new GUIContent("Key", "Left: the cube holds the key. Right: take it back."),
            new GUIContent("Lock / gate", "Left: a lock on a cube, a gate on an empty cell. Right: remove it."),
            new GUIContent("Under layer", "Left: a cube of the brush's color under this one. Right: remove it."),
            new GUIContent("Road", "Left: an edge cell, then the cube that opens it. Right: wall it again."),
        };
        /// <summary>Each tool's mechanic; null: always there.</summary>
        static readonly string[] ToolMechanics =
        {
            null, Mechanics.MysteryName, Mechanics.IceName, Mechanics.KeysName, Mechanics.KeysName, Mechanics.StackedName, Mechanics.RoadsName,
        };
        static readonly string[] RevealNames = { "when it is exposed", "when a neighbor is collected" };
        static readonly string[] RoadSides = { "Auto", "Top", "Right", "Bottom", "Left" };
        static readonly string[] RoadConditions = { "when a cube is collected", "when a key is earned" };
        static readonly string[] Layers = { "Top layer", "Under layer" };
        static readonly Color MarkColor = new Color(1f, 0.2f, 0.6f), RoadColor = new Color(0.1f, 0.75f, 0.35f), GateColor = new Color(0.25f, 0.28f, 0.34f);

        GridTool tool;
        MysteryReveal reveal = MysteryReveal.Exposed;
        int iceLayers = 1, roadSide, roadCondition, shownLayer;
        string keyName = "gold";
        float zoom = 1;
        /// <summary>The road being made: its edge cell is chosen, the cube that opens it is not yet.</summary>
        (int x, int y, Side side)? pendingRoad;
        GUIStyle markStyle;

        void DrawTools()
        {
            EditorGUILayout.LabelField("Grid tools", EditorStyles.boldLabel);
            var chosen = (GridTool)GUILayout.SelectionGrid((int)tool, ToolNames, 4);
            if (chosen != tool)
            {
                tool = chosen;
                pendingRoad = null;
                if (tool == GridTool.Under) shownLayer = 1;
            }
            string blockedBy = ToolMechanics[(int)tool] == null ? null : draft.BlockedBy(ToolMechanics[(int)tool]);
            if (blockedBy != null)
                EditorGUILayout.HelpBox($"\"{ToolMechanics[(int)tool]}\" is not combined with \"{blockedBy}\", which this level uses: clear that first.", MessageType.Info);
            using (new EditorGUI.DisabledScope(blockedBy != null))
            {
                switch (tool)
                {
                    case GridTool.Mystery:
                        reveal = EditorGUILayout.Popup("Its color shows", reveal == MysteryReveal.NeighborCollected ? 1 : 0, RevealNames) == 1 ? MysteryReveal.NeighborCollected : MysteryReveal.Exposed;
                        break;
                    case GridTool.Ice:
                        iceLayers = EditorGUILayout.IntSlider("Ice layers", iceLayers, IceCube.MinLayers, IceCube.MaxLayers);
                        break;
                    case GridTool.Key:
                    case GridTool.Lock:
                        KeyField();
                        break;
                    case GridTool.Road:
                        roadCondition = EditorGUILayout.Popup("It opens", roadCondition, RoadConditions);
                        if (roadCondition == 1) KeyField();
                        roadSide = EditorGUILayout.Popup(new GUIContent("Side", "Auto: the walled edge the cell is on (a corner has two)."), roadSide, RoadSides.Select(s => new GUIContent(s)).ToArray());
                        if (pendingRoad.HasValue)
                            using (new EditorGUILayout.HorizontalScope())
                            {
                                EditorGUILayout.LabelField($"Now click the cube that opens the {pendingRoad.Value.side.ToString().ToLowerInvariant()} of ({pendingRoad.Value.x}, {pendingRoad.Value.y}).", EditorStyles.wordWrappedMiniLabel);
                                if (GUILayout.Button("Cancel", GUILayout.Width(60))) pendingRoad = null;
                            }
                        break;
                }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                shownLayer = GUILayout.Toolbar(shownLayer, Layers, GUILayout.Width(180));
                GUILayout.Label("Zoom", GUILayout.Width(40));
                zoom = GUILayout.HorizontalSlider(zoom, 1, 4, GUILayout.Width(100));
            }
        }

        void KeyField()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                keyName = EditorGUILayout.TextField(new GUIContent("Key", "A lower-case word: gold, red-2, … A lock or a road opens when the cube holding this key is collected."), keyName);
                foreach (string k in KeyNames().Take(4))
                    if (GUILayout.Button(k, EditorStyles.miniButton, GUILayout.ExpandWidth(false)))
                    {
                        keyName = k;
                        GUIUtility.keyboardControl = 0; // else the field keeps showing its own text
                    }
            }
            if (!LevelDraft.IsKeyName(keyName)) EditorGUILayout.HelpBox("A key's name is a lower-case word (letters, digits, '-').", MessageType.Warning);
        }

        List<string> KeyNames() => draft.KeyCubes.Select(k => k.Key).Concat(draft.Locks.Select(l => l.Key)).Concat(draft.RoadOpenings.Where(o => o.Key != null).Select(o => o.Key)).Distinct().ToList();

        // ---- The grid ----

        void DrawGrid()
        {
            string what = replay != null ? $"step {replay.Tick} of {replay.Length} of the solution" : "left: use the tool, right: remove";
            EditorGUILayout.LabelField($"Grid {draft.Width} x {draft.Height}, {draft.CubeCount} cubes   ({what})", EditorStyles.miniBoldLabel);
            MarkSection(IssuePlace.Cell);
            MarkSection(IssuePlace.Road);
            float available = Mathf.Max(100, position.width - 30);
            float cell = Mathf.Clamp(Mathf.Floor(available / Mathf.Max(1, draft.Width)), 3, 16);
            cell = Mathf.Floor(cell * zoom);
            Rect area = GUILayoutUtility.GetRect(cell * draft.Width, cell * draft.Height, GUILayout.ExpandWidth(false));
            if (Event.current.type == EventType.Repaint) PaintGrid(area, cell);
            Event e = Event.current;
            if (replay == null && (e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && area.Contains(e.mousePosition))
            {
                int x = Mathf.FloorToInt((e.mousePosition.x - area.x) / cell), y = Mathf.FloorToInt((e.mousePosition.y - area.y) / cell);
                UseTool(x, y, e.button == 1, e.type == EventType.MouseDrag);
                e.Use();
                Repaint();
            }
            EditorGUILayout.Space();
        }

        void UseTool(int x, int y, bool remove, bool dragged)
        {
            switch (tool)
            {
                case GridTool.Paint: draft.SetCell(x, y, remove ? Cells.Empty : brush); break;
                case GridTool.Mystery: draft.SetMystery(x, y, remove ? MysteryReveal.None : reveal); break;
                case GridTool.Ice: draft.SetIce(x, y, remove ? 0 : iceLayers); break;
                case GridTool.Lock: draft.SetLock(x, y, remove ? null : keyName); break;
                case GridTool.Under: draft.SetUnder(x, y, remove ? Cells.Empty : brush); break;
                case GridTool.Key:
                    if (!dragged) draft.SetKey(x, y, remove ? null : keyName);
                    break;
                case GridTool.Road:
                    if (!dragged) UseRoad(x, y, remove);
                    break;
            }
        }

        void UseRoad(int x, int y, bool remove)
        {
            if (remove)
            {
                pendingRoad = null;
                foreach (Side s in AllSides)
                    if ((roadSide == 0 || SideOf(roadSide) == s) && draft.ClearRoad(x, y, s)) return;
                return;
            }
            if (pendingRoad.HasValue)
            {
                (int rx, int ry, Side side) = pendingRoad.Value;
                if (draft.CellAt(x, y) == Cells.Empty) Say("A road is opened by collecting a cube: click a cell that has one.", MessageType.Warning);
                else
                {
                    draft.SetRoadOnCollect(rx, ry, side, x, y);
                    pendingRoad = null;
                }
                return;
            }
            foreach (Side s in AllSides)
            {
                if (roadSide != 0 && SideOf(roadSide) != s) continue;
                bool onEdge = s == Side.Top ? y == 0 : s == Side.Bottom ? y == draft.Height - 1 : s == Side.Left ? x == 0 : x == draft.Width - 1;
                bool open = s == Side.Bottom || (s == Side.Top ? draft.Edges == OpenEdges.All : draft.Edges != OpenEdges.Bottom);
                if (!onEdge || open) continue;
                if (roadCondition == 1)
                {
                    if (!draft.SetRoadOnKey(x, y, s, keyName) && draft.RoadAt(x, y, s) == null) Say("No road there: check the key's name.", MessageType.Warning);
                }
                else pendingRoad = (x, y, s);
                return;
            }
            Say("A road opens a walled side of the picture's edge. This cell has none" + (draft.Edges == OpenEdges.All ? ": every side is open from the start (Open edges, below)." : "."), MessageType.Warning);
        }

        static readonly Side[] AllSides = { Side.Top, Side.Right, Side.Bottom, Side.Left };
        static Side SideOf(int popup) => AllSides[popup - 1];

        void PaintGrid(Rect area, float cell)
        {
            Color[] palette = draft.Palette.Select(ToColor).ToArray();
            Board board = replay?.Game.Board;
            if (markStyle == null) markStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset(), clipping = TextClipping.Overflow };
            markStyle.fontSize = Mathf.Max(7, Mathf.FloorToInt(cell * 0.7f));
            float size = cell - (cell >= 6 ? 1 : 0);
            for (int y = 0; y < draft.Height; y++)
                for (int x = 0; x < draft.Width; x++)
                {
                    var r = new Rect(area.x + x * cell, area.y + y * cell, cell, cell);
                    var inner = new Rect(r.x, r.y, size, size);
                    int i = y * draft.Width + x;
                    int top = board != null ? board.Cell(i) : draft.CellAt(x, y);
                    int under = board != null ? board.UnderOf(i) : draft.UnderAt(x, y);
                    if (top < 0) DrawEmpty(r);
                    else if (shownLayer == 1)
                    {
                        // The under layer: its cubes in full, the rest of the picture faint around them.
                        DrawEmpty(r);
                        if (under >= 0) EditorGUI.DrawRect(inner, palette[under]);
                        else EditorGUI.DrawRect(inner, new Color(palette[top].r, palette[top].g, palette[top].b, 0.18f));
                    }
                    else
                    {
                        EditorGUI.DrawRect(inner, palette[top]);
                        if (under >= 0) EditorGUI.DrawRect(new Rect(r.x + size * 0.55f, r.y + size * 0.55f, size * 0.45f, size * 0.45f), palette[under]);
                    }
                    if (board == null) DraftMarks(inner, x, y);
                    else BoardMarks(inner, board, i);
                }
            if (board == null)
                foreach (RoadOpeningDefinition o in draft.RoadOpenings) DrawRoad(area, cell, o.Cell % draft.Width, o.Cell / draft.Width, o.Side, RoadColor);
            else
                for (int k = 0; k < board.RoadOpeningCount; k++)
                {
                    RoadOpening o = board.RoadOpeningAt(k);
                    DrawRoad(area, cell, o.Cell % draft.Width, o.Cell / draft.Width, o.Side, board.IsRoadOpen(k) ? RoadColor : GateColor);
                }
            if (pendingRoad.HasValue) DrawRoad(area, cell, pendingRoad.Value.x, pendingRoad.Value.y, pendingRoad.Value.side, MarkColor);
            if (replay != null) return;
            if (marked.Place == IssuePlace.Cell) Outline(new Rect(area.x + marked.X * cell, area.y + marked.Y * cell, cell, cell));
            if (marked.Place == IssuePlace.Road)
            {
                Outline(new Rect(area.x + marked.X * cell, area.y + marked.Y * cell, cell, cell));
                DrawRoad(area, cell, marked.X, marked.Y, marked.Side, MarkColor);
            }
        }

        void DraftMarks(Rect r, int x, int y)
        {
            string key = draft.KeyAt(x, y), held = draft.LockAt(x, y);
            if (held != null && draft.CellAt(x, y) == Cells.Empty) EditorGUI.DrawRect(r, GateColor);
            string letters = draft.MysteryAt(x, y) != MysteryReveal.None ? "?" : draft.IceAt(x, y) > 0 ? draft.IceAt(x, y).ToString() : key != null ? "K" : held != null ? "L" : null;
            Mark(r, letters, key ?? held);
        }

        void BoardMarks(Rect r, Board board, int i)
        {
            if (board.IsGate(i)) EditorGUI.DrawRect(r, GateColor);
            if (board.IsHidden(i)) Mark(r, "?", null);
            else if (board.IsIced(i)) Mark(r, board.IceLayers(i).ToString(), null);
            else if (board.KeyOf(i) >= 0) Mark(r, "K", null);
            else if (board.IsLocked(i) || board.IsGate(i)) Mark(r, "L", null);
        }

        /// <summary>A white letter with a dark outline, readable on every color; a dot where a letter does not fit.</summary>
        void Mark(Rect r, string letter, string key)
        {
            if (letter == null) return;
            if (r.width < 8)
            {
                EditorGUI.DrawRect(new Rect(r.x + r.width * 0.25f, r.y + r.height * 0.25f, r.width * 0.5f, r.height * 0.5f), Color.white);
                return;
            }
            markStyle.normal.textColor = new Color(0.1f, 0.12f, 0.16f);
            foreach (Vector2 d in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down }) GUI.Label(new Rect(r.position + d, r.size), letter, markStyle);
            markStyle.normal.textColor = key == null ? Color.white : KeyColor(key);
            GUI.Label(r, letter, markStyle);
        }

        /// <summary>One color for a key, its locks and its gates, so what belongs together is seen.</summary>
        Color KeyColor(string key) => Color.HSVToRGB(Mathf.Repeat(0.14f + 0.23f * Mathf.Max(0, KeyNames().IndexOf(key)), 1), 0.55f, 1);

        static void DrawRoad(Rect area, float cell, int x, int y, Side side, Color color)
        {
            float t = Mathf.Max(2, cell * 0.25f), px = area.x + x * cell, py = area.y + y * cell;
            EditorGUI.DrawRect(side == Side.Top ? new Rect(px, py, cell, t) : side == Side.Bottom ? new Rect(px, py + cell - t, cell, t)
                : side == Side.Left ? new Rect(px, py, t, cell) : new Rect(px + cell - t, py, t, cell), color);
        }

        static void Outline(Rect r)
        {
            const float T = 2;
            EditorGUI.DrawRect(new Rect(r.x - T, r.y - T, r.width + 2 * T, T), MarkColor);
            EditorGUI.DrawRect(new Rect(r.x - T, r.yMax, r.width + 2 * T, T), MarkColor);
            EditorGUI.DrawRect(new Rect(r.x - T, r.y, T, r.height), MarkColor);
            EditorGUI.DrawRect(new Rect(r.xMax, r.y, T, r.height), MarkColor);
        }

        void DrawEmpty(Rect r)
        {
            // A light checkerboard: see-through, no cube.
            bool dark = ((int)(r.x / r.width) + (int)(r.y / r.height)) % 2 == 0;
            EditorGUI.DrawRect(r, dark ? new Color(0.78f, 0.78f, 0.78f) : new Color(0.9f, 0.9f, 0.9f));
        }

        // ---- The mechanics that are settings of the whole level ----

        void DrawMechanicSettings()
        {
            string blocked = draft.BlockedBy(Mechanics.BigTrucksName);
            using (new EditorGUI.DisabledScope(blocked != null))
                draft.SetCargoCapacity(EditorGUILayout.IntSlider(new GUIContent("Cargo capacity", blocked != null ? $"Not combined with \"{blocked}\"." : "Cubes a truck carries in one trip. 1: the classic trucks."), draft.CargoCapacity, 1, BigTruckRules.MaxCargoCapacity));

            ChallengeRules c = draft.Challenge;
            blocked = draft.BlockedBy(Mechanics.ChallengeName);
            using (new EditorGUI.DisabledScope(blocked != null))
            {
                bool on = EditorGUILayout.Toggle(new GUIContent("Challenge budget", blocked != null ? $"Not combined with \"{blocked}\"." : "A budget of tactic points instead of the player's boosters."), c != null);
                if (on != (c != null))
                {
                    if (on) draft.SetChallenge(3, new Dictionary<string, int> { [ChallengeActions.Hint] = 1, [ChallengeActions.Undo] = 1 });
                    else draft.ClearChallenge();
                    return; // drawn with the next event: the number of controls changed
                }
            }
            if (c == null) return;
            using (new EditorGUI.IndentLevelScope())
            {
                int budget = EditorGUILayout.IntSlider("Points", c.Budget, ChallengeRules.MinBudget, ChallengeRules.MaxBudget);
                var actions = new Dictionary<string, int>();
                bool changed = budget != c.Budget;
                foreach (string action in ChallengeActions.All)
                {
                    bool had = c.Actions.TryGetValue(action, out int cost);
                    int now = EditorGUILayout.IntSlider(new GUIContent(ObjectNames.NicifyVariableName(action.Replace('-', ' ')), "What it costs. 0: not allowed."), had ? cost : 0, 0, 20);
                    if (had && cost > 20 && now == 20) now = cost; // the slider's end is not the format's: shown, not changed
                    if (now > 0) actions[action] = now;
                    changed |= now != (had ? cost : 0);
                }
                if (changed) draft.SetChallenge(budget, actions);
            }
        }
    }
}
