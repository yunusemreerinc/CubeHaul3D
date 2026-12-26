using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;

namespace CubeHaul.Levels.Editing
{
    /// <summary>One file of a batch: a level file's text, or a PNG picture's bytes.</summary>
    public sealed class BatchSource
    {
        public BatchSource(string name, byte[] bytes)
        {
            Name = name;
            Bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
        }

        /// <summary>The file's name; one ending in .png is a picture.</summary>
        public string Name { get; }
        public byte[] Bytes { get; }
        public bool IsPicture => Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
    }

    public sealed class BatchOptions
    {
        /// <summary>The theme every level gets, or null: a level file keeps its own.</summary>
        public string ThemeId { get; set; }
        /// <summary>How a picture is read.</summary>
        public int MaxSide { get; set; } = LevelDraft.DefaultMaxSide;
        public int MaxColors { get; set; } = LevelDraft.DefaultMaxColors;
        public int AlphaThreshold { get; set; } = ImageQuantizer.DefaultAlphaThreshold;
        /// <summary>Generate the tray of a level that has none (pictures never have one).</summary>
        public bool Bake { get; set; } = true;
        public VerifyOptions Verify { get; set; } = new VerifyOptions();
        /// <summary>Ids that are taken (the game's, the shelf's): a level using one is marked, not changed.</summary>
        public ICollection<string> TakenIds { get; set; }
    }

    /// <summary>What became of one file of a batch.</summary>
    public sealed class BatchItem
    {
        public string Name { get; internal set; }
        /// <summary>The level, ready to look at or edit; null when the file could not be read.</summary>
        public LevelDraft Draft { get; internal set; }
        /// <summary>The check's report; null when it did not get that far.</summary>
        public VerifyReport Report { get; internal set; }
        /// <summary>Its tray was generated here.</summary>
        public bool Baked { get; internal set; }
        /// <summary>What keeps it from being ready; empty when it is.</summary>
        public List<string> Problems { get; } = new List<string>();
        public bool Ready => Problems.Count == 0 && Report != null && Report.ByGreedy;

        public override string ToString() => $"{Name}: {(Ready ? "ready" : string.Join("; ", Problems))}";
    }

    /// <summary>
    /// Many levels at once (Task 59, docs/LEVEL_EDITOR.md): each file of a folder read (a level file, or a picture made into
    /// a level), given a theme, its tray generated if it has none, checked and measured, as the editor does for one. Nothing
    /// is written and no source file is changed; a bad file is reported and the rest go on. Engine-free.
    /// </summary>
    public static class LevelBatch
    {
        /// <summary>The folder's level files and pictures, by name.</summary>
        public static List<BatchSource> Read(string folder) => Directory.GetFiles(folder)
            .Where(f => f.EndsWith(LevelFiles.Extension, StringComparison.OrdinalIgnoreCase) || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => Path.GetFileName(f), LevelFileOrder.Instance)
            .Select(f => new BatchSource(Path.GetFileName(f), File.ReadAllBytes(f))).ToList();

        /// <param name="done">Called after each file with how many are done; on the calling thread.</param>
        /// <param name="cancel">Stops after the file at work; the files not reached are listed as cancelled.</param>
        public static List<BatchItem> Run(IReadOnlyList<BatchSource> sources, BatchOptions options = null, Action<int, BatchItem> done = null, CancellationToken cancel = default)
        {
            if (sources == null) throw new ArgumentNullException(nameof(sources));
            options = options ?? new BatchOptions();
            var items = new List<BatchItem>();
            var ids = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (BatchSource source in sources)
            {
                var item = new BatchItem { Name = source.Name };
                items.Add(item);
                if (cancel.IsCancellationRequested) item.Problems.Add("cancelled before it was checked");
                else
                {
                    try
                    {
                        Do(source, item, options, ids, cancel);
                    }
                    catch (OperationCanceledException)
                    {
                        item.Problems.Add("cancelled");
                    }
                    catch (Exception e) when (e is FormatException || e is NotSupportedException || e is ArgumentException || e is InvalidOperationException || e is IOException)
                    {
                        item.Problems.Add(e.Message);
                    }
                }
                done?.Invoke(items.Count, item);
            }
            return items;
        }

        static void Do(BatchSource source, BatchItem item, BatchOptions options, Dictionary<string, string> ids, CancellationToken cancel)
        {
            LevelDraft draft;
            if (source.IsPicture)
            {
                RgbaImage image = PngCodec.Decode(source.Bytes);
                draft = LevelDraft.FromImage(image.Rgba, image.Width, image.Height, false, Path.GetFileNameWithoutExtension(source.Name), options.MaxSide, options.MaxColors, options.AlphaThreshold);
            }
            else
            {
                draft = LevelDraft.FromJson(System.Text.Encoding.UTF8.GetString(source.Bytes), out IReadOnlyList<LevelIssue> errors);
                if (draft == null)
                {
                    foreach (LevelIssue e in errors) item.Problems.Add(e.ToString());
                    return;
                }
            }
            item.Draft = draft;
            if (!string.IsNullOrEmpty(options.ThemeId)) draft.ThemeId = options.ThemeId;
            if (ids.TryGetValue(draft.LevelId, out string first)) item.Problems.Add($"level id \"{draft.LevelId}\" is used by {first} too");
            else ids.Add(draft.LevelId, source.Name);
            if (options.TakenIds != null && options.TakenIds.Contains(draft.LevelId)) item.Problems.Add($"level id \"{draft.LevelId}\" is already in the game or on the shelf");
            if (!draft.IsGenerated && options.Bake)
            {
                draft.Generate(cancel);
                item.Baked = true;
            }
            foreach (DraftIssue i in draft.Issues())
                if (i.IsError) item.Problems.Add($"{i.Location}: {i.Message}");
            if (!draft.IsGenerated) return;
            item.Report = LevelVerifier.Verify(draft.ToDefinition(), options.Verify, cancel);
            if (item.Report.State != VerifyState.Invalid && !item.Report.ByGreedy) item.Problems.Add(item.Report.ToString());
            if (draft.Difficulty == null) draft.TakeDifficulty(item.Report);
        }
    }
}
