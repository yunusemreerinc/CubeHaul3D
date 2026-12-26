using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Flow
{
    /// <summary>
    /// The short text a new rule is introduced with (Task 60, docs/CONTENT_PACK_100.md): shown on the start screen of a
    /// level with a mechanic the player has not won a level with yet. Told from the save's completed levels alone, so
    /// nothing new is saved, an old save needs no change and a player who left before winning sees it again. Engine-free.
    /// </summary>
    public static class MechanicIntros
    {
        static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Mechanics.MysteryName] = "New: mystery cubes! A cube shows its color once trucks clear the way to it.",
            [Mechanics.IceName] = "New: ice! Haul away the cubes next to it to crack it, one diamond at a time.",
            [Mechanics.KeysName] = "New: keys! Haul away the key's cube to open every lock and gate of that key.",
            [Mechanics.MultiColorName] = "New: mixed crates! One crate sends trucks for every color on it.",
            [Mechanics.StackedName] = "New: two-deep cubes! The top one goes first, then the one under it.",
            [Mechanics.RoadsName] = "New: hidden roads! Haul away cubes and a wall sinks to open another way in.",
            [Mechanics.BigTrucksName] = "New: big trucks! One truck hauls several cubes of its color in one trip.",
            [Mechanics.ChallengeName] = "New: tactics cost points here! Tapping crates is always free.",
        };

        /// <summary>The mechanics that have a text: every one there is.</summary>
        public static IEnumerable<string> Introduced => English.Keys;

        public static string TextOf(string mechanic) => mechanic != null && English.TryGetValue(mechanic, out string text) ? text : null;

        /// <summary>The first mechanic of the level the player has not won with yet, or null: none, or a classic level.</summary>
        public static string NewIn(LevelDefinition level, LevelRepository levels, PlayerProgress progress)
        {
            if (level == null || !level.HasMechanics) return null;
            var won = new HashSet<string>(StringComparer.Ordinal);
            if (levels != null && progress != null)
                foreach (string id in progress.CompletedLevelIds)
                    if (levels.TryGet(id, out LevelDefinition done) && done.HasMechanics) won.UnionWith(done.Rules.Mechanics);
            foreach (string m in level.Rules.Mechanics)
                if (!won.Contains(m) && English.ContainsKey(m)) return m;
            return null;
        }
    }
}
