/**
 * Reader and validator for LevelDefinition, schema versions 1 and 2 (2 = mechanics, docs/MECHANICS.md). The C# twin is
 * Assets/_CubeHaul/Levels/Scripts/LevelValidator.cs: both apply the same rules in the same order and report the
 * same issue codes at the same JSON Pointer paths, which the shared fixtures in LevelFormat/fixtures check.
 * The rules are listed in docs/LEVEL_FORMAT.md §5.
 */
import {
  canCombine,
  difficultyLabel,
  ICE_LAYERS,
  GENERATION_DEFAULTS,
  LATEST_SCHEMA_VERSION,
  MECHANICS,
  MECHANICS_SCHEMA_VERSION,
  MYSTERY_REVEALS,
  SCHEMA_VERSION,
  type LevelDefinition,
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
  // warnings
  | "UNUSED_PALETTE_COLOR"
  | "DUPLICATE_PALETTE_COLOR"
  | "BLOCK_SIZE_OVERRIDE"
  | "MYSTERY_REVEALED_AT_START";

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
function checkPictureRules(c: Checker, p: PictureInfo): boolean {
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
    if (n === 0) c.warn("UNUSED_PALETTE_COLOR", at(at(path, "palette"), k), `palette color ${k} is not used by any cell`);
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
}

function checkTray(c: Checker, v: Json): CrateInfo[][] | undefined {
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
      if (!c.object(k, p, ["id", "color", "count"], ["id", "color", "count"])) return;
      const id = has(k, "id") ? c.integer(k.id, at(p, "id"), ...LIMITS.crateId) : undefined;
      const color = has(k, "color") ? c.integer(k.color, at(p, "color"), 0, Number.MAX_SAFE_INTEGER) : undefined;
      const count = has(k, "count") ? c.integer(k.count, at(p, "count"), ...LIMITS.crateCount) : undefined;
      if (id !== undefined && color !== undefined && count !== undefined) list.push({ id, color, count, path: p });
    });
  });
  return c.count === before ? out : undefined;
}

/** S2: the tray against itself and the picture. */
function checkTrayRules(c: Checker, columns: CrateInfo[][], palette: string[] | undefined, picture: PictureInfo | undefined): void {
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
  if (!palette) return;
  let badColor = false;
  for (const k of crates) {
    if (k.color >= palette.length) {
      c.error("CRATE_COLOR", at(k.path, "color"), `${k.color} is not a palette index 0..${palette.length - 1}`);
      badColor = true;
    }
  }
  if (badColor || !picture) return;
  for (let color = 0; color < palette.length; color++) {
    const cubes = picture.cells.filter((x) => x === color).length;
    const trucks = crates.filter((k) => k.color === color).reduce((n, k) => n + k.count, 0);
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

interface RulesInfo {
  mechanics: string[];
  /** The mystery cubes; undefined without a "mystery" section. */
  mystery?: MysteryInfo[];
  /** The iced cubes (Task 43); undefined without an "ice" section. */
  ice?: IceInfo[];
}

/** The structure of "rules" (version 2). Undefined if anything in it is malformed (then S6 is skipped). */
function checkRules(c: Checker, v: Json): RulesInfo | undefined {
  const path = "/rules";
  const before = c.count;
  if (!c.object(v, path, ["mechanics", "mystery", "ice"], ["mechanics"])) return undefined;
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
  return c.count === before ? info : undefined;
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
function checkMechanicRules(c: Checker, rules: RulesInfo, picture: PictureInfo | undefined, edges: string | undefined, hasTray: boolean): void {
  // Mechanics are combined only once their rules together are defined (Gate H); nothing else is checked before.
  let combined = false;
  rules.mechanics.forEach((m, k) => {
    const other = rules.mechanics.slice(0, k).find((o) => !canCombine(o, m));
    if (other === undefined) return;
    c.error("MECHANICS_NOT_COMBINABLE", at("/rules/mechanics", k), `"${m}" cannot be combined with "${other}" in one level yet`);
    combined = true;
  });
  if (combined) return;
  rules.mechanics.forEach((m, k) => {
    if ((m === "mystery" && !rules.mystery) || (m === "ice" && !rules.ice)) {
      c.error("MECHANIC_WITHOUT_DATA", at("/rules/mechanics", k), `"${m}" is turned on but rules has no "${m}" section`);
    }
  });
  const mysteryOn = rules.mechanics.includes("mystery");
  const iceOn = rules.mechanics.includes("ice");
  if (rules.mystery && !mysteryOn) c.error("MECHANIC_NOT_ENABLED", "/rules/mystery", `there is a "mystery" section but rules.mechanics does not turn it on`);
  if (rules.ice && !iceOn) c.error("MECHANIC_NOT_ENABLED", "/rules/ice", `there is an "ice" section but rules.mechanics does not turn it on`);
  if (!hasTray) c.error("MECHANICS_NEED_TRAY", "/rules", "a level with mechanics needs a static tray: the generator does not know them yet");
  if (rules.mystery && mysteryOn && picture) checkMysteryRules(c, rules.mystery, picture, edges);
  if (rules.ice && iceOn && picture) checkIceRules(c, rules.ice, picture, edges);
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
  const tray = has(root, "tray") ? checkTray(c, root.tray) : undefined;
  const generation = has(root, "generation") ? checkGeneration(c, root.generation) : { ok: false };
  if (has(root, "difficultyMetadata")) checkDifficulty(c, root.difficultyMetadata);
  const rules = v2 && has(root, "rules") ? checkRules(c, root.rules) : undefined;

  const playable = picture ? checkPictureRules(c, picture) : false; // S1
  if (tray) checkTrayRules(c, tray, palette, playable ? picture : undefined); // S2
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
  if (rules) checkMechanicRules(c, rules, playable ? picture : undefined, edges, has(root, "tray")); // S6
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
