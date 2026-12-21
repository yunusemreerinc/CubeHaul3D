/**
 * Writes a LevelDefinition as canonical, diff-friendly JSON: two-space indents, keys in schema order,
 * the picture one row of cells per line, and one crate per line. The output is plain JSON, so any
 * reader (JSON.parse, the C# reader) sees the same values; the layout only helps people and diffs.
 */
import { CHALLENGE_ACTIONS, isMultiColor, type BlockDefinition, type LevelDefinition } from "./levelDefinition";

const ROOT_ORDER = ["$schema", "schemaVersion", "levelId", "themeId", "name", "picture", "edges", "slotCount", "rules", "tray", "generation", "difficultyMetadata", "extensions"];
const RULES_ORDER = ["mechanics", "mystery", "ice", "keys", "stacked", "roads", "bigTrucks", "challenge"];
const GENERATION_ORDER = ["seed", "shuffle", "targetWinRate", "columns", "bigChance", "minBlock", "maxBlock", "candidates"];
const DIFFICULTY_ORDER = ["winRate", "label", "randomGames", "greedy"];

const inline = (v: unknown) => JSON.stringify(v).replace(/,/g, ", ").replace(/:/g, ": ");
const ordered = (o: Record<string, unknown>, order: string[]) =>
  [...order.filter((k) => k in o), ...Object.keys(o).filter((k) => !order.includes(k))];

/** A crate on one line; a multi-color one (Task 45) with its colors in order. */
function crateLine(k: BlockDefinition): string {
  if (!isMultiColor(k)) return `{ "id": ${k.id}, "color": ${k.color}, "count": ${k.count} }`;
  return `{ "id": ${k.id}, "colors": [${k.colors.map((q) => `{ "color": ${q.color}, "count": ${q.count} }`).join(", ")}] }`;
}

