/**
 * Reader, validator and writer for boss files (Task 50, docs/BOSS.md), schema version 1: a theme's final puzzle of two or
 * three stages, each a whole LevelDefinition. The C# twin is Assets/_CubeHaul/Levels/Scripts/Boss/BossValidator.cs: the
 * same codes at the same JSON Pointer paths, checked by the shared fixtures in LevelFormat/boss-fixtures.
 */
import { formatLevelDefinition } from "./format";
import type { LevelDefinition } from "./levelDefinition";
import { LIMITS, validateLevelDefinition, type Issue, type IssueCode } from "./validate";

export const BOSS_SCHEMA_VERSION = 1;
export const BOSS_STAGES = [2, 3] as const;
export const BOSS_GOAL_LENGTH = 80;

export interface BossStage {
  /** What the player is told to do in this stage. */
  goal: string;
  level: LevelDefinition;
}

export interface BossLevelDefinition {
  $schema?: string;
  schemaVersion: typeof BOSS_SCHEMA_VERSION;
  bossId: string;
  themeId: string;
  name: string;
  stages: BossStage[];
}

export type BossIssueCode = IssueCode | "BOSS_STAGE_ID" | "BOSS_STAGE_THEME" | "BOSS_STAGE_NEEDS_TRAY" | "BOSS_STAGE_MECHANIC";
export type BossIssue = Omit<Issue, "code"> & { code: BossIssueCode };

export interface BossReadResult {
  ok: boolean;
  /** Set only when there are no errors. */
  boss?: BossLevelDefinition;
  errors: BossIssue[];
  warnings: BossIssue[];
}

const ID = /^[a-z0-9][a-z0-9_-]{0,63}$/;
const ROOT_KEYS = ["$schema", "schemaVersion", "bossId", "themeId", "name", "stages"];
const ROOT_REQUIRED = ["bossId", "themeId", "name", "stages"];
const STAGE_KEYS = ["goal", "level"];

