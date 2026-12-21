using CubeHaul.Domain;

namespace CubeHaul.Levels
{
    public static class BoardFactory
    {
        /// <summary>
        /// A fresh Board for this level's picture, edges and rules (cube-hunt: new Board(level.picture, level.edges)). A
        /// level with mechanics (Task 42) gets their rules; a classic level plays exactly as cube-hunt.
        /// </summary>
        public static Board CreateBoard(this LevelDefinition level) => level.Picture.CreateBoard(level.Edges, level.ToBoardRules());

        /// <summary>A fresh Board for this picture (cube-hunt: new Board(picture, edges)), with no extra rule.</summary>
        public static Board CreateBoard(this PictureDefinition p, OpenEdges edges) => new Board(p.Width, p.Height, p.Cells, p.Palette.Length, edges);

        /// <summary>A fresh Board for this picture with these rules (null: none).</summary>
        public static Board CreateBoard(this PictureDefinition p, OpenEdges edges, BoardRules rules) =>
            new Board(p.Width, p.Height, p.Cells, p.Palette.Length, edges, rules);

        /// <summary>The level's rules for a board: <see cref="BoardRules.Classic"/> when it has none.</summary>
        public static BoardRules ToBoardRules(this LevelDefinition level) => level.Rules?.ToBoardRules() ?? BoardRules.Classic;

        /// <summary>Cubes a truck hauls in one trip in this level (Task 48): 1 unless it turns big trucks on.</summary>
        public static int CargoCapacity(this LevelDefinition level) => level.Rules?.CargoCapacity() ?? 1;

        /// <summary>The level's challenge budget and tactics (Task 49), or null: a normal level.</summary>
        public static ChallengeRules Challenge(this LevelDefinition level) => level.Rules?.ActiveChallenge();
    }
}
