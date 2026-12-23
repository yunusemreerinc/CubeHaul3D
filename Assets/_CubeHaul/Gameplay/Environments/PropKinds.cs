using System;
using System.Collections.Generic;
using System.Linq;

namespace CubeHaul.Gameplay.Environments
{
    /// <summary>
    /// The box a kind of decoration fills at scale 1, design units (Task 39, docs/ENVIRONMENTS.md): <see cref="Width"/>
    /// across (design x), <see cref="Depth"/> along design y, <see cref="Height"/> up. The presentation's PropBuilder
    /// builds every kind inside its box (a PlayMode test measures it), so the rules can keep a prop out of the play area
    /// from these numbers alone, without Unity.
    /// </summary>
    public readonly struct PropShape
    {
        public PropShape(string kind, double width, double depth, double height)
        {
            Kind = kind;
            Width = width;
            Depth = depth;
            Height = height;
        }

        public string Kind { get; }
        public double Width { get; }
        public double Depth { get; }
        public double Height { get; }

        public override string ToString() => $"{Kind} {Width}x{Depth}x{Height}";
    }

    /// <summary>
    /// The kinds of decoration (Task 39): low-poly, original, built in code from simple solids (no imported model, no
    /// texture, nothing to license). Grouped by the environment they were made for, but any environment may use any. The
    /// shelf themes' kinds are data (<see cref="PropModels"/>) and go by their names there.
    /// </summary>
    public static class PropKinds
    {
        // Natural life and the garden.
        public const string Tree = "tree", Pine = "pine", Bush = "bush", Rock = "rock", Log = "log", Grass = "grass";
        public const string Flower = "flower", Flowerbed = "flowerbed", Hedge = "hedge", Fence = "fence", Stone = "stone", Pond = "pond";
        // The miniature town.
        public const string House = "house", Garage = "garage", Cone = "cone", Lamp = "lamp", Bench = "bench", Hydrant = "hydrant";
        // The desk and the workshop.
        public const string Pencil = "pencil", Eraser = "eraser", Notebook = "notebook", Block = "block", Mug = "mug", Ruler = "ruler";
        public const string Crayon = "crayon", Can = "can", Toolbox = "toolbox", Jar = "jar", Brush = "brush";

        static readonly PropShape[] Shapes =
        {
            new PropShape(Tree, 18, 18, 36), new PropShape(Pine, 14, 14, 40), new PropShape(Bush, 14, 12, 9),
            new PropShape(Rock, 12, 10, 7), new PropShape(Log, 22, 7, 6), new PropShape(Grass, 7, 7, 5),
            new PropShape(Flower, 6, 6, 7), new PropShape(Flowerbed, 22, 10, 6), new PropShape(Hedge, 30, 8, 9),
            new PropShape(Fence, 30, 3, 8), new PropShape(Stone, 9, 8, 1.5), new PropShape(Pond, 46, 28, 1),
            new PropShape(House, 30, 26, 34), new PropShape(Garage, 36, 28, 24), new PropShape(Cone, 5, 5, 7),
            new PropShape(Lamp, 5, 5, 32), new PropShape(Bench, 18, 6, 7), new PropShape(Hydrant, 5, 5, 7),
            new PropShape(Pencil, 34, 4, 4), new PropShape(Eraser, 12, 7, 4), new PropShape(Notebook, 28, 36, 3),
            new PropShape(Block, 10, 10, 10), new PropShape(Mug, 10, 10, 11), new PropShape(Ruler, 48, 7, 1),
            new PropShape(Crayon, 18, 3, 3), new PropShape(Can, 11, 11, 12), new PropShape(Toolbox, 26, 12, 12),
            new PropShape(Jar, 8, 8, 9), new PropShape(Brush, 26, 4, 3),
        };

        static readonly PropShape[] Every = Shapes.Concat(PropModels.Shapes).ToArray();
        static readonly Dictionary<string, PropShape> ByKind = Every.ToDictionary(s => s.Kind, StringComparer.Ordinal);

        /// <summary>Every kind's box: the kinds above, then the shelf themes' (<see cref="PropModels"/>, measured from their parts).</summary>
        public static IReadOnlyList<PropShape> All => Every;

        public static bool IsKnown(string kind) => TryGet(kind, out _);

        public static bool TryGet(string kind, out PropShape shape) => ByKind.TryGetValue(kind ?? "", out shape);

        public static PropShape Of(string kind) => TryGet(kind, out PropShape s) ? s : throw new ArgumentException($"unknown prop kind \"{kind}\"", nameof(kind));
    }
}
