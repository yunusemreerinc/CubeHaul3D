/**
 * Reader and validator for LevelDefinition, schema versions 1 and 2 (2 = mechanics, docs/MECHANICS.md). The C# twin is
 * Assets/_CubeHaul/Levels/Scripts/LevelValidator.cs: both apply the same rules in the same order and report the
 * same issue codes at the same JSON Pointer paths, which the shared fixtures in LevelFormat/fixtures check.
 * The rules are listed in docs/LEVEL_FORMAT.md §5.
 */
import {
  canCombine,
  CARGO_CAPACITY,
  CHALLENGE_ACTIONS,
  CHALLENGE_BUDGET,
  CHALLENGE_COST,
  difficultyLabel,
  ICE_LAYERS,
  GENERATION_DEFAULTS,
  KEY_ID,
  LATEST_SCHEMA_VERSION,
  MECHANICS,
  MECHANICS_SCHEMA_VERSION,
  MYSTERY_REVEALS,
  SCHEMA_VERSION,
  SIDES,
  type LevelDefinition,
  type Side,
  type MysteryReveal,
} from "./levelDefinition";

export type IssueCode =
  // structure
  | "JSON_SYNTAX"
  | "WRONG_TYPE"
  | "MISSING_FIELD"
  | "UNKNOWN_FIELD"
  | "UNSUPPORTED_SCHEMA_VERSION"
  | "INVALID_VALUE"
  | "OUT_OF_RANGE"
  // picture
  | "CELLS_LENGTH"
  | "CELL_COLOR"
  | "EMPTY_PICTURE"
  // tray
  | "TRAY_EMPTY"
  | "DUPLICATE_CRATE_ID"
  | "CRATE_COLOR"
  | "TRAY_TOTAL_MISMATCH"
  | "COLUMN_COUNT_MISMATCH"
  // level as a whole
  | "NO_TRAY_OR_GENERATION"
  | "DIFFICULTY_WITHOUT_TRAY"
  | "DIFFICULTY_LABEL_MISMATCH"
  // mechanics (schema version 2)
  | "UNKNOWN_MECHANIC"
  | "DUPLICATE_MECHANIC"
  | "MECHANIC_WITHOUT_DATA"
  | "MECHANIC_NOT_ENABLED"
  | "MECHANICS_NEED_TRAY"
  | "MYSTERY_CELL"
  | "DUPLICATE_MYSTERY_CELL"
  | "MYSTERY_NEVER_REVEALED"
  | "MECHANICS_NOT_COMBINABLE"
  | "ICE_CELL"
  | "DUPLICATE_ICE_CELL"
  | "ICE_NEVER_MELTS"
  | "KEY_CELL"
  | "DUPLICATE_KEY"
  | "DUPLICATE_KEY_CELL"
  | "LOCK_CELL"
  | "DUPLICATE_LOCK_CELL"
  | "UNKNOWN_KEY"
  | "KEY_NEVER_COLLECTED"
  | "LOCK_NEVER_OPENS"
  | "DUPLICATE_CRATE_COLOR"
  | "STACKED_CELL"
  | "DUPLICATE_STACKED_CELL"
  | "STACKED_COLOR"
  | "ROAD_CELL"
  | "DUPLICATE_ROAD"
  | "ROAD_ALREADY_OPEN"
  | "ROAD_CONDITION"
  | "ROAD_COLLECT_CELL"
  | "ROAD_UNKNOWN_KEY"
  | "ROAD_NEVER_OPENS"
  // warnings
  | "UNUSED_PALETTE_COLOR"
  | "DUPLICATE_PALETTE_COLOR"
  | "BLOCK_SIZE_OVERRIDE"
  | "MYSTERY_REVEALED_AT_START"
  | "KEY_WITHOUT_LOCK"
  | "CARGO_CAPACITY_UNUSED"
  | "CHALLENGE_ACTION_UNAFFORDABLE";

export interface Issue {
  code: IssueCode;
  /** JSON Pointer (RFC 6901) to the offending value; "" is the whole document. */
  path: string;
  message: string;
}

export interface ReadResult {
  ok: boolean;
  /** Set only when there are no errors. */
  level?: LevelDefinition;
  errors: Issue[];
  warnings: Issue[];
}

export const LIMITS = {
  side: [1, 64],
  palette: [1, 32],
  slotCount: [1, 6],
  columns: [1, 10],
  crateId: [0, 999_999],
  crateCount: [1, 9_999],
  crateColors: [2, 4],
  seed: [0, 2_147_483_647],
  shuffle: [0, 100],
  blockSize: [1, 9_999],
  candidates: [1, 1_000],
  randomGames: [1, 10_000],
  nameLength: 64,
  mechanics: [1, 16],
  cell: [0, 64 * 64 - 1],
  iceLayers: ICE_LAYERS,
} as const;

const ID = /^[a-z0-9][a-z0-9_-]{0,63}$/;
const HEX = /^#[0-9a-fA-F]{6}$/;
const EDGES = ["bottom", "sides", "all"];
const LABELS = ["Easy", "Medium", "Hard", "Expert"];

const ROOT_KEYS = [
  "$schema",
  "schemaVersion",
  "levelId",
  "themeId",
  "name",
  "picture",
  "edges",
  "slotCount",
  "tray",
  "generation",
  "difficultyMetadata",
  "extensions",
];
const ROOT_REQUIRED = ["levelId", "themeId", "name", "picture", "edges", "slotCount"];
// Version 2: the same, plus a required "rules" (after slotCount, as written).
const ROOT_KEYS_V2 = [...ROOT_KEYS.slice(0, ROOT_KEYS.indexOf("slotCount") + 1), "rules", ...ROOT_KEYS.slice(ROOT_KEYS.indexOf("slotCount") + 1)];
const ROOT_REQUIRED_V2 = [...ROOT_REQUIRED, "rules"];

type Json = unknown;
type Obj = Record<string, Json>;