export function formatLevelDefinition(level: LevelDefinition): string {
  const root = level as unknown as Record<string, unknown>;
  const lines: string[] = [];
  const keys = ordered(root, ROOT_ORDER).filter((k) => root[k] !== undefined);
  keys.forEach((key, i) => {
    const comma = i < keys.length - 1 ? "," : "";
    const v = root[key];
    if (key === "picture") {
      const p = level.picture;
      const rows: string[] = [];
      for (let y = 0; y < p.height; y++) rows.push(`      ${p.cells.slice(y * p.width, (y + 1) * p.width).map((c) => String(c).padStart(2)).join(",")}`);
      lines.push(`  "picture": {`);
      lines.push(`    "width": ${p.width},`);
      lines.push(`    "height": ${p.height},`);
      lines.push(`    "palette": ${inline(p.palette)},`);
      lines.push(`    "cells": [`);
      lines.push(rows.join(",\n"));
      lines.push(`    ]`);
      lines.push(`  }${comma}`);
    } else if (key === "tray" && level.tray) {
      const cols = level.tray.columns;
      lines.push(`  "tray": {`);
      lines.push(`    "columns": [`);
      cols.forEach((col, c) => {
        const cc = c < cols.length - 1 ? "," : "";
        if (col.length === 0) {
          lines.push(`      []${cc}`);
          return;
        }
        lines.push(`      [`);
        col.forEach((k, j) => lines.push(`        ${crateLine(k)}${j < col.length - 1 ? "," : ""}`));
        lines.push(`      ]${cc}`);
      });
      lines.push(`    ]`);
      lines.push(`  }${comma}`);
    } else if (key === "rules" && typeof v === "object" && v) {
      // Schema version 2: the mechanics on one line, then each mechanic's section; cubes one per line, like crates.
      const r = v as Record<string, unknown>;
      const ks = ordered(r, RULES_ORDER).filter((k) => r[k] !== undefined);
      lines.push(`  "rules": {`);
      ks.forEach((k, j) => {
        const mc = j < ks.length - 1 ? "," : "";
        const list = k === "roads" ? "openings" : "cubes";
        const section = r[k] as Record<string, unknown>;
        if ((k === "mystery" || k === "ice" || k === "stacked" || k === "roads") && section && Array.isArray(section[list])) {
          const cubes = section[list] as Record<string, unknown>[];
          lines.push(`    ${JSON.stringify(k)}: {`);
          if (cubes.length === 0) lines.push(`      ${JSON.stringify(list)}: []`);
          else {
            lines.push(`      ${JSON.stringify(list)}: [`);
            // cell first, then its rule, whatever order the object came in (the C# writer builds them in this order).
            const cube = (m: Record<string, unknown>) => Object.fromEntries(ordered(m, ["cell", "reveal", "layers", "color", "side", "collect", "key"]).map((x) => [x, m[x]]));
            cubes.forEach((m, i) => lines.push(`        ${inline(cube(m)).replace(/\{/g, "{ ").replace(/\}/g, " }")}${i < cubes.length - 1 ? "," : ""}`));
            lines.push(`      ]`);
          }
          lines.push(`    }${mc}`);
        } else if (k === "keys" && section && typeof section === "object" && Object.keys(section).length > 0 && Object.values(section).every(Array.isArray)) {
          // Task 44: "cubes" and "locks", each entry on its own line, cell first.
          const lists = section as Record<string, Record<string, unknown>[]>;
          const names = ordered(lists, ["cubes", "locks"]);
          const entry = (m: Record<string, unknown>) => Object.fromEntries(ordered(m, ["cell", "key"]).map((x) => [x, m[x]]));
          lines.push(`    ${JSON.stringify(k)}: {`);
          names.forEach((name, j) => {
            const items = lists[name];
            const lc = j < names.length - 1 ? "," : "";
            if (items.length === 0) {
              lines.push(`      ${JSON.stringify(name)}: []${lc}`);
              return;
            }
            lines.push(`      ${JSON.stringify(name)}: [`);
            items.forEach((m, i) => lines.push(`        ${inline(entry(m)).replace(/\{/g, "{ ").replace(/\}/g, " }")}${i < items.length - 1 ? "," : ""}`));
            lines.push(`      ]${lc}`);
          });
          lines.push(`    }${mc}`);
        } else if (k === "bigTrucks" && section && typeof section === "object" && !Array.isArray(section)) {
          // Task 48: one line, as the C# writer.
          lines.push(`    ${JSON.stringify(k)}: ${inline(section).replace(/\{/g, "{ ").replace(/\}/g, " }")}${mc}`);
        } else if (k === "challenge" && section && typeof section === "object" && !Array.isArray(section)) {
          // Task 49: one line, "budget" then "actions" in CHALLENGE_ACTIONS' order (an empty object stays "{}").
          const ch = section as Record<string, unknown>;
          const acts = (ch.actions ?? {}) as Record<string, unknown>;
          const actions: Record<string, unknown> = {};
          for (const a of CHALLENGE_ACTIONS) if (acts[a] !== undefined) actions[a] = acts[a];
          for (const a of Object.keys(acts)) if (!(CHALLENGE_ACTIONS as readonly string[]).includes(a)) actions[a] = acts[a];
          const line = inline({ budget: ch.budget, actions }).replace(/\{/g, "{ ").replace(/\}/g, " }").replace(/\{ {2}\}/g, "{}");
          lines.push(`    ${JSON.stringify(k)}: ${line}${mc}`);
        } else lines.push(`    ${JSON.stringify(k)}: ${inline(r[k])}${mc}`);
      });
      lines.push(`  }${comma}`);
    } else if ((key === "generation" || key === "difficultyMetadata") && typeof v === "object" && v) {
      const o = v as Record<string, unknown>;
      const ks = ordered(o, key === "generation" ? GENERATION_ORDER : DIFFICULTY_ORDER).filter((k) => o[k] !== undefined);
      lines.push(`  "${key}": {`);
      ks.forEach((k, j) => lines.push(`    ${JSON.stringify(k)}: ${inline(o[k])}${j < ks.length - 1 ? "," : ""}`));
      lines.push(`  }${comma}`);
    } else {
      lines.push(`  ${JSON.stringify(key)}: ${key === "extensions" ? JSON.stringify(v, null, 2).replace(/\n/g, "\n  ") : JSON.stringify(v)}${comma}`);
    }
  });
  return `{\n${lines.join("\n")}\n}\n`;
}
