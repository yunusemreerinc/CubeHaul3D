using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Shuffle;

namespace CubeHaul.Gameplay.Undo
{
    /// <summary>Why the last move cannot be undone now (<see cref="UndoBlock.None"/>: it can).</summary>
    public enum UndoBlock
    {
        None = 0,
        /// <summary>No crate has been tapped yet in this game.</summary>
        NothingToUndo,
        /// <summary>The last move was undone already; only one move goes back.</summary>
        AlreadyUndone,
        /// <summary>+1 Slot was used after the move: undoing it would give the booster back.</summary>
        SlotAddedSince,
        /// <summary>The picture is complete: a won level is saved and stays won.</summary>
        Won,
        /// <summary>Not while the level waits on its start screen, a menu is over it or it is paused.</summary>
        NotPlaying,
        /// <summary>Not during the tutorial.</summary>
        Locked,
        /// <summary>Every undo of this level is used (a limit set on the booster policy).</summary>
        NoneLeft,
        /// <summary>A Wild Truck was sent after the move (Task 34): undoing the move would give it back.</summary>
        WildTruckSince,
        /// <summary>The tray was shuffled after the move (Task 35): undoing the move would give the shuffle back.</summary>
        ShuffleSince,
        /// <summary>Not enough coins for it (the economy on, Task 37, docs/ECONOMY.md); nothing is paid.</summary>
        NoCoins,
        /// <summary>A challenge level (Task 49, docs/CHALLENGE.md) that does not allow this tactic.</summary>
        NotInChallenge,
        /// <summary>A challenge level whose tactic budget cannot pay for it (Task 49); nothing is spent.</summary>
        NoBudget,
    }

    /// <summary>
    /// A frozen copy of a <see cref="GameSession"/> (Task 33, docs/UNDO.md): everything that decides how the game goes
    /// on (board, claims, tray, slots, cooldowns, crates flying, every truck where it is, speed, clocks, +1 Slot flag),
    /// and the real seconds the frame clock had counted but not stepped. Nothing in a scene is kept: the views rebuild
    /// from the session. It never changes after it is taken, and every <see cref="Restore"/> is a new copy, so playing a
    /// restored session never touches it. Engine-free.
    /// </summary>
    public sealed class SessionCheckpoint
    {
        readonly GameSession frozen;

        SessionCheckpoint(GameSession of, double clockRemainder)
        {
            frozen = of.Copy();
            ClockRemainder = clockRemainder;
        }

        /// <summary>The session as it is now.</summary>
        public static SessionCheckpoint Of(GameSession session, double clockRemainder = 0)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            return new SessionCheckpoint(session, double.IsNaN(clockRemainder) || clockRemainder < 0 ? 0 : clockRemainder);
        }

        /// <summary>Real seconds the frame clock had counted but not yet stepped (FixedStepClock.Remainder).</summary>
        public double ClockRemainder { get; }
        /// <summary>The session's steps so far when it was taken.</summary>
        public long Frames => frozen.Frames;
        public GameStatus Status => frozen.Game.Status;

