using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using CubeHaul.Presentation.Session;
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
    /// </summary>
    public sealed class LevelEditorWindow : EditorWindow, ISerializationCallbackReceiver
    {
        const string ContentFolder = "Assets/_CubeHaul/Levels/Content";
        const string ThemesPath = "Assets/_CubeHaul/Levels/themes.json";
        const string LockPath = "Assets/_CubeHaul/Levels/published-levels.json";
        const string ShelfFolder = "LevelShelf/Content";

        LevelDraft draft;
        string sourcePath;
        int maxSide = LevelDraft.DefaultMaxSide, maxColors = LevelDraft.DefaultMaxColors, alphaThreshold = ImageQuantizer.DefaultAlphaThreshold;
        int brush;
        int mergeFrom = -1;
        int randomGames = RandomPlayer.DefaultGames;
        string generateResult, greedyResult, winRateResult, message;
        MessageType messageType = MessageType.Info;
        Vector2 scroll;
        Texture2D checker;
        // Entering and leaving Play Mode reloads the scripts: the draft is kept as its JSON through the reload.
        [SerializeField] string draftJson;

        [MenuItem("CubeHaul/Level Editor")]
        public static void Open() => GetWindow<LevelEditorWindow>("Level Editor").minSize = new Vector2(420, 560);

        public LevelDraft Draft => draft;

        void OnDisable()
        {
            if (checker != null) DestroyImmediate(checker);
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
        }

        public void OnAfterDeserialize()
        {
            if (draft != null || string.IsNullOrEmpty(draftJson)) return;
            draft = LevelDraft.FromJson(draftJson, out _);
            if (draft == null) Say("The level being edited could not be kept through the script reload (its id or settings were not valid yet).", MessageType.Warning);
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
            scroll = EditorGUILayout.BeginScrollView(scroll);
            DrawSource();
            if (draft != null)
            {
                DrawGrid();
                DrawPalette();
                DrawSettings();
                DrawChecks();
                DrawProblems();
            }
            DrawFiles();
            if (!string.IsNullOrEmpty(message)) EditorGUILayout.HelpBox(message, messageType);
            EditorGUILayout.EndScrollView();
        }

        // ---- Source ----

        void DrawSource()
        {
            EditorGUILayout.LabelField("Picture", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Import PNG…")) ImportPng();
                if (GUILayout.Button("Import level JSON…")) ImportJson();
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
            brush = 0;
            generateResult = greedyResult = winRateResult = null;
            Say($"Imported {w} x {h} as {draft.Width} x {draft.Height} cells, {draft.Palette.Count} colors.", MessageType.Info);
        }

        void ImportJson()
        {
            string path = EditorUtility.OpenFilePanel("Import level", ContentFolder, "json");
            if (string.IsNullOrEmpty(path)) return;
            LevelDraft read = LevelDraft.FromJson(File.ReadAllText(path), out IReadOnlyList<LevelIssue> errors);
            if (read == null)
            {
                Say("Not a level file:\n" + string.Join("\n", errors.Select(e => $"{e.Path}: {e.Message}")), MessageType.Error);
                return;
            }
            draft = read;
            sourcePath = null;
            brush = 0;
            ClearResults();
            Say($"Imported {draft}.", MessageType.Info);
        }

        // ---- Grid: preview and painting, no Play Mode ----

        void DrawGrid()
        {
            EditorGUILayout.LabelField($"Grid {draft.Width} x {draft.Height}, {draft.CubeCount} cubes   (left: paint with the brush, right: erase)", EditorStyles.miniBoldLabel);
            float available = Mathf.Max(100, position.width - 30);
            float cell = Mathf.Clamp(Mathf.Floor(available / Mathf.Max(1, draft.Width)), 3, 16);
            Rect area = GUILayoutUtility.GetRect(cell * draft.Width, cell * draft.Height, GUILayout.ExpandWidth(false));
            if (Event.current.type == EventType.Repaint)
            {
                Color[] palette = draft.Palette.Select(ToColor).ToArray();
                for (int y = 0; y < draft.Height; y++)
                    for (int x = 0; x < draft.Width; x++)
                    {
                        var r = new Rect(area.x + x * cell, area.y + y * cell, cell, cell);
                        int c = draft.CellAt(x, y);
                        if (c < 0) DrawEmpty(r);
                        else EditorGUI.DrawRect(new Rect(r.x, r.y, cell - (cell >= 6 ? 1 : 0), cell - (cell >= 6 ? 1 : 0)), palette[c]);
                    }
            }
            Event e = Event.current;
            if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && area.Contains(e.mousePosition))
            {
                int x = Mathf.FloorToInt((e.mousePosition.x - area.x) / cell), y = Mathf.FloorToInt((e.mousePosition.y - area.y) / cell);
                int color = e.button == 1 ? Cells.Empty : brush;
                if (draft.SetCell(x, y, color)) ClearResults();
                e.Use();
                Repaint();
            }
            EditorGUILayout.Space();
        }

        void DrawEmpty(Rect r)
        {
            // A light checkerboard: see-through, no cube.
            bool dark = ((int)(r.x / r.width) + (int)(r.y / r.height)) % 2 == 0;
            EditorGUI.DrawRect(r, dark ? new Color(0.78f, 0.78f, 0.78f) : new Color(0.9f, 0.9f, 0.9f));
        }

        // ---- Palette ----

        void DrawPalette()
        {
            EditorGUILayout.LabelField("Palette", EditorStyles.boldLabel);
            for (int c = 0; c < draft.Palette.Count; c++)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    bool chosen = GUILayout.Toggle(brush == c, c == brush ? "Brush" : "Use", "Button", GUILayout.Width(52));
                    if (chosen) brush = c;
                    Color before = ToColor(draft.Palette[c]);
                    Color after = EditorGUILayout.ColorField(GUIContent.none, before, false, false, false, GUILayout.Width(60));
                    if (after != before && draft.SetPaletteColor(c, "#" + ColorUtility.ToHtmlStringRGB(after).ToLowerInvariant())) ClearResults();
                    GUILayout.Label(draft.Palette[c], GUILayout.Width(70));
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
            draft.LevelId = EditorGUILayout.TextField(new GUIContent("Level id", "Lower-case letters, digits, '-' or '_'. Unique in the catalog."), draft.LevelId);
            draft.Name = EditorGUILayout.TextField("Name", draft.Name);
            string[] themes = ThemeIds();
            int theme = Array.IndexOf(themes, draft.ThemeId);
            int chosen = EditorGUILayout.Popup("Theme", Mathf.Max(0, theme), themes);
            if (themes.Length > 0) draft.ThemeId = themes[chosen];
            int v = draft.Version;
            draft.Edges = (OpenEdges)EditorGUILayout.EnumPopup(new GUIContent("Open edges", "Where the trucks reach the picture: all four sides, three, or only the bottom."), draft.Edges);
            draft.SlotCount = EditorGUILayout.IntSlider("Slots", draft.SlotCount, LevelValidator.MinSlots, LevelValidator.MaxSlots);
            draft.Seed = EditorGUILayout.IntField(new GUIContent("Seed", "The generator's seed: the same settings always give the same tray."), draft.Seed);
            draft.Shuffle = EditorGUILayout.Slider(new GUIContent("Shuffle", "How much the tray's order is mixed up (0: in peel order)."), (float)draft.Shuffle, 0, 3);
            draft.TargetWinRate = EditorGUILayout.Slider(new GUIContent("Target win rate", "The share of random games the generator aims to be won (1: easy)."), (float)draft.TargetWinRate, 0, 1);
            draft.Columns = EditorGUILayout.IntSlider("Tray columns", draft.Columns, LevelValidator.MinColumns, LevelValidator.MaxColumns);
            draft.Candidates = EditorGUILayout.IntSlider(new GUIContent("Candidates", "Trays tried to get near the target."), draft.Candidates, 1, 64);
            if (draft.Version != v) ClearResults();
            EditorGUILayout.Space();
        }

        // ---- Generate and check ----

        void DrawChecks()
        {
            EditorGUILayout.LabelField("Generate and check", EditorStyles.boldLabel);
            if (GUILayout.Button("Generate tray")) Generate();
            if (generateResult != null) EditorGUILayout.HelpBox(generateResult, draft.IsGenerated && draft.LastBuild != null && !draft.LastBuild.Verified ? MessageType.Warning : MessageType.None);
            using (new EditorGUI.DisabledScope(!draft.IsGenerated))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(new GUIContent("solveGreedy", "Does the simple player clear the board?")))
                    {
                        SolveResult g = draft.CheckGreedy().Value;
                        greedyResult = g.Solved ? $"Solved by the greedy player: {g.Taps} taps, {g.Ticks} ticks." : $"Not solved by the greedy player (gave up after {g.Ticks} ticks).";
                    }
                    randomGames = EditorGUILayout.IntField(randomGames, GUILayout.Width(50));
                    if (GUILayout.Button(new GUIContent("randomWinRate", "The share of random games won: an estimate of the difficulty.")))
                    {
                        double rate = draft.RandomWinRate(Mathf.Clamp(randomGames, 1, 2000)).Value;
                        winRateResult = $"{rate:P0} of {randomGames} random games won: about {DifficultyLabels.ToJson(DifficultyLabels.FromWinRate(rate))}.";
                    }
                }
            }
            if (greedyResult != null) EditorGUILayout.LabelField(greedyResult, EditorStyles.wordWrappedMiniLabel);
            if (winRateResult != null) EditorGUILayout.LabelField(winRateResult, EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.Space();
        }

        void Generate()
        {
            try
            {
                EditorUtility.DisplayProgressBar("Level Editor", "Generating the tray…", 0.5f);
                BakeResult baked = draft.Generate();
                DifficultyMetadata d = draft.Difficulty;
                // With mechanics the generator's own check is for the classic picture; the verdict is the solver's, with the rules.
                string verdict = baked.RulesCheck.HasValue
                    ? (baked.Verified ? "Verified solvable with its mechanics" : "NOT verified solvable with its mechanics")
                    : (baked.Verified ? "Verified solvable" : "NOT verified solvable");
                generateResult = $"{verdict}: {draft.Tray.Columns.Length} columns, {draft.Tray.BlockCount} crates. " +
                                 $"Win rate {d.WinRate:P0} ({DifficultyLabels.ToJson(d.Label)}), greedy {(d.Greedy != null && d.Greedy.Solved ? "solves it" : "does not solve it")}.";
                greedyResult = winRateResult = null;
            }
            catch (Exception e)
            {
                Say("Could not generate: " + e.Message, MessageType.Error);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        void DrawProblems()
        {
            List<string> problems = draft.Problems();
            if (CatalogThemes()?.Find(draft.ThemeId) == null) problems.Add($"theme \"{draft.ThemeId}\" is not in themes.json: it cannot be added to the catalog");
            if (problems.Count > 0) EditorGUILayout.HelpBox(string.Join("\n", problems), MessageType.Warning);
            else EditorGUILayout.HelpBox("Ready: a playable level.", MessageType.Info);
        }

        // ---- Files ----

        void DrawFiles()
        {
            EditorGUILayout.LabelField("Level file", EditorStyles.boldLabel);
            bool ready = draft != null && draft.Problems().Count == 0;
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(draft == null))
                    if (GUILayout.Button("Export JSON…")) ExportJson();
                using (new EditorGUI.DisabledScope(!ready))
                {
                    if (GUILayout.Button("Add to catalog")) AddToCatalog();
                    if (GUILayout.Button("Test in Play Mode")) TestInPlayMode();
                }
            }
        }

        void ExportJson()
        {
            string path = EditorUtility.SaveFilePanel("Export level", ContentFolder, draft.LevelId + LevelFiles.Extension, "json");
            if (string.IsNullOrEmpty(path)) return;
            File.WriteAllText(path, draft.ToJson());
            AssetDatabase.Refresh();
            Say("Exported " + path + (draft.IsGenerated ? "." : " (no tray yet: the game cannot play it until it is generated)."), draft.IsGenerated ? MessageType.Info : MessageType.Warning);
        }

        /// <summary>
        /// Writes the level into Levels/Content (the next number), lists it last in its theme, rebuilds the level library
        /// and publishes it in the published-levels lock.
        /// </summary>
        void AddToCatalog()
        {
            if (draft.HasMechanics)
            {
                // Levels with mechanics (Tasks 42–47) are published only with an approved content plan (docs/MECHANICS.md).
                Say("A level with mystery, iced, locked or stacked cubes, multi-color crates or road openings is not added to the catalog yet: export it, or test it in Play Mode.", MessageType.Warning);
                return;
            }
            string[] files = Directory.GetFiles(ContentFolder, "*" + LevelFiles.Extension);
            LevelRepository repo = LevelRepository.LoadDirectory(ContentFolder);
            if (repo.IndexOf(draft.LevelId) >= 0)
            {
                Say($"The catalog already has a level \"{draft.LevelId}\"; give this one another id.", MessageType.Error);
                return;
            }
            ThemeSet themes = CatalogThemes();
            if (themes?.Find(draft.ThemeId) == null)
            {
                Say($"No theme \"{draft.ThemeId}\" in themes.json.", MessageType.Error);
                return;
            }
            // Numbered after the shelved levels too (LevelShelf/, docs/LEVEL_PACK.md §6): a theme brought back keeps its files' names.
            string[] shelved = Directory.Exists(ShelfFolder) ? Directory.GetFiles(ShelfFolder, "*" + LevelFiles.Extension) : new string[0];
            string fileName = LevelFiles.NextFileName(files.Concat(shelved), draft.LevelId);
            if (!EditorUtility.DisplayDialog("Add to catalog", $"Write {fileName}, play it last in {themes.Find(draft.ThemeId).Name}, and publish it?", "Add", "Cancel")) return;
            string path = ContentFolder + "/" + fileName;
            File.WriteAllText(path, draft.ToJson());
            File.WriteAllText(ThemesPath, ThemeSet.Write(themes.WithLevel(draft.ThemeId, draft.LevelId)));
            // Published: new levels go at the end of the lock, the published ones untouched.
            LevelRepository all = LevelRepository.LoadDirectory(ContentFolder);
            List<PublishedLevel> published = File.Exists(LockPath) ? PublishedLevels.Read(File.ReadAllText(LockPath)) : new List<PublishedLevel>();
            PublishedLevels.Compare(published, PublishedLevels.Of(all), out List<PublishedLevel> added);
            File.WriteAllText(LockPath, PublishedLevels.Write(published.Concat(added).ToList()));
            AssetDatabase.Refresh();
            GameSceneBuilder.EnsureLevelLibrary();
            Say($"Added {fileName} to {draft.ThemeId}. Commit it with its .meta, themes.json, published-levels.json and LevelLibrary.asset.", MessageType.Info);
        }

        void TestInPlayMode()
        {
            EditorTestLevel.Put(draft.ToJson());
            if (EditorApplication.isPlaying)
            {
                Say("Stop Play Mode first, then test again.", MessageType.Warning);
                return;
            }
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != GameSceneBuilder.ScenePath) GameSceneBuilder.Open();
            EditorApplication.EnterPlaymode();
        }

        // ---- Helpers ----

        static ThemeSet CatalogThemes() => File.Exists(ThemesPath) ? ThemeSet.Read(File.ReadAllText(ThemesPath)) : null;

        static string[] ThemeIds()
        {
            ThemeSet set = CatalogThemes();
            return set == null ? new[] { "default" } : set.Themes.Select(t => t.ThemeId).ToArray();
        }

        void Run(Action change, string done)
        {
            try
            {
                change();
                ClearResults();
                Say(done, MessageType.Info);
            }
            catch (Exception e)
            {
                Say(e.Message, MessageType.Error);
            }
        }

        void ClearResults()
        {
            if (draft != null && draft.IsGenerated) return;
            generateResult = greedyResult = winRateResult = null;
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
