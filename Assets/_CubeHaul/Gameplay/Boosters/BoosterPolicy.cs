using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Boosters
{
    /// <summary>
    /// The boosters that go through <see cref="BoosterPolicy"/> (Task 32 on). +1 Slot keeps its own classic rule (once
    /// per level, up to six slots; GameSession.CanAddSlot) and is not listed here yet.
    /// </summary>
    public enum BoosterKind
    {
        Hint = 0,
        /// <summary>Undo the last move (Task 33, docs/UNDO.md).</summary>
        Undo = 1,
        /// <summary>A Wild Truck for a cube the player picks (Task 34, docs/WILD_TRUCK.md); off unless a mode turns it on.</summary>
        WildTruck = 2,
        /// <summary>Shuffle the tray (Task 35, docs/SHUFFLE.md); off unless a mode turns it on.</summary>
        Shuffle = 3,
    }

    /// <summary>
    /// The shared booster contract (Task 32, docs/HINTS.md; coins are the economy's, Task 37): may this booster be used now, and
    /// record a use once its action has worked. A use is recorded only after the action took effect (a hint that pointed
    /// at a crate); one that did nothing, was cancelled or was thrown away costs nothing. Uses are counted per level
    /// (<see cref="NewLevel"/>). The default policy is free and unlimited, for testing; a limit per level can be set.
    /// Nothing is paid or saved. Engine-free.
    /// </summary>
    public sealed class BoosterPolicy
    {
        /// <summary>No limit.</summary>
        public const int Unlimited = -1;

        readonly Dictionary<BoosterKind, int> limits = new Dictionary<BoosterKind, int>();
        readonly Dictionary<BoosterKind, int> used = new Dictionary<BoosterKind, int>();

        /// <summary>Every booster unlimited (the default; what it costs is the economy's, Task 37).</summary>
        public static BoosterPolicy Free() => new BoosterPolicy();

        /// <summary>Uses allowed per level (<see cref="Unlimited"/> or 0 and more).</summary>
        public int LimitOf(BoosterKind kind) => limits.TryGetValue(kind, out int n) ? n : Unlimited;

        public BoosterPolicy SetLimit(BoosterKind kind, int perLevel)
        {
            if (perLevel < Unlimited) throw new ArgumentOutOfRangeException(nameof(perLevel));
            limits[kind] = perLevel;
            return this;
        }

        /// <summary>Uses recorded this level.</summary>
        public int UsedOf(BoosterKind kind) => used.TryGetValue(kind, out int n) ? n : 0;

        /// <summary>Uses left this level; <see cref="Unlimited"/> without a limit.</summary>
        public int UsesLeft(BoosterKind kind)
        {
            int limit = LimitOf(kind);
            return limit == Unlimited ? Unlimited : Math.Max(0, limit - UsedOf(kind));
        }

        public bool CanUse(BoosterKind kind) => UsesLeft(kind) != 0;

        /// <summary>Records one use, after the booster's action took effect. False (nothing recorded) when none is left.</summary>
        public bool Spend(BoosterKind kind)
        {
            if (!CanUse(kind)) return false;
            used[kind] = UsedOf(kind) + 1;
            return true;
        }

        /// <summary>A new level (or the same one again): the uses start over.</summary>
        public void NewLevel() => used.Clear();
    }
}