        /// <summary>A new session exactly as this one was taken (<see cref="GameSession.IsRestored"/>): a copy each time.</summary>
        public GameSession Restore()
        {
            GameSession s = frozen.Copy();
            s.IsRestored = true;
            return s;
        }
    }

    /// <summary>
    /// Undo the last move (Task 33, docs/UNDO.md). Every successful crate tap made through <see cref="Tap"/> first
    /// freezes the session as it was just before it (<see cref="SessionCheckpoint"/>); <see cref="Undo"/> gives a new
    /// session made from that checkpoint, which replaces the one being played. Only the last move goes back, once:
    /// <list type="bullet">
    /// <item>a tap that was refused (an empty column, every slot full, the game over) keeps the checkpoint before;</item>
    /// <item>+1 Slot, a Wild Truck (Task 34) or a Shuffle (Task 35) after the move drops it (undoing it would give the
    /// booster back);</item>
    /// <item>a won game cannot go back (the level is saved as won);</item>
    /// <item>a stuck game can: it is not saved, and going back a move is what undo is for;</item>
    /// <item>a session other than the one the move was made in (a restart, another level) has nothing to undo.</item>
    /// </list>
    /// Its cost is not kept here: whoever offers undo records a use (BoosterPolicy) after <see cref="Undo"/> worked, and
    /// the restored session does not hold it, so undoing never gives a use, a booster or a reward back. Engine-free.
    /// </summary>
    public sealed class SessionUndo
    {
        GameSession owner;
        SessionCheckpoint checkpoint;
        UndoBlock gone = UndoBlock.NothingToUndo;
        Action onSlotAdded;
        Action<Trucks.TruckMotion, WildSource> onWild;
        Action<ShufflePlan> onShuffled;

        /// <summary>The checkpoint of the last move, or null.</summary>
        public SessionCheckpoint Checkpoint => checkpoint;
        /// <summary>The session the checkpoint is for (the one being played).</summary>
        public GameSession Owner => owner;
        /// <summary>Moves undone so far (since <see cref="Clear"/>).</summary>
        public int UndoneCount { get; private set; }

        /// <summary>
        /// A crate tap (GameSession.Tap) that can be undone: the session is frozen first when the tap can go through, and
        /// the checkpoint kept when it did. Returns the slot, or -1 as GameSession.Tap does.
        /// </summary>
        public int Tap(GameSession session, int col, double clockRemainder = 0)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            // Only a tap that can go through is worth a copy; a refused one goes on to the session (it reports a full dock).
            if (!session.Game.State.CanTap(col) || session.Game.Status != GameStatus.Playing) return session.Tap(col);
            SessionCheckpoint before = SessionCheckpoint.Of(session, clockRemainder);
            int slot = session.Tap(col);
            if (slot < 0) return slot;
            Follow(session);
            checkpoint = before;
            gone = UndoBlock.None;
            return slot;
        }

        /// <summary>Why the last move of <paramref name="current"/> cannot be undone now; None when it can.</summary>
        public UndoBlock BlockerFor(GameSession current)
        {
            if (current == null) return UndoBlock.NotPlaying;
            if (current.Game.Status == GameStatus.Won) return UndoBlock.Won;
            if (current != owner) return UndoBlock.NothingToUndo;
            if (checkpoint == null) return gone == UndoBlock.None ? UndoBlock.NothingToUndo : gone;
            return UndoBlock.None;
        }

        public bool CanUndo(GameSession current) => BlockerFor(current) == UndoBlock.None;

        /// <summary>
        /// The session as it was just before the last move of <paramref name="current"/>, to be played instead of it (the
        /// caller drops <paramref name="current"/> and its views); null, and nothing changes, when it cannot be undone.
        /// </summary>
        public GameSession Undo(GameSession current)
        {
            if (!CanUndo(current)) return null;
            GameSession restored = checkpoint.Restore();
            checkpoint = null;
            gone = UndoBlock.AlreadyUndone;
            UndoneCount++;
            Follow(restored);
            return restored;
        }

        /// <summary>Nothing to undo (a new level, a restart).</summary>
        public void Clear()
        {
            Follow(null);
            checkpoint = null;
            gone = UndoBlock.NothingToUndo;
        }

        void Follow(GameSession session)
        {
            if (owner == session) return;
            if (owner != null && onSlotAdded != null) owner.SlotAdded -= onSlotAdded;
            if (owner != null && onWild != null) owner.WildTruckSent -= onWild;
            if (owner != null && onShuffled != null) owner.TrayShuffled -= onShuffled;
            owner = session;
            if (owner == null) return;
            onSlotAdded = OnSlotAdded;
            owner.SlotAdded += onSlotAdded;
            onWild = OnWild;
            owner.WildTruckSent += onWild;
            onShuffled = OnShuffled;
            owner.TrayShuffled += onShuffled;
        }

        void OnShuffled(ShufflePlan plan)
        {
            if (checkpoint == null) return;
            checkpoint = null;
            gone = UndoBlock.ShuffleSince;
        }

        void OnWild(Trucks.TruckMotion truck, WildSource source)
        {
            if (checkpoint == null) return;
            checkpoint = null;
            gone = UndoBlock.WildTruckSince;
        }

        void OnSlotAdded()
        {
            if (checkpoint == null) return;
            checkpoint = null;
            gone = UndoBlock.SlotAddedSince;
        }
    }

    /// <summary>The undo button's texts (English; keys for the localization to come).</summary>
    public static class UndoTexts
    {
        public const string Button = "undo.button";
        public const string Done = "undo.done";
        public const string NothingToUndo = "undo.block.nothing";
        public const string AlreadyUndone = "undo.block.already";
        public const string SlotAddedSince = "undo.block.slot_added";
        public const string Won = "undo.block.won";
        public const string NotPlaying = "undo.block.not_playing";
        public const string Locked = "undo.block.locked";
        public const string NoneLeft = "undo.block.none_left";
        public const string WildTruckSince = "undo.block.wild_truck";
        public const string ShuffleSince = "undo.block.shuffle";
        public const string NoCoins = "undo.block.no_coins";
        public const string NotInChallenge = "undo.block.not_in_challenge";
        public const string NoBudget = "undo.block.no_budget";

        static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Button] = "Undo",
            [Done] = "Last move undone.",
            [NothingToUndo] = "Nothing to undo yet: tap a crate first.",
            [AlreadyUndone] = "Only the last move can be undone.",
            [SlotAddedSince] = "+1 Slot was used after that move, so it can't be undone.",
            [Won] = "The picture is complete: nothing to undo.",
            [NotPlaying] = "Undo works while you play.",
            [Locked] = "No undo in the tutorial.",
            [NoneLeft] = "No undos left for this level.",
            [WildTruckSince] = "A Wild Truck was sent after that move, so it can't be undone.",
            [ShuffleSince] = "The tray was shuffled after that move, so it can't be undone.",
            [NoCoins] = "Not enough coins for an undo.",
            [NotInChallenge] = "This challenge does not allow Undo.",
            [NoBudget] = "Not enough tactic budget for an Undo.",
        };

        public static IEnumerable<string> Keys => English.Keys;

        /// <summary>The text for a key; the key itself when there is none.</summary>
        public static string Get(string key) => key != null && English.TryGetValue(key, out string text) ? text : key ?? "";

        public static string KeyOf(UndoBlock block)
        {
            switch (block)
            {
                case UndoBlock.None: return Done;
                case UndoBlock.NothingToUndo: return NothingToUndo;
                case UndoBlock.AlreadyUndone: return AlreadyUndone;
                case UndoBlock.SlotAddedSince: return SlotAddedSince;
                case UndoBlock.Won: return Won;
                case UndoBlock.NotPlaying: return NotPlaying;
                case UndoBlock.Locked: return Locked;
                case UndoBlock.WildTruckSince: return WildTruckSince;
                case UndoBlock.ShuffleSince: return ShuffleSince;
                case UndoBlock.NoCoins: return NoCoins;
                case UndoBlock.NotInChallenge: return NotInChallenge;
                case UndoBlock.NoBudget: return NoBudget;
                default: return NoneLeft;
            }
        }
    }
}