type Obj = Record<string, unknown>;
const isObject = (v: unknown): v is Obj => typeof v === "object" && v !== null && !Array.isArray(v);
const has = (o: Obj, k: string) => Object.prototype.hasOwnProperty.call(o, k);
const typeName = (v: unknown) => (v === null ? "null" : Array.isArray(v) ? "array" : typeof v);
const token = (k: string) => k.replace(/~/g, "~0").replace(/\//g, "~1");

export function validateBoss(root: unknown): BossReadResult {
  const errors: BossIssue[] = [];
  const warnings: BossIssue[] = [];
  const error = (code: BossIssueCode, path: string, message: string) => void errors.push({ code, path, message });
  const done = (): BossReadResult =>
    errors.length === 0 ? { ok: true, boss: root as BossLevelDefinition, errors, warnings } : { ok: false, errors, warnings };
  const object = (v: unknown, path: string, allowed: string[], required: string[]): v is Obj => {
    if (!isObject(v)) {
      error("WRONG_TYPE", path, `expected an object, got ${typeName(v)}`);
      return false;
    }
    for (const k of Object.keys(v)) if (!allowed.includes(k)) error("UNKNOWN_FIELD", `${path}/${token(k)}`, `unknown field "${k}"`);
    for (const k of required) if (!has(v, k)) error("MISSING_FIELD", `${path}/${k}`, `missing required field "${k}"`);
    return true;
  };
  const string = (v: unknown, path: string): string | undefined => {
    if (typeof v === "string") return v;
    error("WRONG_TYPE", path, `expected a string, got ${typeName(v)}`);
    return undefined;
  };
  const text = (v: unknown, path: string, max: number) => {
    const s = string(v, path);
    if (s !== undefined && (s.trim().length === 0 || s.length > max)) error("INVALID_VALUE", path, `must be 1..${max} characters and not blank`);
  };

  if (!isObject(root)) {
    error("WRONG_TYPE", "", `expected an object, got ${typeName(root)}`);
    return done();
  }
  if (!has(root, "schemaVersion")) {
    error("MISSING_FIELD", "/schemaVersion", 'missing required field "schemaVersion"');
    return done();
  }
  const version = root.schemaVersion;
  if (typeof version !== "number" || !Number.isInteger(version)) {
    error("WRONG_TYPE", "/schemaVersion", `expected an integer, got ${typeName(version)}`);
    return done();
  }
  if (version !== BOSS_SCHEMA_VERSION) {
    error("UNSUPPORTED_SCHEMA_VERSION", "/schemaVersion", `boss schema version ${version} is not supported (this reader knows ${BOSS_SCHEMA_VERSION})`);
    return done();
  }

  object(root, "", ROOT_KEYS, ROOT_REQUIRED);
  if (has(root, "$schema")) string(root.$schema, "/$schema");
  for (const k of ["bossId", "themeId"]) {
    if (!has(root, k)) continue;
    const s = string(root[k], `/${k}`);
    if (s !== undefined && !ID.test(s)) error("INVALID_VALUE", `/${k}`, `"${s}" must match ${ID.source}`);
  }
  if (has(root, "name")) text(root.name, "/name", LIMITS.nameLength);
  if (!has(root, "stages")) return done();
  if (!Array.isArray(root.stages)) {
    error("WRONG_TYPE", "/stages", `expected an array, got ${typeName(root.stages)}`);
    return done();
  }
  const stages = root.stages as unknown[];
  if (stages.length < BOSS_STAGES[0] || stages.length > BOSS_STAGES[1])
    error("OUT_OF_RANGE", "/stages", `has ${stages.length} items, expected ${BOSS_STAGES[0]}..${BOSS_STAGES[1]}`);

  // The boss's own id counts as used: its progress is kept under it, so no stage may share it.
  const used = new Set<string>(typeof root.bossId === "string" ? [root.bossId] : []);
  stages.forEach((s, k) => {
    const at = `/stages/${k}`;
    if (!object(s, at, STAGE_KEYS, STAGE_KEYS)) return;
    if (has(s, "goal")) text(s.goal, `${at}/goal`, BOSS_GOAL_LENGTH);
    if (!has(s, "level")) return;
    const read = validateLevelDefinition(s.level);
    for (const e of read.errors) errors.push({ ...e, path: `${at}/level${e.path}` });
    for (const w of read.warnings) warnings.push({ ...w, path: `${at}/level${w.path}` });
    // The rules between the stage and the boss need a level that is right by itself.
    if (!read.level) return;
    const level = read.level;
    if (used.has(level.levelId)) error("BOSS_STAGE_ID", `${at}/level/levelId`, `"${level.levelId}" is the boss's id or another stage's: each needs its own`);
    used.add(level.levelId);
    if (typeof root.themeId === "string" && level.themeId !== root.themeId)
      error("BOSS_STAGE_THEME", `${at}/level/themeId`, `"${level.themeId}" is not the boss's theme "${root.themeId}"`);
    if (!level.tray) error("BOSS_STAGE_NEEDS_TRAY", `${at}/level/tray`, "a stage is played as checked: it needs its static tray (bake it first)");
    if ((level.rules?.mechanics as readonly string[] | undefined)?.includes("challenge"))
      error("BOSS_STAGE_MECHANIC", `${at}/level/rules/mechanics`, "a challenge's tactic budget is not supported in a boss stage");
  });
  return done();
}

/** Parses and validates a boss file (UTF-8, an optional BOM is ignored). */
export function readBoss(text: string): BossReadResult {
  let root: unknown;
  try {
    root = JSON.parse(text.charCodeAt(0) === 0xfeff ? text.slice(1) : text);
  } catch (e) {
    return { ok: false, errors: [{ code: "JSON_SYNTAX", path: "", message: (e as Error).message }], warnings: [] };
  }
  return validateBoss(root);
}

/** Canonical text, as the C# writer (BossWriter.ToJson): each stage's level in its own canonical layout, indented. */
export function formatBoss(boss: BossLevelDefinition): string {
  const lines = ["{"];
  if (boss.$schema !== undefined) lines.push(`  "$schema": ${JSON.stringify(boss.$schema)},`);
  lines.push(`  "schemaVersion": ${boss.schemaVersion},`);
  for (const k of ["bossId", "themeId", "name"] as const) lines.push(`  "${k}": ${JSON.stringify(boss[k])},`);
  lines.push(`  "stages": [`);
  boss.stages.forEach((s, k) => {
    const level = formatLevelDefinition(s.level).trimEnd().replace(/\n/g, "\n      ");
    lines.push("    {", `      "goal": ${JSON.stringify(s.goal)},`, `      "level": ${level}`, `    }${k < boss.stages.length - 1 ? "," : ""}`);
  });
  lines.push("  ]", "}");
  return lines.join("\n") + "\n";
}
