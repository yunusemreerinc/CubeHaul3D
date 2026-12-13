using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Garage
{
    /// <summary>
    /// The player's trucks as the save keeps them (Task 38, progress schema 5, docs/TRUCK_SKINS.md): the skin ids
    /// unlocked, in the order they were, and the skin id chosen. Ids only, never places in a list, so a catalog that
    /// adds, moves or removes skins never gives anyone a skin they did not unlock; an id this version does not know is
    /// kept as it is (a skin taken out and put back is still owned). Free skins (the default) are owned without being
    /// listed. What is shown is decided by <see cref="GarageService"/>: an unknown or not owned choice shows the default.
    /// Engine-free.
    /// </summary>
    public sealed class GarageState
    {
        readonly List<string> owned = new List<string>();
        readonly HashSet<string> ownedSet = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Unlocked skin ids, in the order they were unlocked (free skins are not listed).</summary>
        public IReadOnlyList<string> OwnedSkinIds => owned;

        /// <summary>The skin chosen, or null: the default.</summary>
        public string SelectedSkinId { get; set; }

        public bool Owns(string skinId) => skinId != null && ownedSet.Contains(skinId);

        /// <summary>Records a skin as unlocked; false if it already was (or the id is empty).</summary>
        public bool Add(string skinId)
        {
            if (string.IsNullOrEmpty(skinId) || !ownedSet.Add(skinId)) return false;
            owned.Add(skinId);
            return true;
        }

        public static GarageState Restore(IEnumerable<string> ownedSkinIds, string selectedSkinId)
        {
            var g = new GarageState { SelectedSkinId = string.IsNullOrEmpty(selectedSkinId) ? null : selectedSkinId };
            if (ownedSkinIds != null)
                foreach (string id in ownedSkinIds) g.Add(id);
            return g;
        }

        public GarageState Clone() => Restore(owned, SelectedSkinId);

        public bool ContentEquals(GarageState other)
        {
            if (other == null || owned.Count != other.owned.Count || !string.Equals(SelectedSkinId, other.SelectedSkinId, StringComparison.Ordinal)) return false;
            for (int i = 0; i < owned.Count; i++)
                if (!string.Equals(owned[i], other.owned[i], StringComparison.Ordinal)) return false;
            return true;
        }

        public override string ToString() => $"{owned.Count} skins unlocked, {SelectedSkinId ?? "default"} chosen";
    }
}
