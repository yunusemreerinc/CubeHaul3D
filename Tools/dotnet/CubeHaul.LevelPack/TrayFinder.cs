using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;

namespace CubeHaul.LevelPack
{
    /// <summary>
    /// What <see cref="LevelBuilder.Build"/> gives for one picture and many settings, and win rates over many games, played
    /// with <see cref="FastGames"/>: the same trays and rates, sooner. A game that can no longer change the answer is not
    /// played. One for each picture and thread.
    /// </summary>
    sealed class TrayFinder
    {
        readonly PictureDefinition picture;
        readonly Dictionary<OpenEdges, (FastGames games, List<int>[] byColor, int[] layers, int maxLayer)> boards =
            new Dictionary<OpenEdges, (FastGames, List<int>[], int[], int)>();

        public TrayFinder(PictureDefinition picture)
        {
            this.picture = picture;
        }

        (FastGames games, List<int>[] byColor, int[] layers, int maxLayer) On(OpenEdges edges)
        {
            if (boards.TryGetValue(edges, out var b)) return b;
            int[] layers = PeelLayers.Of(picture, edges);
            var byColor = new List<int>[picture.Palette.Length];
            for (int c = 0; c < byColor.Length; c++) byColor[c] = new List<int>();
            int maxLayer = 0;
            for (int i = 0; i < layers.Length; i++)
            {
                if (picture.Cells[i] != Cells.Empty) byColor[picture.Cells[i]].Add(i);
                maxLayer = Math.Max(maxLayer, layers[i]);
            }
            foreach (List<int> own in byColor) own.Sort((p, q) => layers[p] != layers[q] ? layers[p].CompareTo(layers[q]) : p.CompareTo(q));
            return boards[edges] = (new FastGames(picture, edges), byColor, layers, maxLayer);
        }

        /// <summary>
        /// The tray <see cref="LevelBuilder.Build"/> makes with these options, and its win rate over
        /// <see cref="RandomPlayer.DefaultGames"/> games; null when it is not one the greedy player wins.
        /// </summary>
        public TrayDefinition Build(GenerationOptions options, out double winRate)
        {
            FastGames games = On(options.Edges).games;
            double target = options.TargetWinRate;
            TrayDefinition best = null;
            double bestRate = 0;
            for (int k = 0; k < options.Candidates; k++)
            {
                TrayDefinition tray = Generate(options.With(options.Seed + (long)k * LevelBuilder.CandidateSeedStep, options.Shuffle));
                games.SetTray(tray, options.SlotCount);
                if (!games.PlayGreedy()) continue;
                // Closer to the target than the best so far, or it does not matter how the rest of its games end.
                double toBeat = best == null ? double.PositiveInfinity : Math.Abs(bestRate - target);
                int wins = Wins(games, RandomPlayer.DefaultGames, options.Seed, w => Math.Abs(w - target) < toBeat);
                if (wins < 0) continue;
                best = tray;
                bestRate = (double)wins / RandomPlayer.DefaultGames;
                if (Math.Abs(bestRate - target) < LevelBuilder.TargetTolerance) break;
            }
            for (int k = 1; best == null && k <= LevelBuilder.FallbackSteps; k++)
            {
                TrayDefinition tray = Generate(options.With(options.Seed + k, options.Shuffle * (1 - k / (double)LevelBuilder.FallbackSteps)));
                games.SetTray(tray, options.SlotCount);
                if (!games.PlayGreedy()) continue;
                best = tray;
                bestRate = (double)Wins(games, RandomPlayer.DefaultGames, options.Seed, _ => true) / RandomPlayer.DefaultGames;
            }
            winRate = bestRate;
            return best;
        }

