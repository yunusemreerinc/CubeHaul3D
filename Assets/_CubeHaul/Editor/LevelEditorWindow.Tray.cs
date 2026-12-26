using System.Collections.Generic;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// The tray (Task 59): every crate shown front first and edited by hand (color, trucks, several colors, place), each
    /// color's trucks counted against its cubes.
    /// </summary>
    public sealed partial class LevelEditorWindow
    {
        const float CrateWidth = 62, CrateHeight = 22;

        bool showTray = true;
        int crateColumn = -1, crateRow = -1, newCount = 10;
        Vector2 trayScroll;

        void DrawTray()
        {
            string title = !draft.IsGenerated ? "Tray: none yet" : $"Tray: {draft.Tray.Columns.Length} columns, {draft.Tray.BlockCount} crates ({(draft.TrayIsHandMade ? "made by hand" : "generated")})";
            showTray = EditorGUILayout.Foldout(showTray, title, true, EditorStyles.foldoutHeader);
            MarkSection(IssuePlace.Crate);
            if (!showTray) return;
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(work != null))
                    if (GUILayout.Button(new GUIContent("Start from the generator", "The classic picture's tray, made to add up with both layers: then change it."))) Later(StartTray);
                if (GUILayout.Button(new GUIContent("New empty tray", "Only the columns; add the crates below."))) Later(() => { if (ReplaceTray()) draft.NewTray(); });
                using (new EditorGUI.DisabledScope(!draft.IsGenerated))
                {
                    if (GUILayout.Button(new GUIContent("Balance", "Takes the trucks too many off the back, adds the missing ones at the back.")) && !draft.BalanceTray()) Say("The tray adds up already.", MessageType.Info);
                    if (GUILayout.Button("Discard")) Later(() => { if (ReplaceTray()) draft.DiscardTray(); });
                }
            }
            if (!draft.IsGenerated)
            {
                EditorGUILayout.Space();
                return;
            }
            DrawBalance();
            DrawColumns();
            DrawCrate();
            EditorGUILayout.Space();
        }

        bool ReplaceTray() => !draft.IsGenerated || !draft.TrayIsHandMade || EditorUtility.DisplayDialog("Level Editor", "The tray was made by hand. Replace it?", "Replace", "Cancel");

        void StartTray()
        {
            if (!ReplaceTray()) return;
            LevelDefinition level = draft.ForStart();
            StartWork("Starting a tray", stop =>
            {
                BakeResult baked = LevelBaker.Bake(level, stop);
                return () =>
                {
                    draft.TakeStart(baked);
                    workResult = "A tray to start from. It is yours now: change it, then verify it.";
                };
            });
        }

        void DrawBalance()
        {
            List<ColorBalance> off = draft.TrayBalance().Where(b => !b.Even).ToList();
            if (off.Count == 0) EditorGUILayout.LabelField("Front crates on top. Every color has as many trucks as cubes.", EditorStyles.miniLabel);
            else EditorGUILayout.HelpBox("The trucks do not match the cubes:\n" + string.Join("\n", off), MessageType.Warning);
        }

        void DrawColumns()
        {
            TrayDefinition tray = draft.Tray;
            Color[] palette = draft.Palette.Select(ToColor).ToArray();
            int deepest = tray.Columns.Max(c => c.Length);
            float height = Mathf.Min(260, (deepest + 2) * (CrateHeight + 4) + 24);
            trayScroll = EditorGUILayout.BeginScrollView(trayScroll, GUILayout.Height(height));
            using (new EditorGUILayout.HorizontalScope())
            {
                for (int c = 0; c < tray.Columns.Length; c++)
                    using (new EditorGUILayout.VerticalScope(GUILayout.Width(CrateWidth + 4)))
                    {
                        GUILayout.Label($"{c + 1}", EditorStyles.miniLabel);
                        for (int r = 0; r < tray.Columns[c].Length; r++) DrawCrateButton(tray.Columns[c][r], c, r, palette);
                        if (GUILayout.Button(new GUIContent("+", $"A crate of the brush's color at the back of column {c + 1}."), EditorStyles.miniButton, GUILayout.Width(CrateWidth)))
                        {
                            int row = draft.AddCrate(c, brush, newCount);
                            if (row >= 0) (crateColumn, crateRow) = (c, row);
                        }
                        if (tray.Columns[c].Length == 0 && GUILayout.Button("Remove", EditorStyles.miniButton, GUILayout.Width(CrateWidth))) draft.RemoveColumn(c);
                    }
                if (GUILayout.Button("+ column", EditorStyles.miniButton, GUILayout.Width(CrateWidth))) draft.AddColumn();
                GUILayout.FlexibleSpace();
            }
            EditorGUILayout.EndScrollView();
            newCount = EditorGUILayout.IntSlider("Trucks in a new crate", newCount, 1, 99);
        }

        void DrawCrateButton(BlockDefinition crate, int c, int r, Color[] palette)
        {
            Rect rect = GUILayoutUtility.GetRect(CrateWidth, CrateHeight, GUILayout.Width(CrateWidth), GUILayout.Height(CrateHeight));
            if (GUI.Button(rect, GUIContent.none))
            {
                (crateColumn, crateRow) = (c, r);
                GUIUtility.keyboardControl = 0;
            }
            if (Event.current.type != EventType.Repaint) return;
            var colors = crate.Quota != null ? crate.Quota.Select(q => (q.Color, q.Count)).ToList() : new List<(int Color, int Count)> { (crate.Color, crate.Count) };
            float x = rect.x + 2, width = (rect.width - 4) / colors.Count;
            foreach ((int color, int count) in colors)
            {
                Color fill = color >= 0 && color < palette.Length ? palette[color] : Color.magenta;
                var part = new Rect(x, rect.y + 2, width, rect.height - 4);
                EditorGUI.DrawRect(part, fill);
                GUI.Label(part, count.ToString(), fill.grayscale > 0.55f ? DarkLabel : LightLabel);
                x += width;
            }
            if (marked.Place == IssuePlace.Crate && marked.Column == c && marked.Row == r || crateColumn == c && crateRow == r) Outline(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4));
        }

        static GUIStyle darkLabel, lightLabel;
        static GUIStyle DarkLabel => darkLabel ?? (darkLabel = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.black } });
        static GUIStyle LightLabel => lightLabel ?? (lightLabel = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } });

        /// <summary>The chosen crate: its trucks color by color, and its place.</summary>
        void DrawCrate()
        {
            BlockDefinition crate = draft.CrateAt(crateColumn, crateRow);
            if (crate == null)
            {
                EditorGUILayout.LabelField("Click a crate to change it.", EditorStyles.miniLabel);
                return;
            }
            EditorGUILayout.LabelField($"Crate {crateRow + 1} of column {crateColumn + 1}", EditorStyles.miniBoldLabel);
            string blocked = draft.BlockedBy(Mechanics.MultiColorName);
            var quota = new List<ColorQuota>();
            bool changed = false;
            for (int color = 0; color < draft.Palette.Count; color++)
            {
                int has = crate.TrucksOf(color), now;
                using (new EditorGUILayout.HorizontalScope())
                {
                    Rect swatch = GUILayoutUtility.GetRect(18, 18, GUILayout.Width(18));
                    EditorGUI.DrawRect(swatch, ToColor(draft.Palette[color]));
                    now = Mathf.Max(0, EditorGUILayout.DelayedIntField(draft.Palette[color], has));
                }
                if (now > 0) quota.Add(new ColorQuota(color, now));
                changed |= now != has;
            }
            if (changed)
            {
                if (quota.Count == 0) draft.RemoveCrate(crateColumn, crateRow);
                else if (quota.Count == 1) draft.SetCrate(crateColumn, crateRow, quota[0].Color, quota[0].Count);
                else if (!draft.SetCrateQuota(crateColumn, crateRow, quota))
                    Say(blocked != null ? $"A crate of several colors is not combined with \"{blocked}\"." : $"A crate has at most {LevelValidator.MaxCrateColors} colors.", MessageType.Warning);
                return;
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                Move("Forward", crateColumn, crateRow - 1);
                Move("Back", crateColumn, crateRow + 1);
                Move("Left", crateColumn - 1, crateRow);
                Move("Right", crateColumn + 1, crateRow);
                if (GUILayout.Button("Remove")) draft.RemoveCrate(crateColumn, crateRow);
            }
        }

        void Move(string label, int column, int row)
        {
            int columns = draft.Tray.Columns.Length;
            bool other = column != crateColumn;
            if (other && column >= 0 && column < columns) row = Mathf.Min(row, draft.Tray.Columns[column].Length); // at most at its back
            using (new EditorGUI.DisabledScope(column < 0 || column >= columns || row < 0 || (!other && row >= draft.Tray.Columns[column].Length)))
                if (GUILayout.Button(label) && draft.MoveCrate(crateColumn, crateRow, column, row)) (crateColumn, crateRow) = (column, row);
        }
    }
}
