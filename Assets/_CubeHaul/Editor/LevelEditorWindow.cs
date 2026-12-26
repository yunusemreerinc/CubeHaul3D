using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Publishing;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Images;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// The level editor (Task 21, docs/LEVEL_EDITOR.md): CubeHaul ▸ Level Editor. A PNG becomes a small grid picture
    /// (size, colors and see-through cut chosen here), the grid is shown and painted here without Play Mode, the level's
    /// settings feed the game's own generator, solveGreedy checks it, randomWinRate estimates its difficulty, and the
    /// result is a level file: exported, imported, added to the catalog (Levels/Content, the level library, a theme and
    /// the published-levels lock) or played at once in the game scene. Every rule lives in the engine-free
    /// <see cref="LevelDraft"/>; this window only shows it and passes the clicks on.
    ///
    /// Task 59: tools for every mechanic on the grid, the tray by hand, what is wrong as a list to click, checks that run in
    /// the background with a time limit and a solution to replay, draft against published, and two more tabs for bosses and
    /// for whole folders. In parts: this file (the level, its picture and settings), .Tools (the grid), .Tray, .Checks,
    /// .Publish, .Boss and .Batch.
    /// </summary>
    public sealed partial class LevelEditorWindow : EditorWindow, ISerializationCallbackReceiver
    {
        /// <summary>Where drafts are saved unless told otherwise: in the project, outside Assets and the published folders.</summary>
        const string DraftsFolder = "LevelDrafts";
        static readonly string[] Tabs = { "Level", "Boss", "Batch" };

        LevelDraft draft;
        string sourcePath;
        int maxSide = LevelDraft.DefaultMaxSide, maxColors = LevelDraft.DefaultMaxColors, alphaThreshold = ImageQuantizer.DefaultAlphaThreshold;
        int brush;
        int mergeFrom = -1;
        string message;
        MessageType messageType = MessageType.Info;
        Vector2 scroll;
        [SerializeField] int tab;
        // Entering and leaving Play Mode reloads the scripts: the draft is kept as its JSON through the reload.
        [SerializeField] string draftJson, bossJson;
        [SerializeField] int editedStage = -1;

        [MenuItem("CubeHaul/Level Editor")]
        public static void Open() => GetWindow<LevelEditorWindow>("Level Editor").minSize = new Vector2(460, 600);

        public LevelDraft Draft => draft;

        void OnDisable()
        {
            StopWork();
            if (preview != null) DestroyImmediate(preview);
            previewKey = null;
        }

        public void OnBeforeSerialize()
        {
            try
            {
                draftJson = draft != null && draft.Width > 0 ? draft.ToJson() : null;
            }
            catch (Exception)
            {
                draftJson = null;
            }
            try
            {
                bossJson = boss != null ? boss.ToJson() : null;
            }
            catch (Exception)
            {
                bossJson = null;
            }
        }

        public void OnAfterDeserialize()
        {
            if (boss == null && !string.IsNullOrEmpty(bossJson))
            {
                boss = BossDraft.Reopen(bossJson);
                if (boss == null) editedStage = -1;
            }
            if (draft != null || string.IsNullOrEmpty(draftJson)) return;
            draft = LevelDraft.Reopen(draftJson);
            if (draft == null) message = ("The level being edited could not be kept through the script reload (its settings were not valid yet).");
        }

        void OnEnable()
        {
            // The source image again (its pixels are not kept through a reload): Read the image again keeps working.
            if (draft == null || draft.HasSource || string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath)) return;
            if (TryReadPng(sourcePath, out byte[] rgba, out int w, out int h)) draft.AttachSource(rgba, w, h, bottomUp: true);
        }

        /// <summary>A PNG's pixels (Texture2D order: bottom row first).</summary>
        static bool TryReadPng(string path, out byte[] rgba, out int width, out int height)
        {
            rgba = null;
            width = height = 0;
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!texture.LoadImage(File.ReadAllBytes(path))) return false;
                Color32[] pixels = texture.GetPixels32();
                rgba = new byte[pixels.Length * 4];
                for (int i = 0; i < pixels.Length; i++)
                {
                    rgba[i * 4] = pixels[i].r;
                    rgba[i * 4 + 1] = pixels[i].g;
                    rgba[i * 4 + 2] = pixels[i].b;
                    rgba[i * 4 + 3] = pixels[i].a;
                }
                width = texture.width;
                height = texture.height;
                return true;
            }
            finally
            {
                DestroyImmediate(texture);
            }
        }

        void OnGUI()
        {
            // The number of controls must not change between a frame's Layout and its other events: work that finished
            // meanwhile is taken at Layout only.
            if (Event.current.type == EventType.Layout)
            {
                TakeFinishedWork();
                Look();
            }
            int chosen = GUILayout.Toolbar(tab, Tabs);
            if (chosen != tab)
            {
                tab = chosen;
                GUIUtility.keyboardControl = 0;
            }
            DrawWork();
            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (tab == 1) DrawBoss();
            else if (tab == 2) DrawBatch();
            else DrawLevel();
            if (!string.IsNullOrEmpty(message)) EditorGUILayout.HelpBox(message, messageType);
            EditorGUILayout.EndScrollView();
        }

        void DrawLevel()
        {
            DrawSource();
            if (draft != null)
            {
                DrawStatus();
                DrawTools();
                DrawGrid();
                DrawPalette();
                DrawSettings();
                DrawTray();
                DrawChecks();
                DrawIssues();
                DrawPreview();
            }
            DrawFiles();
            DrawMatrix();
        }

        // ---- Source ----

        void DrawSource()
        {
            EditorGUILayout.LabelField("Picture", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Import PNG…")) Later(ImportPng);
                if (GUILayout.Button("Import level JSON…")) Later(ImportJson);
                if (GUILayout.Button(new GUIContent("Start from…", "A small playable level of one mechanic, tray included, to change."), EditorStyles.popup)) StartMenu();
            }
            using (new EditorGUI.DisabledScope(draft == null || !draft.HasSource))
            {
                maxSide = EditorGUILayout.IntSlider(new GUIContent("Grid size (longer side)", "The image is shrunk so its longer side has this many cells."), maxSide, ImageScaler.MinSide, LevelValidator.MaxSide);
                maxColors = EditorGUILayout.IntSlider(new GUIContent("Max colors", "Colors are reduced to at most this many (cube-hunt's k-means)."), maxColors, 1, LevelValidator.MaxPalette);
                alphaThreshold = EditorGUILayout.IntSlider(new GUIContent("See-through below alpha", "Pixels less opaque than this become empty cells (cube-hunt: 128)."), alphaThreshold, 1, 255);
                if (GUILayout.Button("Read the image again (replaces edits)")) Run(() => draft.Requantize(maxSide, maxColors, alphaThreshold), "Picture read again.");
            }
            if (sourcePath != null) EditorGUILayout.LabelField("Source", Path.GetFileName(sourcePath), EditorStyles.miniLabel);
            EditorGUILayout.Space();
        }

        void ImportPng()
        {
            string path = EditorUtility.OpenFilePanel("Import PNG", "", "png");
            if (string.IsNullOrEmpty(path)) return;
            if (!TryReadPng(path, out byte[] rgba, out int w, out int h))
            {
                Say("Not a picture Unity can read: " + path, MessageType.Error);
                return;
            }
            // Texture2D rows run bottom to top.
            draft = LevelDraft.FromImage(rgba, w, h, bottomUp: true, name: Path.GetFileNameWithoutExtension(path), maxSide, maxColors, alphaThreshold);
            sourcePath = path;
            Opened();
            Say($"Imported {w} x {h} as {draft.Width} x {draft.Height} cells, {draft.Palette.Count} colors.", MessageType.Info);
        }

        void ImportJson()
        {
            string path = EditorUtility.OpenFilePanel("Import level", Directory.Exists(DraftsFolder) ? DraftsFolder : CatalogState.ContentFolder, "json");
            if (string.IsNullOrEmpty(path)) return;
            LevelDraft read = LevelDraft.FromJson(File.ReadAllText(path), out IReadOnlyList<LevelIssue> errors);
            if (read == null)
            {
                Say("Not a level file:\n" + string.Join("\n", errors.Select(e => $"{e.Path}: {e.Message}")), MessageType.Error);
                return;
            }
            draft = read;
            sourcePath = null;
            Opened();
            Say($"Imported {draft}.", MessageType.Info);
        }

        void StartMenu()
        {
            var menu = new GenericMenu();
            void Add(string label, string mechanic) => menu.AddItem(new GUIContent(label), false, () =>
            {
                draft = MechanicTemplates.Create(mechanic);
                sourcePath = null;
                Opened();
                Say($"A small level to start from: {draft}.", MessageType.Info);
            });
            Add("Classic", null);
            menu.AddSeparator("");
            foreach (MechanicDefinition m in Mechanics.All) Add(ObjectNames.NicifyVariableName(m.Name), m.Name);
            menu.ShowAsContext();
        }

        /// <summary>Another level is being edited: nothing found out about the last one holds.</summary>
        void Opened()
        {
            StopWork();
            brush = 0;
            mergeFrom = -1;
            editedStage = -1;
            crateColumn = crateRow = -1;
            pendingRoad = null;
            marked = IssueLocation.Level;
            report = null;
            replay = null;
            workResult = null;
        }

        // ---- Palette ----

        void DrawPalette()
        {
            EditorGUILayout.LabelField("Palette", EditorStyles.boldLabel);
            MarkSection(IssuePlace.Color);
            IReadOnlyList<ColorBalance> balance = draft.TrayBalance();
            for (int c = 0; c < draft.Palette.Count; c++)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    bool chosen = GUILayout.Toggle(brush == c, c == brush ? "Brush" : "Use", "Button", GUILayout.Width(52));
                    if (chosen) brush = c;
                    Color before = ToColor(draft.Palette[c]);
                    Color after = EditorGUILayout.ColorField(GUIContent.none, before, false, false, false, GUILayout.Width(60));
                    if (after != before) draft.SetPaletteColor(c, "#" + ColorUtility.ToHtmlStringRGB(after).ToLowerInvariant());
                    GUILayout.Label((marked.Place == IssuePlace.Color && marked.Color == c ? "► " : "") + draft.Palette[c], GUILayout.Width(76));
                    GUILayout.Label(new GUIContent(draft.IsGenerated && !balance[c].Even ? $"{balance[c].Cubes} / {balance[c].Trucks} !" : balance[c].Cubes.ToString(), "Cubes of the color (both layers) / its trucks in the tray, when they differ."), GUILayout.Width(66));
                    if (GUILayout.Button(mergeFrom == c ? "Pick target…" : "Merge into…", GUILayout.Width(90))) mergeFrom = mergeFrom == c ? -1 : c;
                    if (mergeFrom >= 0 && mergeFrom != c && GUILayout.Button("Here", GUILayout.Width(44)))
                    {
                        int from = mergeFrom;
                        mergeFrom = -1;
                        Run(() => draft.MergeColor(from, c), "Colors merged.");
                        GUIUtility.ExitGUI();
                    }
                }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Add color")) Run(() => brush = draft.AddColor("#ffffff"), "A white color was added; pick its color.");
                if (GUILayout.Button("Remove unused colors")) Run(() => draft.RemoveUnusedColors(), "Unused colors removed.");
            }
            brush = Mathf.Clamp(brush, 0, Mathf.Max(0, draft.Palette.Count - 1));
            EditorGUILayout.Space();
        }

        // ---- Settings ----

        void DrawSettings()
        {
            EditorGUILayout.LabelField("Level", EditorStyles.boldLabel);
            MarkSection(IssuePlace.Setting);
            draft.LevelId = EditorGUILayout.TextField(new GUIContent("Level id", "Lower-case letters, digits, '-' or '_'. Unique in the catalog."), draft.LevelId);
            draft.Name = EditorGUILayout.TextField("Name", draft.Name);
            draft.ThemeId = ThemePopup("Theme", draft.ThemeId);
            draft.Edges = (OpenEdges)EditorGUILayout.EnumPopup(new GUIContent("Open edges", "Where the trucks reach the picture: all four sides, three, or only the bottom."), draft.Edges);
            draft.SlotCount = EditorGUILayout.IntSlider("Slots", draft.SlotCount, LevelValidator.MinSlots, LevelValidator.MaxSlots);
            draft.Seed = EditorGUILayout.IntField(new GUIContent("Seed", "The generator's seed: the same settings always give the same tray."), draft.Seed);
            draft.Shuffle = Slider(new GUIContent("Shuffle", "How much the tray's order is mixed up (0: in peel order)."), draft.Shuffle, 3);
            draft.TargetWinRate = Slider(new GUIContent("Target win rate", "The share of random games the generator aims to be won (1: easy)."), draft.TargetWinRate, 1);
            using (new EditorGUI.DisabledScope(draft.TrayIsHandMade)) // a tray made by hand has the columns it has
                draft.Columns = EditorGUILayout.IntSlider("Tray columns", draft.Columns, LevelValidator.MinColumns, LevelValidator.MaxColumns);
            draft.Candidates = EditorGUILayout.IntSlider(new GUIContent("Candidates", "Trays tried to get near the target."), draft.Candidates, 1, Mathf.Max(64, draft.Candidates));
            DrawMechanicSettings();
            EditorGUILayout.Space();
        }

        // ---- Helpers ----

        /// <summary>A slider that leaves the value exactly as it is until it is moved (0.2 is not the float's 0.2), then in hundredths.</summary>
        static double Slider(GUIContent label, double value, float max)
        {
            float shown = (float)value, moved = EditorGUILayout.Slider(label, shown, 0, max);
            return moved == shown ? value : Math.Round(moved, 2);
        }

        /// <summary>Runs after this GUI event, outside the layout: for what opens a dialog or takes a while.</summary>
        void Later(Action action) => EditorApplication.delayCall += () =>
        {
            if (this == null) return; // closed meanwhile
            try
            {
                action();
            }
            catch (Exception e)
            {
                Say(e.Message, MessageType.Error);
            }
            Repaint();
        };

        /// <summary>The theme to choose, with the draft's own first when themes.json does not have it: showing it changes nothing.</summary>
        string ThemePopup(string label, string themeId)
        {
            string[] themes = ThemeIds();
            if (Array.IndexOf(themes, themeId) < 0) themes = new[] { themeId }.Concat(themes).ToArray();
            return themes[EditorGUILayout.Popup(label, Array.IndexOf(themes, themeId), themes)];
        }

        string[] ThemeIds() => Catalog == null ? new string[0] : Catalog.Themes.Themes.Select(t => t.ThemeId).ToArray();

        void Run(Action change, string done)
        {
            try
            {
                change();
                Say(done, MessageType.Info);
            }
            catch (Exception e)
            {
                Say(e.Message, MessageType.Error);
            }
        }

        void Say(string text, MessageType type)
        {
            message = text;
            messageType = type;
            Repaint();
        }

        static Color ToColor(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;
    }
}