        /// <summary>
        /// The tray's win rate over <paramref name="games"/> games (<see cref="RandomPlayer.WinRate(LevelDefinition, int, long, System.Threading.CancellationToken)"/>),
        /// or -1 as soon as no rate it can still end at is one that <paramref name="matters"/>.
        /// </summary>
        public double WinRate(TrayDefinition tray, OpenEdges edges, int slotCount, int games, long seed, Func<double, bool> matters)
        {
            FastGames g = On(edges).games;
            g.SetTray(tray, slotCount);
            int wins = Wins(g, games, seed, matters);
            return wins < 0 ? -1 : (double)wins / games;
        }

        static int Wins(FastGames g, int games, long seed, Func<double, bool> matters)
        {
            // next[w]: the least number of wins, w or more, that matters.
            var next = new int[games + 2];
            next[games + 1] = int.MaxValue;
            for (int w = games; w >= 0; w--) next[w] = matters((double)w / games) ? w : next[w + 1];
            int wins = 0;
            for (int k = 0; k < games; k++)
            {
                if (next[wins] > wins + games - k) return -1;
                if (g.PlayRandom(seed + k * 101L)) wins++;
            }
            return next[wins] == wins ? wins : -1;
        }

        /// <summary><see cref="LevelGenerator.Generate"/>, with the picture's layers worked out once.</summary>
        TrayDefinition Generate(GenerationOptions options)
        {
            (_, List<int>[] byColor, int[] layers, int maxLayer) = On(options.Edges);
            var rng = new Mulberry32(options.Seed);
            int total = 0;
            foreach (List<int> own in byColor) total += own.Count;
            CrateSizes sizes = CrateSizes.For(total, options);
            var blocks = new List<BlockDefinition>();
            var times = new List<double>();
            for (int color = 0; color < byColor.Length; color++)
            {
                List<int> own = byColor[color];
                if (own.Count == 0) continue;
                int offset = 0;
                foreach (int size in LevelGenerator.SplitCount(own.Count, sizes, rng))
                {
                    times.Add(layers[own[offset]]);
                    blocks.Add(new BlockDefinition(blocks.Count, color, size));
                    offset += size;
                }
            }
            double noise = options.Shuffle * (maxLayer + 1);
            var order = new int[blocks.Count];
            for (int k = 0; k < order.Length; k++)
            {
                times[k] += rng.Next() * noise;
                order[k] = k;
            }
            Array.Sort(order, (p, q) => times[p] != times[q] ? times[p].CompareTo(times[q]) : p.CompareTo(q));

            int columns = options.Columns;
            var cols = new List<BlockDefinition>[columns];
            var indices = new int[columns];
            for (int c = 0; c < columns; c++)
            {
                cols[c] = new List<BlockDefinition>();
                indices[c] = c;
            }
            for (int i = 0; i < order.Length; i += columns)
            {
                int[] deal = LevelGenerator.Shuffled(indices, rng);
                // The shorter columns first, in the shuffled order (stable).
                for (int a = 1; a < deal.Length; a++)
                {
                    int x = deal[a], b = a - 1;
                    for (; b >= 0 && cols[deal[b]].Count > cols[x].Count; b--) deal[b + 1] = deal[b];
                    deal[b + 1] = x;
                }
                for (int k = 0; k < columns && i + k < order.Length; k++) cols[deal[k]].Add(blocks[order[i + k]]);
            }
            var result = new BlockDefinition[columns][];
            for (int c = 0; c < columns; c++) result[c] = cols[c].ToArray();
            return new TrayDefinition { Columns = result };
        }

        /// <summary>Whether two trays are the same, crate for crate.</summary>
        public static bool Same(TrayDefinition a, TrayDefinition b)
        {
            if (a.Columns.Length != b.Columns.Length) return false;
            for (int c = 0; c < a.Columns.Length; c++)
            {
                if (a.Columns[c].Length != b.Columns[c].Length) return false;
                for (int k = 0; k < a.Columns[c].Length; k++)
                {
                    BlockDefinition p = a.Columns[c][k], q = b.Columns[c][k];
                    if (p.Id != q.Id || p.Color != q.Color || p.Count != q.Count) return false;
                }
            }
            return true;
        }
    }
}
