/**
 * CubeHaul3D LevelDefinition, schema versions 1 and 2. See docs/LEVEL_FORMAT.md and docs/MECHANICS.md.
 *
 * Everything a level needs, in a form both the TypeScript tools and the C# game read:
 * a picture (row-major cell colors, EMPTY = -1), the board rules (edges, slotCount),
 * and either a static tray to play as-is, generation settings to build one, or both.
 * Version 2 adds a required `rules` section that turns mechanics on (Task 42: mystery cubes).
 */

/** The classic format; every published level is version 1. */
export const SCHEMA_VERSION = 1;
/** Version 2: version 1 plus `rules` (mechanics). */
export const MECHANICS_SCHEMA_VERSION = 2;
/** The newest version this reader knows. */
export const LATEST_SCHEMA_VERSION = MECHANICS_SCHEMA_VERSION;
export const EMPTY = -1;

export type Edges = "bottom" | "sides" | "all";
export type DifficultyLabel = "Easy" | "Medium" | "Hard" | "Expert";

export interface PictureDefinition {
  width: number;
  height: number;
  /** Row-major, length width * height; row 0 is the top (farthest from the ramp). EMPTY (-1) or a palette index. */
  cells: number[];
  /** "#rrggbb" colors, indexed by the values in `cells` and by crate colors. */
  palette: string[];
}

/** A tray block (cube-hunt Block); called BlockDefinition in C# too. */
export interface ClassicBlockDefinition {
  id: number;
  /** Palette index. */
  color: number;
  /** Trucks in the crate: each hauls away one cube. */
  count: number;
}

/** One color of a multi-color crate (Task 45) and its trucks. */
export interface ColorQuota {
  color: number;
  count: number;
}

/**
 * A multi-color crate (Task 45, schema version 2, mechanic "multiColor"): 2 to 4 colors, each once, in order. Each truck
 * hauls one of its colors that still has trucks (the first that can go), and only that color's quota goes down.
 */
export interface MultiColorBlockDefinition {
  id: number;
  colors: ColorQuota[];
}

export type BlockDefinition = ClassicBlockDefinition | MultiColorBlockDefinition;

/** A multi-color crate? */
export function isMultiColor(b: BlockDefinition): b is MultiColorBlockDefinition {
  return (b as MultiColorBlockDefinition).colors !== undefined;
}

/** Trucks of this color in the crate. */
export function trucksOf(b: BlockDefinition, color: number): number {
  return isMultiColor(b) ? b.colors.filter((q) => q.color === color).reduce((n, q) => n + q.count, 0) : b.color === color ? b.count : 0;
}

/** The exact tray to play. columns[c][0] is the front (tappable) crate of column c. */
export interface TrayDefinition {
  columns: BlockDefinition[][];
}

/** How to generate a tray (cube-hunt's BuildOptions). Omitted optional fields use the defaults below. */
export interface GenerationSettings {
  seed: number;
  shuffle: number;
  targetWinRate?: number;
  columns?: number;
  bigChance?: number;
  minBlock?: number;
  maxBlock?: number;
  candidates?: number;
}

export const GENERATION_DEFAULTS = { targetWinRate: 1, columns: 5, bigChance: 0.15, candidates: 16 } as const;

export interface DifficultyMetadata {
  /** Random-player win rate of the static tray, 0..1. */
  winRate: number;
  label: DifficultyLabel;
  /** How many random games winRate was measured over (cube-hunt uses 24). */
  randomGames?: number;
  greedy?: { solved: boolean; ticks: number; taps: number };
}

/** The mechanics this reader knows (the feature flags of `rules.mechanics`). */
export const MECHANICS = ["mystery", "ice", "keys", "multiColor", "stacked", "roads", "bigTrucks", "challenge"] as const;
export type Mechanic = (typeof MECHANICS)[number];

/** When a mystery cube shows its color: when first exposed, or when an orthogonal neighbor is collected. */
export type MysteryReveal = "exposed" | "neighborCollected";
export const MYSTERY_REVEALS: readonly MysteryReveal[] = ["exposed", "neighborCollected"];

export interface MysteryCubeDefinition {
  /** Row-major index into picture.cells; the cell's value is the cube's real (hidden) color. */
  cell: number;
  reveal: MysteryReveal;
}

/** Layers of ice an iced cube starts with (Task 43). */
export const ICE_LAYERS = [1, 3] as const;

export interface IceCubeDefinition {
  /** Row-major index into picture.cells. */
  cell: number;
  /** 1 to 3; one is lost per collection of an orthogonal neighbor. */
  layers: number;
}

/** A key's name (Task 44): a lowercase letter, then up to 31 lowercase letters, digits or '-'. */
export const KEY_ID = /^[a-z][a-z0-9-]{0,31}$/;