/** Escapes one JSON Pointer token. */
const token = (key: string | number) => String(key).replace(/~/g, "~0").replace(/\//g, "~1");
const at = (path: string, key: string | number) => `${path}/${token(key)}`;
const isObject = (v: Json): v is Obj => typeof v === "object" && v !== null && !Array.isArray(v);
const has = (o: Obj, k: string) => Object.prototype.hasOwnProperty.call(o, k);
const typeName = (v: Json) => (v === null ? "null" : Array.isArray(v) ? "array" : typeof v);

class Checker {
  readonly errors: Issue[] = [];
  readonly warnings: Issue[] = [];

  error(code: IssueCode, path: string, message: string): void {
    this.errors.push({ code, path, message });
  }

  warn(code: IssueCode, path: string, message: string): void {
    this.warnings.push({ code, path, message });
  }

  /** An object with exactly the allowed keys and all required ones. False if `v` is not an object. */
  object(v: Json, path: string, allowed: readonly string[], required: readonly string[]): v is Obj {
    if (!isObject(v)) {
      this.error("WRONG_TYPE", path, `expected an object, got ${typeName(v)}`);
      return false;
    }
    for (const k of Object.keys(v)) if (!allowed.includes(k)) this.error("UNKNOWN_FIELD", at(path, k), `unknown field "${k}"`);
    for (const k of required) if (!has(v, k)) this.error("MISSING_FIELD", at(path, k), `missing required field "${k}"`);
    return true;
  }

  integer(v: Json, path: string, min: number, max: number): number | undefined {
    if (typeof v !== "number" || !Number.isInteger(v)) {
      this.error("WRONG_TYPE", path, `expected an integer, got ${typeName(v) === "number" ? String(v) : typeName(v)}`);
      return undefined;
    }
    if (v < min || v > max) {
      this.error("OUT_OF_RANGE", path, `${v} is outside ${min}..${max}`);
      return undefined;
    }
    return v;
  }

  number(v: Json, path: string, min: number, max: number): number | undefined {
    if (typeof v !== "number") {
      this.error("WRONG_TYPE", path, `expected a number, got ${typeName(v)}`);
      return undefined;
    }
    if (!(v >= min && v <= max)) {
      this.error("OUT_OF_RANGE", path, `${v} is outside ${min}..${max}`);
      return undefined;
    }
    return v;
  }

  string(v: Json, path: string): string | undefined {
    if (typeof v !== "string") {
      this.error("WRONG_TYPE", path, `expected a string, got ${typeName(v)}`);
      return undefined;
    }
    return v;
  }

  boolean(v: Json, path: string): boolean | undefined {
    if (typeof v !== "boolean") {
      this.error("WRONG_TYPE", path, `expected a boolean, got ${typeName(v)}`);
      return undefined;
    }
    return v;
  }

  array(v: Json, path: string): Json[] | undefined {
    if (!Array.isArray(v)) {
      this.error("WRONG_TYPE", path, `expected an array, got ${typeName(v)}`);
      return undefined;
    }
    return v;
  }

  /** An array whose length is within min..max (OUT_OF_RANGE on the array otherwise). */
  arrayOfLength(v: Json, path: string, min: number, max: number): Json[] | undefined {
    const a = this.array(v, path);
    if (!a) return undefined;
    if (a.length < min || a.length > max) {
      this.error("OUT_OF_RANGE", path, `has ${a.length} items, expected ${min}..${max}`);
      return undefined;
    }
    return a;
  }

  /** Number of errors so far, to tell whether a section added any. */
  get count(): number {
    return this.errors.length;
  }
}

interface PictureInfo {
  width: number;
  height: number;
  palette: string[];
  cells: number[];
}

function checkPicture(c: Checker, v: Json): { picture?: PictureInfo; palette?: string[] } {
  const path = "/picture";
  const before = c.count;
  if (!c.object(v, path, ["width", "height", "cells", "palette"], ["width", "height", "cells", "palette"])) return {};
  const width = has(v, "width") ? c.integer(v.width, at(path, "width"), ...LIMITS.side) : undefined;
  const height = has(v, "height") ? c.integer(v.height, at(path, "height"), ...LIMITS.side) : undefined;

  let palette: string[] | undefined;
  if (has(v, "palette")) {
    const raw = c.arrayOfLength(v.palette, at(path, "palette"), ...LIMITS.palette);
    if (raw) {
      const paletteBefore = c.count;
      raw.forEach((p, i) => {
        const s = c.string(p, at(at(path, "palette"), i));
        if (s !== undefined && !HEX.test(s)) c.error("INVALID_VALUE", at(at(path, "palette"), i), `"${s}" is not a #rrggbb color`);
      });
      if (c.count === paletteBefore) palette = raw as string[];
    }
  }

  let cells: number[] | undefined;
  if (has(v, "cells")) {
    const raw = c.array(v.cells, at(path, "cells"));
    if (raw) {
      const cellsBefore = c.count;
      raw.forEach((x, i) => {
        if (typeof x !== "number" || !Number.isInteger(x)) {
          c.error("WRONG_TYPE", at(at(path, "cells"), i), `expected an integer, got ${typeName(x) === "number" ? String(x) : typeName(x)}`);
        }
      });
      if (c.count === cellsBefore) cells = raw as number[];
    }
  }

  if (c.count !== before || width === undefined || height === undefined || !palette || !cells) return { palette };
  return { picture: { width, height, palette, cells }, palette };
}

/** S1: the picture's cells against its size and palette. Returns true if the picture is playable. */
/**
 * The cubes under the picture's cubes (Task 46), by color: only well-placed ones (on a cube of the picture, a palette
 * color, the first for their cell) of a level that turns stacks on; undefined when there are none. The rest is reported
 * with the rules (S6).
 */
function underCounts(rules: RulesInfo | undefined, p: PictureInfo | undefined): number[] | undefined {
  if (!rules?.stacked || !rules.mechanics.includes("stacked") || !p) return undefined;
  const counts = new Array<number>(p.palette.length).fill(0);
  const seen = new Set<number>();
  let any = false;
  for (const m of rules.stacked) {
    if (m.cell >= p.cells.length || p.cells[m.cell] < 0 || p.cells[m.cell] >= p.palette.length) continue;
    if (m.color >= p.palette.length || seen.has(m.cell)) continue;
    seen.add(m.cell);
    counts[m.color]++;
    any = true;
  }
  return any ? counts : undefined;
}

function checkPictureRules(c: Checker, p: PictureInfo, under?: number[]): boolean {
  const path = "/picture";
  if (p.cells.length !== p.width * p.height) {
    c.error("CELLS_LENGTH", at(path, "cells"), `has ${p.cells.length} cells, expected width * height = ${p.width * p.height}`);
    return false;
  }
  let bad = false;
  p.cells.forEach((x, i) => {
    if (x < -1 || x >= p.palette.length) {
      c.error("CELL_COLOR", at(at(path, "cells"), i), `${x} is neither EMPTY (-1) nor a palette index 0..${p.palette.length - 1}`);
      bad = true;
    }
  });
  if (bad) return false;
  const used = new Array<number>(p.palette.length).fill(0);
  for (const x of p.cells) if (x >= 0) used[x]++;
  if (used.every((n) => n === 0)) {
    c.error("EMPTY_PICTURE", at(path, "cells"), "the picture has no cubes");
    return false;
  }
  used.forEach((n, k) => {
    if (n === 0 && !(under && under[k] > 0)) c.warn("UNUSED_PALETTE_COLOR", at(at(path, "palette"), k), `palette color ${k} is not used by any cell`);
  });
  const seen = new Map<string, number>();
  p.palette.forEach((hex, k) => {
    const key = hex.toLowerCase();
    if (seen.has(key)) c.warn("DUPLICATE_PALETTE_COLOR", at(at(path, "palette"), k), `same color as palette entry ${seen.get(key)}`);
    else seen.set(key, k);
  });
  return true;
}

interface CrateInfo {
  id: number;
  color: number;
  count: number;
  path: string;
  /** A multi-color crate's colors (Task 45), each with its trucks and path; undefined for a classic crate. */
  quota?: { color: number; count: number; path: string }[];
}

const trucksIn = (k: CrateInfo, color: number) =>
  k.quota ? k.quota.filter((q) => q.color === color).reduce((n, q) => n + q.count, 0) : k.color === color ? k.count : 0;

/**
 * The tray's structure. In version 2 a crate may be a multi-color one (Task 45): { "id", "colors": [{ "color", "count" }, ...] },
 * 2 to 4 colors; whether the mechanic is on is checked with the rules (S6). Version 1 knows only the classic crate.
 */
function checkTray(c: Checker, v: Json, v2: boolean): CrateInfo[][] | undefined {
  const path = "/tray";
  const before = c.count;
  if (!c.object(v, path, ["columns"], ["columns"])) return undefined;
  if (!has(v, "columns")) return undefined;
  const cols = c.arrayOfLength(v.columns, at(path, "columns"), ...LIMITS.columns);
  if (!cols) return undefined;
  const out: CrateInfo[][] = [];
  cols.forEach((col, ci) => {
    const colPath = at(at(path, "columns"), ci);
    const crates = c.array(col, colPath);
    const list: CrateInfo[] = [];
    out.push(list);
    crates?.forEach((k, ki) => {
      const p = at(colPath, ki);
      if (v2 && isObject(k) && has(k, "colors")) {
        const multi = checkMultiCrate(c, k, p);
        if (multi) list.push(multi);
        return;
      }
      if (!c.object(k, p, ["id", "color", "count"], ["id", "color", "count"])) return;
      const id = has(k, "id") ? c.integer(k.id, at(p, "id"), ...LIMITS.crateId) : undefined;
      const color = has(k, "color") ? c.integer(k.color, at(p, "color"), 0, Number.MAX_SAFE_INTEGER) : undefined;
      const count = has(k, "count") ? c.integer(k.count, at(p, "count"), ...LIMITS.crateCount) : undefined;
      if (id !== undefined && color !== undefined && count !== undefined) list.push({ id, color, count, path: p });
    });
  });
  return c.count === before ? out : undefined;
}

function checkMultiCrate(c: Checker, k: Json, p: string): CrateInfo | undefined {
  if (!c.object(k, p, ["id", "colors"], ["id", "colors"])) return undefined;
  const id = has(k, "id") ? c.integer(k.id, at(p, "id"), ...LIMITS.crateId) : undefined;
  const colors = c.arrayOfLength((k as Record<string, Json>).colors, at(p, "colors"), ...LIMITS.crateColors);
  if (!colors) return undefined;
  const quota: { color: number; count: number; path: string }[] = [];
  let ok = id !== undefined;
  colors.forEach((e, j) => {
    const q = at(at(p, "colors"), j);
    if (!c.object(e, q, ["color", "count"], ["color", "count"])) {
      ok = false;
      return;
    }
    const color = has(e, "color") ? c.integer(e.color, at(q, "color"), 0, Number.MAX_SAFE_INTEGER) : undefined;
    const count = has(e, "count") ? c.integer(e.count, at(q, "count"), ...LIMITS.crateCount) : undefined;
    if (color !== undefined && count !== undefined) quota.push({ color, count, path: q });
    else ok = false;
  });
  if (!ok || id === undefined) return undefined;
  return { id, color: quota[0].color, count: quota.reduce((n, q) => n + q.count, 0), path: p, quota };
}

/** S2: the tray against itself and the picture. */
function checkTrayRules(c: Checker, columns: CrateInfo[][], palette: string[] | undefined, picture: PictureInfo | undefined, under?: number[]): void {
  const crates = columns.flat();
  if (crates.length === 0) {
    c.error("TRAY_EMPTY", "/tray/columns", "the tray has no crates");
    return;
  }
  const ids = new Set<number>();
  for (const k of crates) {
    if (ids.has(k.id)) c.error("DUPLICATE_CRATE_ID", at(k.path, "id"), `crate id ${k.id} is used more than once`);
    ids.add(k.id);
  }
  for (const k of crates) {
    if (!k.quota) continue;
    k.quota.forEach((q, j) => {
      if (k.quota!.slice(0, j).some((o) => o.color === q.color)) c.error("DUPLICATE_CRATE_COLOR", at(q.path, "color"), `color ${q.color} is listed twice in this crate`);
    });
    const total = k.quota.reduce((n, q) => n + q.count, 0);
    if (total > LIMITS.crateCount[1]) c.error("OUT_OF_RANGE", at(k.path, "colors"), `the crate holds ${total} trucks; at most ${LIMITS.crateCount[1]}`);
  }
  if (!palette) return;
  let badColor = false;
  for (const k of crates) {
    for (const q of k.quota ?? [k]) {
      if (q.color < palette.length) continue;
      c.error("CRATE_COLOR", at(q.path, "color"), `${q.color} is not a palette index 0..${palette.length - 1}`);
      badColor = true;
    }
  }
  if (badColor || !picture) return;
  for (let color = 0; color < palette.length; color++) {
    const cubes = picture.cells.filter((x) => x === color).length + (under ? under[color] : 0);
    const trucks = crates.reduce((n, k) => n + trucksIn(k, color), 0);
    if (cubes !== trucks) {
      c.error("TRAY_TOTAL_MISMATCH", `/picture/palette/${color}`, `color ${color} has ${cubes} cubes but ${trucks} trucks in the tray`);
    }
  }
}

function checkGeneration(c: Checker, v: Json): { ok: boolean; columns?: number } {
  const path = "/generation";
  const before = c.count;
  const keys = ["seed", "shuffle", "targetWinRate", "columns", "bigChance", "minBlock", "maxBlock", "candidates"];
  if (!c.object(v, path, keys, ["seed", "shuffle"])) return { ok: false };
  if (has(v, "seed")) c.integer(v.seed, at(path, "seed"), ...LIMITS.seed);
  if (has(v, "shuffle")) c.number(v.shuffle, at(path, "shuffle"), ...LIMITS.shuffle);
  if (has(v, "targetWinRate")) c.number(v.targetWinRate, at(path, "targetWinRate"), 0, 1);
  const columns = has(v, "columns") ? c.integer(v.columns, at(path, "columns"), ...LIMITS.columns) : GENERATION_DEFAULTS.columns;
  if (has(v, "bigChance")) c.number(v.bigChance, at(path, "bigChance"), 0, 1);
  for (const k of ["minBlock", "maxBlock"]) {
    if (!has(v, k)) continue;
    if (c.integer(v[k], at(path, k), ...LIMITS.blockSize) !== undefined) {
      c.warn("BLOCK_SIZE_OVERRIDE", at(path, k), `${k} overrides the derived crate sizes and is not always honoured (TS_BASELINE F-4)`);
    }
  }
  if (has(v, "candidates")) c.integer(v.candidates, at(path, "candidates"), ...LIMITS.candidates);
  return { ok: c.count === before, columns };
}

function checkDifficulty(c: Checker, v: Json): void {
  const path = "/difficultyMetadata";
  if (!c.object(v, path, ["winRate", "label", "randomGames", "greedy"], ["winRate", "label"])) return;
  const winRate = has(v, "winRate") ? c.number(v.winRate, at(path, "winRate"), 0, 1) : undefined;
  let label: string | undefined;
  if (has(v, "label")) {
    label = c.string(v.label, at(path, "label"));
    if (label !== undefined && !LABELS.includes(label)) {
      c.error("INVALID_VALUE", at(path, "label"), `"${label}" is not one of ${LABELS.join(", ")}`);
      label = undefined;
    }
  }
  if (has(v, "randomGames")) c.integer(v.randomGames, at(path, "randomGames"), ...LIMITS.randomGames);
  if (has(v, "greedy")) {
    const g = v.greedy;
    const gp = at(path, "greedy");
    if (c.object(g, gp, ["solved", "ticks", "taps"], ["solved", "ticks", "taps"])) {
      if (has(g, "solved")) c.boolean(g.solved, at(gp, "solved"));
      if (has(g, "ticks")) c.integer(g.ticks, at(gp, "ticks"), 0, Number.MAX_SAFE_INTEGER);
      if (has(g, "taps")) c.integer(g.taps, at(gp, "taps"), 0, Number.MAX_SAFE_INTEGER);
    }
  }
  if (winRate !== undefined && label !== undefined && label !== difficultyLabel(winRate)) {
    c.error("DIFFICULTY_LABEL_MISMATCH", at(path, "label"), `win rate ${winRate} is "${difficultyLabel(winRate)}", not "${label}"`);
  }
}

interface MysteryInfo {
  cell: number;
  reveal: MysteryReveal;
  path: string;
}

interface IceInfo {
  cell: number;
  layers: number;
  path: string;
}

/** A road opening (Task 47): its cell, side, condition and path. */
interface RoadInfo {
  cell: number;
  side: Side;
  collect?: number;
  key?: string;
  path: string;
}

interface StackedInfo {
  cell: number;
  color: number;
  path: string;
}

interface RulesInfo {
  mechanics: string[];
  /** The mystery cubes; undefined without a "mystery" section. */
  mystery?: MysteryInfo[];
  /** The iced cubes (Task 43); undefined without an "ice" section. */
  ice?: IceInfo[];
  /** The keys and locks (Task 44); undefined without a "keys" section. */
  keys?: { cubes: KeyInfo[]; locks: KeyInfo[] };
  /** The cubes under others (Task 46); undefined without a "stacked" section. */
  stacked?: StackedInfo[];
  /** The road openings (Task 47); undefined without a "roads" section. */
  roads?: RoadInfo[];
  /** The trucks' cargo capacity (Task 48); undefined without a "bigTrucks" section. */
  bigTrucks?: number;
  /** The challenge budget and tactics (Task 49); undefined without a "challenge" section. */
  challenge?: { budget: number; actions: Record<string, number> };
}

/** A key cube or a lock: its cell, the key's name and its path. */
interface KeyInfo {
  cell: number;
  key: string;
  path: string;
}

/** The structure of "rules" (version 2). Undefined if anything in it is malformed (then S6 is skipped). */
function checkRules(c: Checker, v: Json): RulesInfo | undefined {
  const path = "/rules";
  const before = c.count;
  if (!c.object(v, path, ["mechanics", "mystery", "ice", "keys", "stacked", "roads", "bigTrucks", "challenge"], ["mechanics"])) return undefined;
  const info: RulesInfo = { mechanics: [] };
  if (has(v, "mechanics")) {
    const list = c.arrayOfLength(v.mechanics, at(path, "mechanics"), ...LIMITS.mechanics);
    list?.forEach((x, k) => {
      const p = at(at(path, "mechanics"), k);
      const name = c.string(x, p);
      if (name === undefined) return;
      if (!(MECHANICS as readonly string[]).includes(name)) c.error("UNKNOWN_MECHANIC", p, `"${name}" is not a mechanic this reader knows (${MECHANICS.join(", ")})`);
      else if (info.mechanics.includes(name)) c.error("DUPLICATE_MECHANIC", p, `"${name}" is listed twice`);
      else info.mechanics.push(name);
    });
  }
  if (has(v, "mystery")) info.mystery = checkMystery(c, v.mystery);
  if (has(v, "ice")) info.ice = checkIce(c, v.ice);
  if (has(v, "keys")) info.keys = checkKeys(c, v.keys);
  if (has(v, "stacked")) info.stacked = checkStacked(c, v.stacked);
  if (has(v, "roads")) info.roads = checkRoads(c, v.roads);
  if (has(v, "bigTrucks")) info.bigTrucks = checkBigTrucks(c, v.bigTrucks);
  if (has(v, "challenge")) info.challenge = checkChallenge(c, v.challenge);
  return c.count === before ? info : undefined;
}

/**
 * The `rules.challenge` section (Task 49, docs/CHALLENGE.md): a budget of 0 to 99 tactic points and the tactics allowed
 * ("actions": tactic → cost 1 to 99; an empty object allows none). A name that is no tactic is an unknown field.
 */
function checkChallenge(c: Checker, v: Json): { budget: number; actions: Record<string, number> } | undefined {
  const path = "/rules/challenge";
  if (!c.object(v, path, ["budget", "actions"], ["budget", "actions"]) || !has(v, "budget") || !has(v, "actions")) return undefined;
  const budget = c.integer(v.budget, at(path, "budget"), ...CHALLENGE_BUDGET);
  if (!c.object(v.actions, at(path, "actions"), CHALLENGE_ACTIONS, [])) return undefined;
  const actions: Record<string, number> = {};
  let ok = budget !== undefined;
  for (const [name, x] of Object.entries(v.actions)) {
    if (!(CHALLENGE_ACTIONS as readonly string[]).includes(name)) continue;
    const cost = c.integer(x, at(at(path, "actions"), name), ...CHALLENGE_COST);
    if (cost === undefined) ok = false;
    else actions[name] = cost;
  }
  return ok && budget !== undefined ? { budget, actions } : undefined;
}

/** The `rules.bigTrucks` section (Task 48): a cargo capacity of 2 to 4 cubes a truck. */
function checkBigTrucks(c: Checker, v: Json): number | undefined {
  const path = "/rules/bigTrucks";
  if (!c.object(v, path, ["cargoCapacity"], ["cargoCapacity"]) || !has(v, "cargoCapacity")) return undefined;
  return c.integer(v.cargoCapacity, at(path, "cargoCapacity"), ...CARGO_CAPACITY);
}

function checkRoads(c: Checker, v: Json): RoadInfo[] | undefined {
  const path = "/rules/roads";
  if (!c.object(v, path, ["openings"], ["openings"]) || !has(v, "openings")) return undefined;
  const list = c.arrayOfLength(v.openings, at(path, "openings"), 1, LIMITS.cell[1] + 1);
  if (!list) return undefined;
  const out: RoadInfo[] = [];
  list.forEach((m, k) => {
    const p = at(at(path, "openings"), k);
    if (!c.object(m, p, ["cell", "side", "collect", "key"], ["cell", "side"])) return;
    const cell = has(m, "cell") ? c.integer(m.cell, at(p, "cell"), ...LIMITS.cell) : undefined;
    let side: Side | undefined;
    if (has(m, "side")) {
      const s = c.string(m.side, at(p, "side"));
      if (s !== undefined && (SIDES as readonly string[]).includes(s)) side = s as Side;
      else if (s !== undefined) c.error("INVALID_VALUE", at(p, "side"), `"${s}" is not one of ${SIDES.join(", ")}`);
    }
    // Which of the two conditions it has is a rule (ROAD_CONDITION); here only their types.
    const collect = has(m, "collect") ? c.integer(m.collect, at(p, "collect"), ...LIMITS.cell) : undefined;
    let key: string | undefined;
    let keyOk = true;
    if (has(m, "key")) {
      key = c.string(m.key, at(p, "key"));
      if (key !== undefined && !KEY_ID.test(key)) {
        c.error("INVALID_VALUE", at(p, "key"), `"${key}" is not a key name: a lowercase letter, then up to 31 lowercase letters, digits or '-'`);
        key = undefined;
      }
      keyOk = key !== undefined;
    }
    if (cell !== undefined && side !== undefined && (!has(m, "collect") || collect !== undefined) && keyOk) out.push({ cell, side, collect, key, path: p });
  });
  return out;
}

function checkStacked(c: Checker, v: Json): StackedInfo[] | undefined {
  const path = "/rules/stacked";
  if (!c.object(v, path, ["cubes"], ["cubes"]) || !has(v, "cubes")) return undefined;
  const cubes = c.arrayOfLength(v.cubes, at(path, "cubes"), 1, LIMITS.cell[1] + 1);
  if (!cubes) return undefined;
  const out: StackedInfo[] = [];
  cubes.forEach((m, k) => {
    const p = at(at(path, "cubes"), k);
    if (!c.object(m, p, ["cell", "color"], ["cell", "color"])) return;
    const cell = has(m, "cell") ? c.integer(m.cell, at(p, "cell"), ...LIMITS.cell) : undefined;
    // Range is a rule (STACKED_COLOR, against the palette); here only the type, as for a crate's color.
    const color = has(m, "color") ? c.integer(m.color, at(p, "color"), 0, Number.MAX_SAFE_INTEGER) : undefined;
    if (cell !== undefined && color !== undefined) out.push({ cell, color, path: p });
  });
  return out;
}

function checkKeys(c: Checker, v: Json): { cubes: KeyInfo[]; locks: KeyInfo[] } | undefined {
  const path = "/rules/keys";
  if (!c.object(v, path, ["cubes", "locks"], ["cubes", "locks"]) || !has(v, "cubes") || !has(v, "locks")) return undefined;
  return { cubes: checkKeyList(c, v.cubes, at(path, "cubes")), locks: checkKeyList(c, v.locks, at(path, "locks")) };
}

function checkKeyList(c: Checker, v: Json, path: string): KeyInfo[] {
  const out: KeyInfo[] = [];
  const list = c.arrayOfLength(v, path, 1, LIMITS.cell[1] + 1);
  list?.forEach((m, k) => {
    const p = at(path, k);
    if (!c.object(m, p, ["cell", "key"], ["cell", "key"])) return;
    const cell = has(m, "cell") ? c.integer(m.cell, at(p, "cell"), ...LIMITS.cell) : undefined;
    let key: string | undefined;
    if (has(m, "key")) {
      key = c.string(m.key, at(p, "key"));
      if (key !== undefined && !KEY_ID.test(key)) {
        c.error("INVALID_VALUE", at(p, "key"), `"${key}" is not a key name: a lowercase letter, then up to 31 lowercase letters, digits or '-'`);
        key = undefined;
      }
    }
    if (cell !== undefined && key !== undefined) out.push({ cell, key, path: p });
  });
  return out;
}

function checkIce(c: Checker, v: Json): IceInfo[] | undefined {
  const path = "/rules/ice";
  if (!c.object(v, path, ["cubes"], ["cubes"]) || !has(v, "cubes")) return undefined;
  const cubes = c.arrayOfLength(v.cubes, at(path, "cubes"), 1, LIMITS.cell[1] + 1);
  if (!cubes) return undefined;
  const out: IceInfo[] = [];
  cubes.forEach((m, k) => {
    const p = at(at(path, "cubes"), k);
    if (!c.object(m, p, ["cell", "layers"], ["cell", "layers"])) return;
    const cell = has(m, "cell") ? c.integer(m.cell, at(p, "cell"), ...LIMITS.cell) : undefined;
    const layers = has(m, "layers") ? c.integer(m.layers, at(p, "layers"), ...LIMITS.iceLayers) : undefined;
    if (cell !== undefined && layers !== undefined) out.push({ cell, layers, path: p });
  });
  return out;
}

function checkMystery(c: Checker, v: Json): MysteryInfo[] | undefined {
  const path = "/rules/mystery";
  if (!c.object(v, path, ["cubes"], ["cubes"]) || !has(v, "cubes")) return undefined;
  const cubes = c.arrayOfLength(v.cubes, at(path, "cubes"), 1, LIMITS.cell[1] + 1);
  if (!cubes) return undefined;
  const out: MysteryInfo[] = [];
  cubes.forEach((m, k) => {
    const p = at(at(path, "cubes"), k);
    if (!c.object(m, p, ["cell", "reveal"], ["cell", "reveal"])) return;
    const cell = has(m, "cell") ? c.integer(m.cell, at(p, "cell"), ...LIMITS.cell) : undefined;
    let reveal: MysteryReveal | undefined;
    if (has(m, "reveal")) {
      const s = c.string(m.reveal, at(p, "reveal"));
      if (s !== undefined && (MYSTERY_REVEALS as readonly string[]).includes(s)) reveal = s as MysteryReveal;
      else if (s !== undefined) c.error("INVALID_VALUE", at(p, "reveal"), `"${s}" is not one of ${MYSTERY_REVEALS.join(", ")}`);
    }
    if (cell !== undefined && reveal !== undefined) out.push({ cell, reveal, path: p });
  });
  return out;
}

/**
 * S6, mechanics: every mechanic turned on has its data and every data section is turned on; a level with mechanics has a
 * static tray (the generator does not know them yet); then each mechanic against the picture.
 */
function checkMechanicRules(
  c: Checker,
  rules: RulesInfo,
  picture: PictureInfo | undefined,
  edges: string | undefined,
  hasTray: boolean,
  tray: CrateInfo[][] | undefined,
): void {
  // Mechanics are combined only once their rules together are defined (Gate H); nothing else is checked before.
  let combined = false;
  rules.mechanics.forEach((m, k) => {
    const other = rules.mechanics.slice(0, k).find((o) => !canCombine(o, m));
    if (other === undefined) return;
    c.error("MECHANICS_NOT_COMBINABLE", at("/rules/mechanics", k), `"${m}" cannot be combined with "${other}" in one level yet`);
    combined = true;
  });
  if (combined) return;
  // A multi-color crate (Task 45) is the multiColor mechanic's data; known only once the tray's structure is.
  const multi = tray ? tray.flat().filter((k) => k.quota) : [];
  rules.mechanics.forEach((m, k) => {
    if (m === "multiColor") {
      if (tray && multi.length === 0) c.error("MECHANIC_WITHOUT_DATA", at("/rules/mechanics", k), `"multiColor" is turned on but no tray crate has "colors"`);
      return;
    }
    if ((m === "mystery" && !rules.mystery) || (m === "ice" && !rules.ice) || (m === "keys" && !rules.keys) || (m === "stacked" && !rules.stacked) || (m === "roads" && !rules.roads) || (m === "bigTrucks" && rules.bigTrucks === undefined) || (m === "challenge" && !rules.challenge)) {
      c.error("MECHANIC_WITHOUT_DATA", at("/rules/mechanics", k), `"${m}" is turned on but rules has no "${m}" section`);
    }
  });
  const mysteryOn = rules.mechanics.includes("mystery");
  const iceOn = rules.mechanics.includes("ice");
  const keysOn = rules.mechanics.includes("keys");
  const stackedOn = rules.mechanics.includes("stacked");
  const roadsOn = rules.mechanics.includes("roads");
  if (rules.mystery && !mysteryOn) c.error("MECHANIC_NOT_ENABLED", "/rules/mystery", `there is a "mystery" section but rules.mechanics does not turn it on`);
  if (rules.ice && !iceOn) c.error("MECHANIC_NOT_ENABLED", "/rules/ice", `there is an "ice" section but rules.mechanics does not turn it on`);
  if (rules.keys && !keysOn) c.error("MECHANIC_NOT_ENABLED", "/rules/keys", `there is a "keys" section but rules.mechanics does not turn it on`);
  if (rules.stacked && !stackedOn) c.error("MECHANIC_NOT_ENABLED", "/rules/stacked", `there is a "stacked" section but rules.mechanics does not turn it on`);
  if (rules.roads && !roadsOn) c.error("MECHANIC_NOT_ENABLED", "/rules/roads", `there is a "roads" section but rules.mechanics does not turn it on`);
  const bigTrucksOn = rules.mechanics.includes("bigTrucks");
  if (rules.bigTrucks !== undefined && !bigTrucksOn) {
    c.error("MECHANIC_NOT_ENABLED", "/rules/bigTrucks", `there is a "bigTrucks" section but rules.mechanics does not turn it on`);
  }
  // Big trucks (Task 48) haul more than one cube only for a crate of more than one: with none, they change nothing.
  if (rules.bigTrucks !== undefined && bigTrucksOn && tray && !tray.flat().some((k) => k.count > 1)) {
    c.warn("CARGO_CAPACITY_UNUSED", "/rules/bigTrucks/cargoCapacity", "every tray crate has a count of 1: no truck can haul more than one cube");
  }
  const challengeOn = rules.mechanics.includes("challenge");
  if (rules.challenge && !challengeOn) c.error("MECHANIC_NOT_ENABLED", "/rules/challenge", `there is a "challenge" section but rules.mechanics does not turn it on`);
  // A tactic that costs more than the whole budget can never be used (Task 49): allowed in name only.
  if (rules.challenge && challengeOn) {
    for (const a of CHALLENGE_ACTIONS) {
      const cost = rules.challenge.actions[a];
      if (cost !== undefined && cost > rules.challenge.budget) {
        c.warn("CHALLENGE_ACTION_UNAFFORDABLE", at("/rules/challenge/actions", a), `"${a}" costs ${cost} but the whole budget is ${rules.challenge.budget}: it can never be used`);
      }
    }
  }
  if (!rules.mechanics.includes("multiColor")) {
    for (const k of multi) c.error("MECHANIC_NOT_ENABLED", at(k.path, "colors"), `the crate has "colors" but rules.mechanics does not turn "multiColor" on`);
  }
  if (!hasTray) c.error("MECHANICS_NEED_TRAY", "/rules", "a level with mechanics needs a static tray: the generator does not know them yet");
  if (rules.mystery && mysteryOn && picture) checkMysteryRules(c, rules.mystery, picture, edges);
  if (rules.ice && iceOn && picture) checkIceRules(c, rules.ice, picture, edges);
  // Road openings (Task 47) first: a key cube may be reachable only through one, so the keys' dead-end check plays with
  // them (and is skipped while they are wrong).
  let roads: RoadInfo[] | undefined = [];
  if (roadsOn && rules.roads && picture) roads = checkRoadRules(c, rules.roads, picture, edges, keysOn ? rules.keys : undefined, keysOn);
  else if (roadsOn) roads = undefined;
  if (rules.keys && keysOn && picture) checkKeyRules(c, rules.keys, picture, edges, roads);
  if (rules.stacked && stackedOn && picture) checkStackedRules(c, rules.stacked, picture);
}

/** Does cell i lie on the picture's `side` edge? */
const onPictureEdge = (i: number, side: Side, w: number, h: number) =>
  side === "top" ? Math.floor(i / w) === 0 : side === "bottom" ? Math.floor(i / w) === h - 1 : side === "left" ? i % w === 0 : i % w === w - 1;

/** Is this edge open from the start (cube-hunt's openSides)? */
const openFromStart = (side: Side, edges: string) => (side === "bottom" ? true : side === "top" ? edges === "all" : edges !== "bottom");

/**
 * The road openings against the picture (Task 47, docs/ROADS.md): each on the named edge of the picture, on a side the
 * level's edges leave walled, no side twice; each with exactly one condition: a cube of the picture to collect, or a key a
 * key cube holds (keys turned on). Then, collecting every cube that can be collected in any order (analyzeKeys, with the
 * openings), each must open at some point. Returns the openings, or undefined when any is wrong.
 */
function checkRoadRules(
  c: Checker,
  roads: RoadInfo[],
  p: PictureInfo,
  edges: string | undefined,
  keys: { cubes: KeyInfo[]; locks: KeyInfo[] } | undefined,
  keysOn: boolean,
): RoadInfo[] | undefined {
  const n = p.width * p.height;
  let bad = false;
  const names = new Set<string>();
  if (keys) for (const k of keys.cubes) names.add(k.key);
  const seen = new Set<string>();
  for (const o of roads) {
    if (o.cell >= n) {
      c.error("ROAD_CELL", at(o.path, "cell"), `cell ${o.cell} is outside the ${p.width}x${p.height} picture`);
      bad = true;
    } else if (!onPictureEdge(o.cell, o.side, p.width, p.height)) {
      c.error("ROAD_CELL", at(o.path, "cell"), `cell ${o.cell} is not on the picture's ${o.side} edge`);
      bad = true;
    } else if (seen.has(`${o.cell}/${o.side}`)) {
      c.error("DUPLICATE_ROAD", o.path, `the ${o.side} side of cell ${o.cell} opens twice`);
      bad = true;
    } else {
      seen.add(`${o.cell}/${o.side}`);
      if (edges !== undefined && openFromStart(o.side, edges)) {
        c.error("ROAD_ALREADY_OPEN", at(o.path, "side"), `the ${o.side} edge is open from the start (edges "${edges}"): nothing to open`);
        bad = true;
      }
    }
    if ((o.collect !== undefined) === (o.key !== undefined)) {
      c.error(
        "ROAD_CONDITION",
        o.path,
        o.collect !== undefined ? `an opening has one condition: "collect" or "key", not both` : `an opening needs a condition: "collect" (a cube's cell) or "key"`,
      );
      bad = true;
    } else if (o.collect !== undefined && (o.collect >= n || p.cells[o.collect] === -1)) {
      c.error("ROAD_COLLECT_CELL", at(o.path, "collect"), o.collect >= n ? `cell ${o.collect} is outside the ${p.width}x${p.height} picture` : `cell ${o.collect} has no cube to collect`);
      bad = true;
    } else if (o.key !== undefined && !names.has(o.key)) {
      c.error("ROAD_UNKNOWN_KEY", at(o.path, "key"), keysOn ? `no key cube holds key "${o.key}"` : `key "${o.key}" needs the "keys" mechanic and a cube holding it`);
      bad = true;
    }
  }
  if (bad) return undefined;
  if (edges === undefined) return roads;
  // The keys must be right for the play to mean anything; if not, checkKeyRules says how.
  if (keys && !keysPlayable(keys, n, p.cells)) return roads;
  const { roadLeft } = analyzeKeys(p, edges, keys?.cubes ?? [], keys?.locks ?? [], roads);
  roads.forEach((o, k) => {
    if (!roadLeft.has(k)) return;
    c.error(
      "ROAD_NEVER_OPENS",
      o.path,
      o.collect !== undefined
        ? `the ${o.side} side of cell ${o.cell} never opens: the cube in cell ${o.collect} can never be collected`
        : `the ${o.side} side of cell ${o.cell} never opens: key "${o.key}" is never earned`,
    );
  });
  return roads;
}

/** Would the game's board take these keys and locks (Task 44)? The same as checkKeyRules finding no error in them. */
function keysPlayable(keys: { cubes: KeyInfo[]; locks: KeyInfo[] }, n: number, cells: number[]): boolean {
  const names = new Set<string>();
  const keyCells = new Set<number>();
  for (const m of keys.cubes) {
    if (m.cell >= n || cells[m.cell] === -1 || keyCells.has(m.cell) || names.has(m.key)) return false;
    keyCells.add(m.cell);
    names.add(m.key);
  }
  const lockCells = new Set<number>();
  for (const l of keys.locks) {
    if (l.cell >= n || lockCells.has(l.cell) || !names.has(l.key)) return false;
    lockCells.add(l.cell);
  }
  return true;
}

/**
 * The cubes under others against the picture (Task 46): each under a cube of the picture (a cell holds at most two cubes,
 * so one entry per cell) and of a palette color. Nothing can strand one: collecting the top cube always uncovers it,
 * reachable at once. The tray counting them is S2.
 */
function checkStackedRules(c: Checker, stacked: StackedInfo[], p: PictureInfo): void {
  const n = p.width * p.height;
  const seen = new Set<number>();
  for (const m of stacked) {
    if (m.cell >= n || p.cells[m.cell] === -1) {
      c.error("STACKED_CELL", at(m.path, "cell"), m.cell >= n ? `cell ${m.cell} is outside the ${p.width}x${p.height} picture` : `cell ${m.cell} has no cube to stand on top`);
    } else if (seen.has(m.cell)) {
      c.error("DUPLICATE_STACKED_CELL", at(m.path, "cell"), `cell ${m.cell} has two cubes under it: a cell holds at most two`);
    } else seen.add(m.cell);
    if (m.color >= p.palette.length) c.error("STACKED_COLOR", at(m.path, "color"), `${m.color} is not a palette index 0..${p.palette.length - 1}`);
  }
}

/**
 * The keys and locks against the picture (Task 44): each key cube on a cube of the picture, each key name held by one cube
 * and each cube holding one key; each lock inside the picture (on a cube: a locked cube; on an empty cell: a gate), no cell
 * locked twice, and each naming a key a cube holds. A key that opens nothing is a warning. Then, collecting every cube
 * that can be collected in any order (analyzeKeys), every key cube must be collected and every lock open: a key behind its
 * own lock, keys locking each other in a cycle, or a key walled in by gates it does not open is a dead end.
 */
function checkKeyRules(
  c: Checker,
  keys: { cubes: KeyInfo[]; locks: KeyInfo[] },
  p: PictureInfo,
  edges: string | undefined,
  roads: RoadInfo[] | undefined,
): void {
  const n = p.width * p.height;
  let bad = false;
  const names = new Map<string, KeyInfo>();
  const keyCells = new Set<number>();
  for (const m of keys.cubes) {
    if (m.cell >= n || p.cells[m.cell] === -1) {
      c.error("KEY_CELL", at(m.path, "cell"), m.cell >= n ? `cell ${m.cell} is outside the ${p.width}x${p.height} picture` : `cell ${m.cell} has no cube to hold a key`);
      bad = true;
    } else if (keyCells.has(m.cell)) {
      c.error("DUPLICATE_KEY_CELL", at(m.path, "cell"), `cell ${m.cell} holds two keys`);
      bad = true;
    } else keyCells.add(m.cell);
    if (names.has(m.key)) {
      c.error("DUPLICATE_KEY", at(m.path, "key"), `key "${m.key}" is held by two cubes`);
      bad = true;
    } else names.set(m.key, m);
  }
  const lockCells = new Set<number>();
  const used = new Set<string>();
  for (const l of keys.locks) {
    if (l.cell >= n) {
      c.error("LOCK_CELL", at(l.path, "cell"), `cell ${l.cell} is outside the ${p.width}x${p.height} picture`);
      bad = true;
    } else if (lockCells.has(l.cell)) {
      c.error("DUPLICATE_LOCK_CELL", at(l.path, "cell"), `cell ${l.cell} is locked twice`);
      bad = true;
    } else lockCells.add(l.cell);
    if (!names.has(l.key)) {
      c.error("UNKNOWN_KEY", at(l.path, "key"), `no key cube holds key "${l.key}"`);
      bad = true;
    } else used.add(l.key);
  }
  for (const m of keys.cubes) if (!used.has(m.key) && names.get(m.key) === m) c.warn("KEY_WITHOUT_LOCK", m.path, `key "${m.key}" opens no lock`);
  if (bad || edges === undefined || roads === undefined) return;
  const { keyLeft, lockLeft } = analyzeKeys(p, edges, keys.cubes, keys.locks, roads);
  for (const m of keys.cubes) {
    if (keyLeft.has(m.cell)) {
      c.error("KEY_NEVER_COLLECTED", m.path, `the key cube in cell ${m.cell} can never be collected, so key "${m.key}" is never earned (it is behind its own lock, in a cycle of keys, or walled in)`);
    }
  }
  for (const l of keys.locks) {
    if (lockLeft.has(l.cell)) c.error("LOCK_NEVER_OPENS", l.path, `the ${p.cells[l.cell] === -1 ? "gate" : "locked cube"} in cell ${l.cell} never opens: key "${l.key}" is never earned`);
  }
}

/**
 * The iced cubes against the picture (Task 43): each on a cube of the picture, none twice; then, collecting every cube that
 * can be collected in any order (analyzeIce), each must melt at some point.
 */
function checkIceRules(c: Checker, ice: IceInfo[], p: PictureInfo, edges: string | undefined): void {
  const n = p.width * p.height;
  const seen = new Set<number>();
  let bad = false;
  for (const m of ice) {
    if (m.cell >= n || p.cells[m.cell] === -1) {
      c.error("ICE_CELL", at(m.path, "cell"), m.cell >= n ? `cell ${m.cell} is outside the ${p.width}x${p.height} picture` : `cell ${m.cell} has no cube`);
      bad = true;
    } else if (seen.has(m.cell)) {
      c.error("DUPLICATE_ICE_CELL", at(m.path, "cell"), `cell ${m.cell} is iced twice`);
      bad = true;
    } else seen.add(m.cell);
  }
  if (bad || edges === undefined) return;
  const left = analyzeIce(p, edges, ice);
  for (const m of ice) {
    const l = left.get(m.cell) ?? 0;
    if (l > 0) c.error("ICE_NEVER_MELTS", m.path, `the cube in cell ${m.cell} can never melt: whatever is collected, ${l} of its ${m.layers} layers stay`);
  }
}

/**
 * The mystery cubes against the picture: each on a cube of the picture, none twice; then, collecting every cube that can
 * be collected in any order (analyzeMystery), each must be revealed at some point. One revealed by being exposed that is
 * exposed from the start is never a mystery: a warning.
 */
function checkMysteryRules(c: Checker, mystery: MysteryInfo[], p: PictureInfo, edges: string | undefined): void {
  const n = p.width * p.height;
  const seen = new Set<number>();
  let bad = false;
  for (const m of mystery) {
    if (m.cell >= n || p.cells[m.cell] === -1) {
      c.error("MYSTERY_CELL", at(m.path, "cell"), m.cell >= n ? `cell ${m.cell} is outside the ${p.width}x${p.height} picture` : `cell ${m.cell} has no cube`);
      bad = true;
    } else if (seen.has(m.cell)) {
      c.error("DUPLICATE_MYSTERY_CELL", at(m.path, "cell"), `cell ${m.cell} is a mystery cube twice`);
      bad = true;
    } else seen.add(m.cell);
  }
  if (bad || edges === undefined) return;
  const { never, atStart } = analyzeMystery(p, edges, mystery);
  for (const m of mystery) {
    if (never.has(m.cell)) c.error("MYSTERY_NEVER_REVEALED", m.path, `the cube in cell ${m.cell} can never be revealed: whatever is collected, its rule is never met`);
    else if (atStart.has(m.cell)) c.warn("MYSTERY_REVEALED_AT_START", m.path, `the cube in cell ${m.cell} is exposed from the start, so it is revealed before the first move`);
  }
}

/**
 * The game's reachability (cube-hunt Board, with mystery cubes) reduced to what can ever happen: empty cells joined to
 * an open edge are open; a cube is exposed when it lies on an open edge or next to an open cell; a hidden cube revealed
 * "exposed" shows its color once exposed, one revealed "neighborCollected" once a cube next to it is collected; a
 * shown, exposed cube can be collected, which opens its cell and any sealed gap behind it. Collecting everything that can
 * be, in any order, leaves the same cubes (collecting only ever opens and reveals): the hidden ones left can never be
 * revealed. The C# twin (MechanicCheck) asks the game's Board itself.
 */
export function analyzeMystery(p: { width: number; height: number; cells: number[] }, edges: string, mystery: { cell: number; reveal: MysteryReveal }[]) {
  const w = p.width;
  const h = p.height;
  const n = w * h;
  const cells = p.cells.slice();
  const hidden = new Uint8Array(n); // 1 = revealed when exposed, 2 = when a neighbor is collected
  for (const m of mystery) hidden[m.cell] = m.reveal === "exposed" ? 1 : 2;
  const open = new Uint8Array(n);
  const neighbors = (i: number) => {
    const x = i % w;
    const y = Math.floor(i / w);
    const out: number[] = [];
    if (x > 0) out.push(i - 1);
    if (x < w - 1) out.push(i + 1);
    if (y > 0) out.push(i - w);
    if (y < h - 1) out.push(i + w);
    return out;
  };
  const onEdge = (i: number) => {
    const x = i % w;
    const y = Math.floor(i / w);
    return y === h - 1 || (edges !== "bottom" && (x === 0 || x === w - 1)) || (edges === "all" && y === 0);
  };
  const flood = (start: number) => {
    const stack = [start];
    open[start] = 1;
    while (stack.length > 0) {
      for (const j of neighbors(stack.pop()!)) {
        if (cells[j] === -1 && open[j] === 0) {
          open[j] = 1;
          stack.push(j);
        }
      }
    }
  };
  const exposed = (i: number) => onEdge(i) || neighbors(i).some((j) => open[j] === 1);

  for (let i = 0; i < n; i++) if (cells[i] === -1 && open[i] === 0 && onEdge(i)) flood(i);
  const atStart = new Set<number>();
  for (const m of mystery) if (m.reveal === "exposed" && exposed(m.cell)) atStart.add(m.cell);

  let changed = true;
  while (changed) {
    changed = false;
    for (let i = 0; i < n; i++) {
      if (cells[i] === -1 || !exposed(i)) continue;
      if (hidden[i] === 1) hidden[i] = 0;
      if (hidden[i] !== 0) continue;
      cells[i] = -1;
      flood(i);
      for (const j of neighbors(i)) if (hidden[j] === 2) hidden[j] = 0;
      changed = true;
    }
  }
  const never = new Set<number>();
  for (const m of mystery) if (hidden[m.cell] !== 0) never.add(m.cell);
  return { never, atStart };
}

/**
 * Iced cubes (Task 43) the same way as analyzeMystery: an iced cube blocks and cannot be collected; each collection of a
 * cube next to it (left, right, up, down) takes one layer off; once none is left it is an ordinary cube. Collecting
 * everything that can be, in any order, leaves the same layers (each cube is collected at most once, and collecting only
 * ever opens and melts). Returns the layers left by cell; a cube with any left never melts. The C# twin (MechanicCheck)
 * asks the game's Board itself.
 */
export function analyzeIce(p: { width: number; height: number; cells: number[] }, edges: string, ice: { cell: number; layers: number }[]) {
  const w = p.width;
  const h = p.height;
  const n = w * h;
  const cells = p.cells.slice();
  const layers = new Uint8Array(n);
  for (const m of ice) layers[m.cell] = m.layers;
  const open = new Uint8Array(n);
  const neighbors = (i: number) => {
    const x = i % w;
    const y = Math.floor(i / w);
    const out: number[] = [];
    if (x > 0) out.push(i - 1);
    if (x < w - 1) out.push(i + 1);
    if (y > 0) out.push(i - w);
    if (y < h - 1) out.push(i + w);
    return out;
  };
  const onEdge = (i: number) => {
    const x = i % w;
    const y = Math.floor(i / w);
    return y === h - 1 || (edges !== "bottom" && (x === 0 || x === w - 1)) || (edges === "all" && y === 0);
  };
  const flood = (start: number) => {
    const stack = [start];
    open[start] = 1;
    while (stack.length > 0) {
      for (const j of neighbors(stack.pop()!)) {
        if (cells[j] === -1 && open[j] === 0) {
          open[j] = 1;
          stack.push(j);
        }
      }
    }
  };
  const exposed = (i: number) => onEdge(i) || neighbors(i).some((j) => open[j] === 1);

  for (let i = 0; i < n; i++) if (cells[i] === -1 && open[i] === 0 && onEdge(i)) flood(i);
  let changed = true;
  while (changed) {
    changed = false;
    for (let i = 0; i < n; i++) {
      if (cells[i] === -1 || layers[i] !== 0 || !exposed(i)) continue;
      cells[i] = -1;
      flood(i);
      for (const j of neighbors(i)) if (layers[j] > 0) layers[j]--;
      changed = true;
    }
  }
  const left = new Map<number, number>();
  for (const m of ice) left.set(m.cell, layers[m.cell]);
  return left;
}

/**
 * Keys and locks (Task 44) the same way as analyzeMystery: a locked cube blocks and cannot be collected; a gate (a lock on
 * an empty cell) is a wall that open space does not cross; collecting a key cube earns its key, which opens all its
 * locks at once (an opened gate next to open space opens at once, and so on behind it). Collecting everything that can be,
 * in any order, leaves the same cubes and locks (collecting only ever opens). Returns the key cubes never collected and
 * the locks never opened. Road openings (Task 47) take part too: one opens, for good, as its cube is collected or its key
 * earned, making its cell a way in (an empty one opens at once, with whatever it seals off, unless a gate still closes it);
 * the openings never opened are returned by index. The C# twin (MechanicCheck) asks the game's Board itself.
 */
export function analyzeKeys(
  p: { width: number; height: number; cells: number[] },
  edges: string,
  keys: { cell: number; key: string }[],
  locks: { cell: number; key: string }[],
  roads: { cell: number; collect?: number; key?: string }[] = [],
) {
  const w = p.width;
  const h = p.height;
  const n = w * h;
  const cells = p.cells.slice();
  const holds = new Map<number, string>();
  for (const k of keys) holds.set(k.cell, k.key);
  const locked = new Map<number, string>();
  for (const l of locks) locked.set(l.cell, l.key);
  const open = new Uint8Array(n);
  const neighbors = (i: number) => {
    const x = i % w;
    const y = Math.floor(i / w);
    const out: number[] = [];
    if (x > 0) out.push(i - 1);
    if (x < w - 1) out.push(i + 1);
    if (y > 0) out.push(i - w);
    if (y < h - 1) out.push(i + w);
    return out;
  };
  const way = new Uint8Array(n); // 1 = a road opening opened on this cell (Task 47)
  const roadOpen = roads.map(() => false);
  const onEdge = (i: number) => {
    const x = i % w;
    const y = Math.floor(i / w);
    return way[i] === 1 || y === h - 1 || (edges !== "bottom" && (x === 0 || x === w - 1)) || (edges === "all" && y === 0);
  };
  const flood = (start: number) => {
    const stack = [start];
    open[start] = 1;
    while (stack.length > 0) {
      for (const j of neighbors(stack.pop()!)) {
        if (cells[j] === -1 && open[j] === 0 && !locked.has(j)) {
          open[j] = 1;
          stack.push(j);
        }
      }
    }
  };
  const exposed = (i: number) => onEdge(i) || neighbors(i).some((j) => open[j] === 1);

  for (let i = 0; i < n; i++) if (cells[i] === -1 && open[i] === 0 && !locked.has(i) && onEdge(i)) flood(i);
  let changed = true;
  while (changed) {
    changed = false;
    for (let i = 0; i < n; i++) {
      if (cells[i] === -1 || locked.has(i) || !exposed(i)) continue;
      cells[i] = -1;
      flood(i);
      const key = holds.get(i);
      if (key !== undefined) {
        for (const l of locks) {
          if (l.key !== key || !locked.has(l.cell)) continue;
          locked.delete(l.cell);
          if (cells[l.cell] === -1 && open[l.cell] === 0 && exposed(l.cell)) flood(l.cell);
        }
      }
      roads.forEach((o, k) => {
        if (roadOpen[k] || !(o.collect === i || (key !== undefined && o.key === key))) return;
        roadOpen[k] = true;
        way[o.cell] = 1;
        if (cells[o.cell] === -1 && open[o.cell] === 0 && !locked.has(o.cell)) flood(o.cell);
      });
      changed = true;
    }
  }
  const keyLeft = new Set<number>();
  for (const k of keys) if (cells[k.cell] !== -1) keyLeft.add(k.cell);
  const lockLeft = new Set<number>(locked.keys());
  const roadLeft = new Set<number>();
  roadOpen.forEach((opened, k) => {
    if (!opened) roadLeft.add(k);
  });
  return { keyLeft, lockLeft, roadLeft };
}

/** Validates an already parsed JSON value. */
export function validateLevelDefinition(root: Json): ReadResult {
  const c = new Checker();
  const done = (): ReadResult => {
    const ok = c.errors.length === 0;
    return { ok, level: ok ? (root as LevelDefinition) : undefined, errors: c.errors, warnings: c.warnings };
  };

  if (!isObject(root)) {
    c.error("WRONG_TYPE", "", `expected an object, got ${typeName(root)}`);
    return done();
  }
  // The version decides the shape of everything else, so nothing more is checked without a known one.
  if (!has(root, "schemaVersion")) {
    c.error("MISSING_FIELD", "/schemaVersion", 'missing required field "schemaVersion"');
    return done();
  }
  const version = root.schemaVersion;
  if (typeof version !== "number" || !Number.isInteger(version)) {
    c.error("WRONG_TYPE", "/schemaVersion", `expected an integer, got ${typeName(version)}`);
    return done();
  }
  if (version < SCHEMA_VERSION || version > LATEST_SCHEMA_VERSION) {
    c.error("UNSUPPORTED_SCHEMA_VERSION", "/schemaVersion", `schema version ${version} is not supported (this reader knows ${SCHEMA_VERSION}..${LATEST_SCHEMA_VERSION})`);
    return done();
  }
  const v2 = version === MECHANICS_SCHEMA_VERSION;

  c.object(root, "", v2 ? ROOT_KEYS_V2 : ROOT_KEYS, v2 ? ROOT_REQUIRED_V2 : ROOT_REQUIRED);
  if (has(root, "$schema")) c.string(root.$schema, "/$schema");
  for (const k of ["levelId", "themeId"]) {
    if (!has(root, k)) continue;
    const s = c.string(root[k], `/${k}`);
    if (s !== undefined && !ID.test(s)) c.error("INVALID_VALUE", `/${k}`, `"${s}" must match ${ID.source}`);
  }
  if (has(root, "name")) {
    const s = c.string(root.name, "/name");
    if (s !== undefined && (s.trim().length === 0 || s.length > LIMITS.nameLength)) {
      c.error("INVALID_VALUE", "/name", `the name must be 1..${LIMITS.nameLength} characters and not blank`);
    }
  }
  let edges: string | undefined;
  if (has(root, "edges")) {
    const s = c.string(root.edges, "/edges");
    if (s !== undefined && EDGES.includes(s)) edges = s;
    else if (s !== undefined) c.error("INVALID_VALUE", "/edges", `"${s}" is not one of ${EDGES.join(", ")}`);
  }
  if (has(root, "slotCount")) c.integer(root.slotCount, "/slotCount", ...LIMITS.slotCount);
  if (has(root, "extensions") && !isObject(root.extensions)) {
    c.error("WRONG_TYPE", "/extensions", `expected an object, got ${typeName(root.extensions)}`);
  }

  // Structure of each section, then the rules between them (S1..S5 in docs/LEVEL_FORMAT.md).
  const { picture, palette } = has(root, "picture") ? checkPicture(c, root.picture) : {};
  const tray = has(root, "tray") ? checkTray(c, root.tray, v2) : undefined;
  const generation = has(root, "generation") ? checkGeneration(c, root.generation) : { ok: false };
  if (has(root, "difficultyMetadata")) checkDifficulty(c, root.difficultyMetadata);
  const rules = v2 && has(root, "rules") ? checkRules(c, root.rules) : undefined;

  const under = underCounts(rules, picture); // Task 46: the cubes under others count with the picture's
  const playable = picture ? checkPictureRules(c, picture, under) : false; // S1
  if (tray) checkTrayRules(c, tray, palette, playable ? picture : undefined, under); // S2
  if (tray && generation.ok && generation.columns !== undefined && generation.columns !== tray.length) {
    // S3
    c.error("COLUMN_COUNT_MISMATCH", "/tray/columns", `the tray has ${tray.length} columns but generation.columns is ${generation.columns}`);
  }
  if (has(root, "difficultyMetadata") && !has(root, "tray")) {
    // S4
    c.error("DIFFICULTY_WITHOUT_TRAY", "/difficultyMetadata", "difficultyMetadata describes a static tray, but there is none");
  }
  if (!has(root, "tray") && !has(root, "generation")) {
    // S5
    c.error("NO_TRAY_OR_GENERATION", "", "a level needs a static tray, generation settings, or both");
  }
  if (rules) checkMechanicRules(c, rules, playable ? picture : undefined, edges, has(root, "tray"), tray); // S6
  return done();
}

/** Parses and validates LevelDefinition JSON text (UTF-8, an optional BOM is ignored). */
export function readLevelDefinition(text: string): ReadResult {
  let root: Json;
  try {
    root = JSON.parse(text.charCodeAt(0) === 0xfeff ? text.slice(1) : text);
  } catch (e) {
    return { ok: false, errors: [{ code: "JSON_SYNTAX", path: "", message: (e as Error).message }], warnings: [] };
  }
  return validateLevelDefinition(root);
}
