using System;
using System.Threading;
using System.Threading.Tasks;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Daily
{
    /// <summary>
    /// Today's puzzle, made in the background (Task 51, docs/DAILY.md): the day from the clock, the puzzle on a worker
    /// thread (a second or so on a phone) and kept until another day is asked for. Asked again for the same day it gives
    /// the same puzzle; after the game was closed it makes the same one again. No network. Used from one thread.
    /// </summary>
    public sealed class DailyService : IDisposable
    {
        readonly DailyPool pool;
        readonly Func<string, LevelDefinition> find;
        readonly Func<DateTime> utcNow;
        readonly Func<LevelDefinition, CancellationToken, LevelDefinition> bake;
        CancellationTokenSource cancel;
        Task<DailyPuzzle> task;
        DailyDay taskDay;

        /// <param name="find">A copy of the game's level with this id, or null. Called from the worker thread.</param>
        /// <param name="utcNow">The clock (null: the device's).</param>
        public DailyService(DailyPool pool, Func<string, LevelDefinition> find, Func<DateTime> utcNow = null,
            Func<LevelDefinition, CancellationToken, LevelDefinition> bake = null)
        {
            this.pool = pool ?? throw new ArgumentNullException(nameof(pool));
            this.find = find ?? throw new ArgumentNullException(nameof(find));
            this.utcNow = utcNow ?? (() => DateTime.UtcNow);
            this.bake = bake;
        }

        public DailyDay Today => DailyDay.Of(utcNow());
        public TimeSpan UntilNext => DailyDay.UntilNext(utcNow());

        /// <summary>A puzzle is being made (of today, or of the day it was asked on).</summary>
        public bool IsPreparing => task != null && !task.IsCompleted;
        /// <summary>The last one asked for could not be made; <see cref="Prepare"/> tries again.</summary>
        public bool HasFailed => task != null && task.IsCompleted && Result == null;

        DailyPuzzle Result => task != null && task.Status == TaskStatus.RanToCompletion ? task.Result : null;

        /// <summary>Today's puzzle if it is made, else null.</summary>
        public DailyPuzzle Ready => Result is DailyPuzzle p && p.Day == Today ? p : null;

        /// <summary>Starts making today's puzzle unless it is made or being made.</summary>
        public void Prepare()
        {
            DailyDay today = Today;
            if (task != null && taskDay == today && !HasFailed) return;
            Stop();
            cancel = new CancellationTokenSource();
            CancellationToken token = cancel.Token;
            taskDay = today;
            task = Task.Run(() => DailyGenerator.Create(today, pool, find, token, bake), token);
        }

        /// <summary>Waits for the one being made (tests, tools): today's puzzle, or null.</summary>
        public DailyPuzzle Wait()
        {
            Prepare();
            try
            {
                task.Wait();
            }
            catch (AggregateException)
            {
                // HasFailed says so.
            }
            return Ready;
        }

        void Stop()
        {
            if (cancel == null) return;
            // Not disposed: the worker may still look at the token.
            cancel.Cancel();
            cancel = null;
            task = null;
        }

        public void Dispose() => Stop();
    }
}
