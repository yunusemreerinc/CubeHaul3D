using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;

namespace CubeHaul.Gameplay.Tutorial
{
    /// <summary>
    /// One run of the tutorial (Task 31, docs/TUTORIAL.md) over a game session of its level: which step is showing, which
    /// taps it takes (<see cref="CanTap"/>, the input filter) and when it moves on. A step moves on only on the event it
    /// waits for, as the session reports it: a crate tapped, a cube collected, the picture cleared. The rules are the
    /// classic ones; nothing here changes the game, it only refuses taps. Engine-free.
    /// </summary>
    public sealed class TutorialRun : IDisposable
    {
        readonly Action<int, int> onTapped;
        readonly Action<TruckMotion> onCollected;
        bool disposed;

        public TutorialRun(TutorialScript script, GameSession session)
        {
            Script = script ?? throw new ArgumentNullException(nameof(script));
            Session = session ?? throw new ArgumentNullException(nameof(session));
            onTapped = (col, slot) => OnTapped(slot);
            onCollected = _ => OnCollected();
            Session.CrateTapped += onTapped;
            Session.CubeCollected += onCollected;
        }

        public TutorialScript Script { get; }
        public GameSession Session { get; }
        /// <summary>The step showing; <see cref="TutorialScript.Steps"/>.Count once the run is over.</summary>
        public int StepIndex { get; private set; }
        public TutorialStep Step => StepIndex < Script.Steps.Count ? Script.Steps[StepIndex] : null;
        /// <summary>The picture was cleared: the tutorial was played to its end.</summary>
        public bool IsFinished { get; private set; }
        public bool IsSkipped { get; private set; }
        /// <summary>Finished or skipped: the steps take no more events.</summary>
        public bool IsOver => IsFinished || IsSkipped;

        /// <summary>The step changed (moved on, finished or skipped).</summary>
        public event Action<TutorialRun> Changed;

        /// <summary>
        /// The input filter: may the player tap this column now? In a tap step only a crate the step asks for whose
        /// cubes can be reached now (and that the game takes: a free slot); while watching, none; in the last step every
        /// tap, as in any level (the game refuses one with every slot full and says so).
        /// </summary>
        public bool CanTap(int col)
        {
            if (IsOver) return true;
            Crate front = Session.Game.State.Front(col);
            if (front == null) return false;
            switch (Step.Kind)
            {
                case TutorialStepKind.TapCrate:
                    return (Step.Color < 0 || front.Color == Step.Color) && Session.Game.State.CanTap(col) &&
                           Session.Game.Board.ReachableCount(front.Color) > 0;
                case TutorialStepKind.WaitCollect:
                    return false;
                default:
                    return true;
            }
        }

        /// <summary>The columns a tap step points at (the highlighted crates); none in the other steps. Cleared first.</summary>
        public int Targets(List<int> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            output.Clear();
            if (IsOver || Step.Kind != TutorialStepKind.TapCrate) return 0;
            for (int col = 0; col < Session.Game.State.ColumnCount; col++)
                if (CanTap(col)) output.Add(col);
            return output.Count;
        }

        /// <summary>The player skipped the rest. The game under it is left as it is.</summary>
        public void Skip()
        {
            if (IsOver) return;
            IsSkipped = true;
            StepIndex = Script.Steps.Count;
            Changed?.Invoke(this);
        }

        void OnTapped(int slot)
        {
            if (IsOver || Step.Kind != TutorialStepKind.TapCrate) return;
            // Only the crate the step asked for moves it on (a tap that did not go through the filter does not).
            Crate placed = Session.Game.State.SlotAt(slot);
            if (placed == null || (Step.Color >= 0 && placed.Color != Step.Color) || !CouldGo(placed.Color)) return;
            Advance();
        }

        /// <summary>The crate's trucks have a cube to go to: reachable now, or opened by a truck already out.</summary>
        bool CouldGo(int color) => Session.Game.Board.ReachableCount(color) > 0 || Session.Game.Board.OpensUp(color);

        void OnCollected()
        {
            if (IsOver) return;
            if (Session.Game.Status == GameStatus.Won)
            {
                IsFinished = true;
                StepIndex = Script.Steps.Count;
                Changed?.Invoke(this);
                return;
            }
            if (Step.Kind == TutorialStepKind.WaitCollect) Advance();
        }

        void Advance()
        {
            StepIndex++;
            Changed?.Invoke(this);
        }

        /// <summary>Stops listening to the session.</summary>
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Session.CrateTapped -= onTapped;
            Session.CubeCollected -= onCollected;
        }
    }

    /// <summary>When the game shows the tutorial by itself (Task 31): a player who has neither seen it nor won a level.</summary>
    public static class TutorialPolicy
    {
        /// <summary>
        /// At the first start: not finished or skipped (any version), and no level won yet. A player from before the
        /// tutorial (a schema 1 save with levels won) is not sent through it; Home's How to play plays it any time.
        /// </summary>
        public static bool ShouldStartOnLaunch(PlayerProgress progress) =>
            progress != null && progress.TutorialVersion == 0 && progress.CompletedCount == 0;
    }
}