export interface KeyCubeDefinition {
  /** Row-major index into picture.cells: a cube; collecting it earns the key. */
  cell: number;
  key: string;
}

export interface LockDefinition {
  /** Row-major index into picture.cells: on a cube, a locked cube; on an empty cell, a gate. */
  cell: number;
  /** The key that opens it, held by one of rules.keys.cubes. */
  key: string;
}

/**
 * A cube under another (Task 46): the picture shows the cube on top of `cell`; this one, of palette color `color`, is under
 * it. Only the top one can be collected; that uncovers this one, and the cell blocks the way until both are gone.
 */
export interface StackedCubeDefinition {
  /** Row-major index into picture.cells: a cube (the top one). */
  cell: number;
  /** Palette index of the cube under it. */
  color: number;
}

/** A side of a board cell (Task 47). */
export type Side = "top" | "right" | "bottom" | "left";
export const SIDES: readonly Side[] = ["top", "right", "bottom", "left"];

/**
 * A road opening (Task 47, docs/ROADS.md): the `side` side of the boundary cell `cell`, walled at the start, opens for good
 * once its one condition is met: the cube in `collect` is collected, or key `key` (rules.keys) is earned.
 */
export interface RoadOpeningDefinition {
  /** Row-major index into picture.cells, on the picture's `side` edge. */
  cell: number;
  side: Side;
  /** The cell of the cube whose collection opens it. */
  collect?: number;
  /** The key whose earning opens it. */
  key?: string;
}

/** Schema version 2: the mechanics turned on and each one's data. */
export interface LevelRules {
  mechanics: Mechanic[];
  mystery?: { cubes: MysteryCubeDefinition[] };
  ice?: { cubes: IceCubeDefinition[] };
  keys?: { cubes: KeyCubeDefinition[]; locks: LockDefinition[] };
  stacked?: { cubes: StackedCubeDefinition[] };
  roads?: { openings: RoadOpeningDefinition[] };
  bigTrucks?: BigTruckRules;
  challenge?: ChallengeRules;
}

/** Cubes a big truck (Task 48) hauls in one trip: 2 to 4 (1 is the classic game, without the mechanic). */
export const CARGO_CAPACITY = [2, 4] as const;

/**
 * Big trucks (Task 48, docs/MECHANICS.md): every truck hauls up to `cargoCapacity` cubes of its color in one trip, claiming
 * the next reachable one after each collection. A crate's count is still one unit per cube, never per truck.
 */
export interface BigTruckRules {
  cargoCapacity: number;
}

/** The tactics a challenge (Task 49) may pay for, in the writer's order: the coin economy's product ids. Tapping is free. */
export const CHALLENGE_ACTIONS = ["hint", "undo", "wild-truck", "shuffle", "add-slot"] as const;
export type ChallengeAction = (typeof CHALLENGE_ACTIONS)[number];
/** A challenge's budget of tactic points (0 allows no tactic) and each tactic's cost. */
export const CHALLENGE_BUDGET = [0, 99] as const;
export const CHALLENGE_COST = [1, 99] as const;

/**
 * Challenge budget (Task 49, docs/CHALLENGE.md): the tactics allowed, each with its cost, paid from a budget of its own for
 * the whole play. Tapping crates stays free; the game is the classic one.
 */
export interface ChallengeRules {
  budget: number;
  actions: Partial<Record<ChallengeAction, number>>;
}

/**
 * May one level turn both on? Only once their rules together are defined (Gate H, docs/MECHANICS.md): so far road openings
 * with keys (Task 47), so that an opening can wait for a key.
 */
export function canCombine(a: string, b: string): boolean {
  return (a === "keys" && b === "roads") || (a === "roads" && b === "keys");
}

export interface LevelDefinition {
  $schema?: string;
  schemaVersion: 1 | 2;
  levelId: string;
  themeId: string;
  name: string;
  picture: PictureDefinition;
  edges: Edges;
  slotCount: number;
  /** Version 2 only, and required there. */
  rules?: LevelRules;
  tray?: TrayDefinition;
  generation?: GenerationSettings;
  difficultyMetadata?: DifficultyMetadata;
  /** Free-form data for tools; the game ignores it. */
  extensions?: Record<string, unknown>;
}

/** cube-hunt's difficulty chip (main.ts): >= 0.9 Easy, >= 0.65 Medium, >= 0.45 Hard, else Expert. */
export function difficultyLabel(winRate: number): DifficultyLabel {
  if (winRate >= 0.9) return "Easy";
  if (winRate >= 0.65) return "Medium";
  if (winRate >= 0.45) return "Hard";
  return "Expert";
}
