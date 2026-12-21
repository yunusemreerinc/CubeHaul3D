using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Wild
{
    /// <summary>
    /// Why a Wild Truck cannot go now (Task 34, docs/WILD_TRUCK.md); <see cref="None"/>: it can. The first ones come
    /// from the game (GameSession.WildBlockerFor), the last ones from the scene around it (GameSessionDriver).
    /// </summary>
    public enum WildBlock
    {
        None = 0,
        /// <summary>The picture is complete.</summary>
        Won,
        /// <summary>The game is stuck: the Wild Truck does not rescue it (the stuck panel is unchanged).</summary>
        Stuck,
        /// <summary>There is no cube there.</summary>
        NoCube,
        /// <summary>A truck is already on its way to that cube.</summary>
        Claimed,
        /// <summary>No road reaches that cube yet: the cubes around it have to go first.</summary>
        Unreachable,
        /// <summary>No crate of that color has a truck left (cannot happen while the books are right; checked all the same).</summary>
        NoTruckLeft,
        /// <summary>The Wild Truck is off: classic play, or this level does not have it.</summary>
        Disabled,
        /// <summary>Not while the level waits on its start screen, a menu is over it or it is paused.</summary>
        NotPlaying,
        /// <summary>Not during the tutorial.</summary>
        Locked,
        /// <summary>Every Wild Truck of this level is used (a limit set on the booster policy).</summary>
        NoneLeft,
        /// <summary>Not enough coins for it (the economy on, Task 37, docs/ECONOMY.md); nothing is paid.</summary>
        NoCoins,
        /// <summary>
        /// A mystery cube whose color is still hidden (Task 42): no truck may be sent for it yet, and taking one from a
        /// crate of its color would give the color away.
        /// </summary>
        Hidden,
        /// <summary>An iced cube (Task 43): no truck may be sent for it until its ice has melted.</summary>
        Frozen,
        /// <summary>A locked cube (Task 44): no truck may be sent for it until its key's cube has been collected.</summary>
        KeyLocked,
        /// <summary>A challenge level (Task 49, docs/CHALLENGE.md) that does not allow this tactic.</summary>
        NotInChallenge,
        /// <summary>A challenge level whose tactic budget cannot pay for it (Task 49); nothing is spent.</summary>
        NoBudget,
    }

    /// <summary>The Wild Truck's texts (English; keys for the localization to come).</summary>
    public static class WildTexts
    {
        public const string Button = "wild.button";
        public const string Pick = "wild.pick";
        public const string Sent = "wild.sent";
        public const string Cancelled = "wild.cancelled";
        public const string Won = "wild.block.won";
        public const string Stuck = "wild.block.stuck";
        public const string NoCube = "wild.block.no_cube";
        public const string Claimed = "wild.block.claimed";
        public const string Unreachable = "wild.block.unreachable";
        public const string NoTruckLeft = "wild.block.no_truck";
        public const string Disabled = "wild.block.disabled";
        public const string NotPlaying = "wild.block.not_playing";
        public const string Locked = "wild.block.locked";
        public const string NoneLeft = "wild.block.none_left";
        public const string NoCoins = "wild.block.no_coins";
        public const string Hidden = "wild.block.hidden";
        public const string Frozen = "wild.block.frozen";
        public const string KeyLocked = "wild.block.key_locked";
        public const string NotInChallenge = "wild.block.not_in_challenge";
        public const string NoBudget = "wild.block.no_budget";

        static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Button] = "Wild",
            [Pick] = "Tap a cube for the Wild Truck.",
            [Sent] = "Wild Truck on its way!",
            [Cancelled] = "Wild Truck cancelled.",
            [Won] = "The picture is complete.",
            [Stuck] = "The Wild Truck can't help now: no truck can move.",
            [NoCube] = "Tap a cube on the picture.",
            [Claimed] = "A truck is already on its way to that cube.",
            [Unreachable] = "No road reaches that cube yet.",
            [NoTruckLeft] = "No crate of that color has a truck left.",
            [Disabled] = "No Wild Truck in this level.",
            [NotPlaying] = "The Wild Truck works while you play.",
            [Locked] = "No Wild Truck in the tutorial.",
            [NoneLeft] = "No Wild Trucks left for this level.",
            [NoCoins] = "Not enough coins for a Wild Truck.",
            [Hidden] = "That cube's color is still a mystery.",
            [Frozen] = "That cube is still frozen.",
            [KeyLocked] = "That cube is locked: collect its key first.",
            [NotInChallenge] = "This challenge does not allow the Wild Truck.",
            [NoBudget] = "Not enough tactic budget for a Wild Truck.",
        };

        public static IEnumerable<string> Keys => English.Keys;

        /// <summary>The text for a key; the key itself when there is none.</summary>
        public static string Get(string key) => key != null && English.TryGetValue(key, out string text) ? text : key ?? "";

        /// <summary>The key telling why (<see cref="Sent"/> for <see cref="WildBlock.None"/>).</summary>
        public static string KeyOf(WildBlock block)
        {
            switch (block)
            {
                case WildBlock.None: return Sent;
                case WildBlock.Won: return Won;
                case WildBlock.Stuck: return Stuck;
                case WildBlock.NoCube: return NoCube;
                case WildBlock.Claimed: return Claimed;
                case WildBlock.Unreachable: return Unreachable;
                case WildBlock.NoTruckLeft: return NoTruckLeft;
                case WildBlock.Disabled: return Disabled;
                case WildBlock.NotPlaying: return NotPlaying;
                case WildBlock.Locked: return Locked;
                case WildBlock.NoCoins: return NoCoins;
                case WildBlock.Hidden: return Hidden;
                case WildBlock.Frozen: return Frozen;
                case WildBlock.KeyLocked: return KeyLocked;
                case WildBlock.NotInChallenge: return NotInChallenge;
                case WildBlock.NoBudget: return NoBudget;
                default: return NoneLeft;
            }
        }
    }
}
