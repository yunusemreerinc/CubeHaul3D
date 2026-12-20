using System;
using System.Collections.Generic;
using CubeHaul.Domain;

namespace CubeHaul.Levels
{
    public static class GameFactory
    {
        /// <summary>
        /// A new game of this level (cube-hunt: new Game(level)): a fresh board and a copy of the static tray, with the
        /// trucks' cargo capacity of its rules (Task 48). The level itself is never changed by playing.
        /// </summary>
        public static GameEngine CreateGame(this LevelDefinition level)
        {
            if (level.Tray == null) throw new InvalidOperationException($"level \"{level.LevelId}\" has no static tray; bake one first (LevelBaker)");
            return CreateGame(level.Picture, level.Edges, level.SlotCount, level.Tray, level.ToBoardRules(), level.CargoCapacity());
        }

        /// <summary>A new game of this picture and tray, with no extra rule.</summary>
        public static GameEngine CreateGame(PictureDefinition picture, OpenEdges edges, int slotCount, TrayDefinition tray) =>
            CreateGame(picture, edges, slotCount, tray, null);

        /// <summary>
        /// A new game of this picture and tray with these rules (Task 42; null: none) and trucks of this cargo capacity
        /// (Task 48; 1: classic).
        /// </summary>
        public static GameEngine CreateGame(PictureDefinition picture, OpenEdges edges, int slotCount, TrayDefinition tray, BoardRules rules,
            int cargoCapacity = 1)
        {
            if (picture == null) throw new ArgumentNullException(nameof(picture));
            if (tray == null) throw new ArgumentNullException(nameof(tray));
            return new GameEngine(picture.CreateBoard(edges, rules), Specs(tray), slotCount, cargoCapacity);
        }

        /// <summary>The tray as engine input.</summary>
        public static List<IReadOnlyList<CrateSpec>> Specs(TrayDefinition tray)
        {
            var columns = new List<IReadOnlyList<CrateSpec>>(tray.Columns.Length);
            foreach (BlockDefinition[] col in tray.Columns)
            {
                var specs = new CrateSpec[col.Length];
                for (int k = 0; k < col.Length; k++)
                    specs[k] = col[k].Quota != null ? new CrateSpec(col[k].Id, col[k].Quota) : new CrateSpec(col[k].Id, col[k].Color, col[k].Count);
                columns.Add(specs);
            }
            return columns;
        }
    }
}
