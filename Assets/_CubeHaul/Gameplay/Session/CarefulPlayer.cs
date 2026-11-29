using System;
using CubeHaul.Domain;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Gameplay.Session
{
    /// <summary>
    /// A careful player for sample play-throughs of whole levels in the game's session (Task 22), with the trucks'
    /// timing as the scene has it. It taps a crate only when every cube it carries can be reached now, after what the
    /// crates already docked of that color still need; among those, the color with the most reachable cubes per docked
    /// crate of it (solveGreedy's score). When nothing moves and no docked crate can load, it taps solveGreedy's forced
    /// choice. It never uses +1 Slot. It wins every shipped level at every speed (StarterPackTests), where
    /// <see cref="AutoPlayer"/> (the scene's demo mode) needs the booster on some and loses Rocket.
    /// </summary>
    public static class CarefulPlayer
    {
        /// <summary>The taps made before one frame's <see cref="GameSession.Advance"/>; <paramref name="tap"/> taps a column (the session's by default).</summary>
        public static int Act(GameSession session, Func<int, int> tap = null)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            tap = tap ?? session.Tap;
            GameEngine g = session.Game;
            GameState s = g.State;
            int taps = 0;
            while (g.Status == GameStatus.Playing && s.HasFreeSlot())
            {
                int col = SafeColumn(s, g.Board);
                if (col < 0 || tap(col) < 0) break;
                taps++;
            }
            if (g.Status == GameStatus.Playing && s.HasFreeSlot() && session.TrucksOut == 0 && !AnySlotCanLoad(s))
            {
                int col = GreedySolver.ChooseTap(s, true);
                if (col >= 0 && tap(col) >= 0) taps++;
            }
            return taps;
        }

        /// <summary>Plays to the end: Act, then Advance, until won with every truck home or stuck (or <paramref name="maxFrames"/>).</summary>
        public static GameStatus Play(GameSession session, double frameSeconds, int maxFrames = 400_000)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            for (int f = 0; f < maxFrames; f++)
            {
                if (session.Game.Status == GameStatus.Won && session.TrucksOut == 0) break;
                if (session.Game.Status == GameStatus.Stuck) break;
                Act(session);
                session.Advance(frameSeconds);
            }
            return session.Game.Status;
        }

        /// <summary>The column whose front crate can be loaded in full with the cubes reachable now; -1 if none.</summary>
        public static int SafeColumn(GameState s, Board board)
        {
            int best = -1;
            double bestScore = double.NegativeInfinity;
            for (int c = 0; c < s.ColumnCount; c++)
            {
                Crate front = s.Front(c);
                if (front == null) continue;
                int docked = 0, still = 0;
                for (int k = 0; k < s.SlotCount; k++)
                {
                    Crate slot = s.SlotAt(k);
                    if (slot == null || slot.Color != front.Color) continue;
                    docked++;
                    still += slot.Count;
                }
                int reach = board.ReachableCount(front.Color);
                if (reach - still < front.Count) continue;
                double score = reach / (1.0 + docked);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = c;
                }
            }
            return best;
        }

        static bool AnySlotCanLoad(GameState s)
        {
            for (int k = 0; k < s.SlotCount; k++)
                if (s.SlotCanEat(k)) return true;
            return false;
        }
    }
}
