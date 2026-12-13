using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Garage
{
    /// <summary>
    /// The truck models a skin can use (Task 38, docs/TRUCK_SKINS.md). Each is built by the presentation's
    /// TruckModelBuilder on the same frame (pivot, wheels, bed, cargo anchor, shadow); a model id the presentation does
    /// not know is drawn as <see cref="Classic"/>.
    /// </summary>
    public static class TruckModels
    {
        public const string Classic = "classic";
        public const string Mini = "mini";
        public const string Retro = "retro";
        public const string OffRoad = "offroad";
        public const string Electric = "electric";
        public const string Hauler = "hauler";

        public static readonly IReadOnlyList<string> All = new[] { Classic, Mini, Retro, OffRoad, Electric, Hauler };

        public static bool IsKnown(string model) => model != null && Array.IndexOf((string[])All, model) >= 0;
    }

    /// <summary>How a skin is unlocked.</summary>
    public enum SkinUnlockKind
    {
        /// <summary>Owned from the start (the default skin always is).</summary>
        Free,
        /// <summary>Bought once with coins (the economy must be on).</summary>
        Coins,
        /// <summary>Progress: this many levels completed.</summary>
        LevelsCompleted,
        /// <summary>Progress: this many stars in all (each completed level's best stars).</summary>
        Stars,
        /// <summary>An achievement: this many levels with 3 stars.</summary>
        PerfectLevels,
    }

    /// <summary>
    /// One truck skin (Task 38): an id saved in the player's progress, a name, the model it is drawn with and how it is
    /// unlocked. A skin is only a look: it has no capacity, speed, route or size of its own (the catalog refuses such
    /// fields), so every skin plays exactly the same. Immutable. Engine-free.
    /// </summary>
    public sealed class TruckSkinDefinition
    {
        public TruckSkinDefinition(string id, string name, string model, SkinUnlockKind unlock, int amount)
        {
            if (!SkinCatalog.IsValidId(id)) throw new ArgumentException($"\"{id}\" is not a skin id (a-z, 0-9 and '-')", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("no name", nameof(name));
            if (!TruckModels.IsKnown(model)) throw new ArgumentException($"unknown truck model \"{model}\"", nameof(model));
            if (unlock == SkinUnlockKind.Free ? amount != 0 : amount < 1 || amount > SkinCatalog.MaxAmount)
                throw new ArgumentOutOfRangeException(nameof(amount), unlock == SkinUnlockKind.Free ? "a free skin has no amount" : $"1 to {SkinCatalog.MaxAmount}");
            Id = id;
            Name = name;
            Model = model;
            Unlock = unlock;
            Amount = amount;
        }

        /// <summary>The id kept in the save ("classic", "mini"); never changes once published.</summary>
        public string Id { get; }
        /// <summary>The name the player reads.</summary>
        public string Name { get; }
        /// <summary>The model it is drawn with (<see cref="TruckModels"/>).</summary>
        public string Model { get; }
        public SkinUnlockKind Unlock { get; }
        /// <summary>The price (Coins) or the count needed (levels, stars, perfect levels); 0 for Free.</summary>
        public int Amount { get; }

        public bool IsFree => Unlock == SkinUnlockKind.Free;

        public bool ContentEquals(TruckSkinDefinition o) =>
            o != null && Id == o.Id && Name == o.Name && Model == o.Model && Unlock == o.Unlock && Amount == o.Amount;

        public override string ToString() => $"{Id} ({Model}, {SkinCatalog.KindName(Unlock)}{(IsFree ? "" : " " + Amount)})";
    }

    /// <summary>
    /// The truck skins (Task 38, docs/TRUCK_SKINS.md), in the order the garage lists them, from skins.json. One of them
    /// is the default: free, always owned, and what any unknown, missing or not owned skin id falls back to. Immutable.
    /// Engine-free.
    /// </summary>
    public sealed class SkinCatalog
    {
        public const string Format = "cubehaul.truck-skins";
        public const int SchemaVersion = 1;
        public const int MaxAmount = 1_000_000;

        static readonly Regex IdPattern = new Regex("^[a-z0-9]+(-[a-z0-9]+)*$");

        readonly List<TruckSkinDefinition> skins;
        readonly Dictionary<string, TruckSkinDefinition> byId = new Dictionary<string, TruckSkinDefinition>(StringComparer.Ordinal);

        public SkinCatalog(IEnumerable<TruckSkinDefinition> skins, string defaultSkinId)
        {
            if (skins == null) throw new ArgumentNullException(nameof(skins));
            this.skins = new List<TruckSkinDefinition>();
            foreach (TruckSkinDefinition s in skins)
            {
                if (s == null) throw new ArgumentException("a null skin", nameof(skins));
                if (byId.ContainsKey(s.Id)) throw new ArgumentException($"skin \"{s.Id}\" twice", nameof(skins));
                byId[s.Id] = s;
                this.skins.Add(s);
            }
            if (defaultSkinId == null || !byId.TryGetValue(defaultSkinId, out TruckSkinDefinition d)) throw new ArgumentException($"no default skin \"{defaultSkinId}\"", nameof(defaultSkinId));
            if (!d.IsFree) throw new ArgumentException($"the default skin \"{defaultSkinId}\" must be free", nameof(defaultSkinId));
            Default = d;
        }

        /// <summary>
        /// The six skins of the first release (the same as Gameplay/Garage/skins.json): the classic pickup, free; two for
        /// coins; two for progress; one for an achievement. Draft values (docs/TRUCK_SKINS.md).
        /// </summary>
        public static readonly SkinCatalog Builtin = new SkinCatalog(new[]
        {
            new TruckSkinDefinition("classic", "Classic Pickup", TruckModels.Classic, SkinUnlockKind.Free, 0),
            new TruckSkinDefinition("mini", "City Mini", TruckModels.Mini, SkinUnlockKind.Coins, 150),
            new TruckSkinDefinition("retro", "Retro Pickup", TruckModels.Retro, SkinUnlockKind.LevelsCompleted, 10),
            new TruckSkinDefinition("offroad", "Trail Runner", TruckModels.OffRoad, SkinUnlockKind.Stars, 45),
            new TruckSkinDefinition("electric", "Volt", TruckModels.Electric, SkinUnlockKind.Coins, 400),
            new TruckSkinDefinition("hauler", "Stake Hauler", TruckModels.Hauler, SkinUnlockKind.PerfectLevels, 15),
        }, "classic");

        public IReadOnlyList<TruckSkinDefinition> Skins => skins;
        public int Count => skins.Count;
        /// <summary>The default skin: free, always owned, the fallback for any unknown id.</summary>
        public TruckSkinDefinition Default { get; }

        public bool Contains(string id) => id != null && byId.ContainsKey(id);

        /// <summary>The skin with this id, or null.</summary>
        public TruckSkinDefinition Find(string id) => id != null && byId.TryGetValue(id, out TruckSkinDefinition s) ? s : null;

        /// <summary>The skin with this id, else the default (an unknown, empty or removed id).</summary>
        public TruckSkinDefinition Resolve(string id) => Find(id) ?? Default;

        public static bool IsValidId(string id) => id != null && id.Length <= 40 && IdPattern.IsMatch(id);

        public bool ContentEquals(SkinCatalog other)
        {
            if (other == null || other.skins.Count != skins.Count || other.Default.Id != Default.Id) return false;
            for (int i = 0; i < skins.Count; i++)
                if (!skins[i].ContentEquals(other.skins[i])) return false;
            return true;
        }

        // ---- The file ----

        static readonly string[] SkinFields = { "id", "name", "model", "unlock" };

        public static string KindName(SkinUnlockKind kind)
        {
            switch (kind)
            {
                case SkinUnlockKind.Free: return "free";
                case SkinUnlockKind.Coins: return "coins";
                case SkinUnlockKind.LevelsCompleted: return "levels";
                case SkinUnlockKind.Stars: return "stars";
                case SkinUnlockKind.PerfectLevels: return "perfect-levels";
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        static bool TryKind(string name, out SkinUnlockKind kind)
        {
            foreach (SkinUnlockKind k in (SkinUnlockKind[])Enum.GetValues(typeof(SkinUnlockKind)))
                if (KindName(k) == name)
                {
                    kind = k;
                    return true;
                }
            kind = SkinUnlockKind.Free;
            return false;
        }

        /// <summary>
        /// Reads skins.json:
        /// <code>
        /// { "format": "cubehaul.truck-skins", "schemaVersion": 1, "defaultSkinId": "classic",
        ///   "skins": [ { "id": "classic", "name": "Classic Pickup", "model": "classic", "unlock": { "kind": "free" } },
        ///              { "id": "mini", "name": "City Mini", "model": "mini", "unlock": { "kind": "coins", "amount": 150 } } ] }
        /// </code>
        /// Unlock kinds: free, coins, levels, stars, perfect-levels (with an amount of 1 or more, none for free). A field
        /// a skin does not have (a capacity, a speed, a hitbox: a skin is only a look), a duplicate or malformed id, an
        /// unknown model or kind, or a default that is missing or not free is a problem, and a catalog with problems is
        /// not used (null).
        /// </summary>
        public static SkinCatalog Read(string text, out IReadOnlyList<string> problems)
        {
            var list = new List<string>();
            problems = list;
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text ?? "");
            }
            catch (Exception e)
            {
                list.Add("not JSON: " + e.Message);
                return null;
            }
            if (!root.IsObject)
            {
                list.Add("not a JSON object");
                return null;
            }
            JsonValue format = root.Get("format");
            if (format == null || format.Kind != JsonKind.String || format.String != Format) list.Add("not a CubeHaul truck skin catalog");
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number != SchemaVersion) list.Add($"schemaVersion must be {SchemaVersion}");
            foreach (KeyValuePair<string, JsonValue> m in root.Members)
                if (m.Key != "format" && m.Key != "schemaVersion" && m.Key != "defaultSkinId" && m.Key != "skins") list.Add($"unknown field \"{m.Key}\"");
            JsonValue def = root.Get("defaultSkinId");
            string defaultId = def != null && def.Kind == JsonKind.String ? def.String : null;
            if (defaultId == null) list.Add("no defaultSkinId");
            var skins = new List<TruckSkinDefinition>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            JsonValue array = root.Get("skins");
            if (array == null || !array.IsArray) list.Add("no skins list");
            else
            {
                int index = 0;
                foreach (JsonValue s in array.Items)
                {
                    TruckSkinDefinition skin = ReadSkin(s, index++, list);
                    if (skin == null) continue;
                    if (!seen.Add(skin.Id)) list.Add($"skin \"{skin.Id}\" twice");
                    else skins.Add(skin);
                }
                if (skins.Count == 0 && index == 0) list.Add("no skins");
            }
            if (defaultId != null && list.Count == 0)
            {
                TruckSkinDefinition d = skins.Find(s => s.Id == defaultId);
                if (d == null) list.Add($"the default skin \"{defaultId}\" is not in the list");
                else if (!d.IsFree) list.Add($"the default skin \"{defaultId}\" must be free");
            }
            return list.Count == 0 ? new SkinCatalog(skins, defaultId) : null;
        }

        static TruckSkinDefinition ReadSkin(JsonValue s, int index, List<string> list)
        {
            string at = "skin " + index;
            if (s == null || !s.IsObject)
            {
                list.Add(at + " is not an object");
                return null;
            }
            int before = list.Count;
            foreach (KeyValuePair<string, JsonValue> m in s.Members)
                if (Array.IndexOf(SkinFields, m.Key) < 0) list.Add($"{at}: unknown field \"{m.Key}\" (a skin is only a look)");
            string id = Text(s, "id");
            if (!IsValidId(id)) list.Add($"{at}: \"{id}\" is not a skin id (a-z, 0-9 and '-')");
            else at = $"skin \"{id}\"";
            string name = Text(s, "name");
            if (string.IsNullOrWhiteSpace(name)) list.Add($"{at}: no name");
            string model = Text(s, "model");
            if (!TruckModels.IsKnown(model)) list.Add($"{at}: unknown model \"{model}\"");
            SkinUnlockKind kind = SkinUnlockKind.Free;
            int amount = 0;
            JsonValue unlock = s.Get("unlock");
            if (unlock == null || !unlock.IsObject) list.Add($"{at}: no unlock object");
            else
            {
                foreach (KeyValuePair<string, JsonValue> m in unlock.Members)
                    if (m.Key != "kind" && m.Key != "amount") list.Add($"{at}: unknown unlock field \"{m.Key}\"");
                string k = Text(unlock, "kind");
                if (!TryKind(k, out kind)) list.Add($"{at}: unknown unlock kind \"{k}\"");
                JsonValue a = unlock.Get("amount");
                if (kind == SkinUnlockKind.Free)
                {
                    if (a != null) list.Add($"{at}: a free skin has no amount");
                }
                else if (a == null || !a.IsInteger || a.Number < 1 || a.Number > MaxAmount) list.Add($"{at}: amount must be 1 to {MaxAmount}");
                else amount = (int)a.Number;
            }
            return list.Count == before ? new TruckSkinDefinition(id, name, model, kind, amount) : null;
        }

        static string Text(JsonValue o, string key)
        {
            JsonValue v = o.Get(key);
            return v != null && v.Kind == JsonKind.String ? v.String : null;
        }
    }
}
