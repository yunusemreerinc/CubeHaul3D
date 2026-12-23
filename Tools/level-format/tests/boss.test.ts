/** Boss files (Task 50, docs/BOSS.md) against the shared fixtures in LevelFormat/boss-fixtures, as the C# BossFixtureTests. */
import Ajv2020 from "ajv/dist/2020";
import { readdirSync, readFileSync } from "node:fs";
import { join } from "node:path";
import { describe, expect, it } from "vitest";
import { formatBoss, readBoss, type BossIssue } from "../src/boss";

const DIR = join(__dirname, "../../../LevelFormat");
const read = (...p: string[]) => readFileSync(join(DIR, ...p), "utf8");
const files = (dir: string) => readdirSync(join(DIR, dir)).filter((f) => f.endsWith(".json") && f !== "expected.json").sort();
const keys = (xs: Pick<BossIssue, "code" | "path">[]) => xs.map((i) => `${i.code} ${i.path}`).sort();
const invalid: Record<string, { errors: BossIssue[]; schemaRejects: boolean | null }> = JSON.parse(read("boss-fixtures/invalid/expected.json"));
const valid: Record<string, { warnings: BossIssue[] }> = JSON.parse(read("boss-fixtures/valid/expected.json"));

const ajv = new Ajv2020({ allErrors: true, strict: true, strictRequired: false });
for (const v of [1, 2]) ajv.addSchema(JSON.parse(read(`level-definition.v${v}.schema.json`)));
const schema = ajv.compile(JSON.parse(read("boss-level.v1.schema.json")));

describe("boss fixtures", () => {
  it("every file has an expected result, and every expected result a file", () => {
    expect(files("boss-fixtures/invalid")).toEqual(Object.keys(invalid).sort());
    expect(files("boss-fixtures/valid")).toEqual(Object.keys(valid).sort());
  });

  it.each(files("boss-fixtures/invalid"))("invalid/%s", (file) => {
    const text = read("boss-fixtures/invalid", file);
    const result = readBoss(text);
    expect(result.ok).toBe(false);
    expect(result.boss).toBeUndefined();
    expect(keys(result.errors)).toEqual(keys(invalid[file].errors));
    if (invalid[file].schemaRejects !== null) expect(!schema(JSON.parse(text))).toBe(invalid[file].schemaRejects);
  });

  it.each(files("boss-fixtures/valid"))("valid/%s", (file) => {
    const text = read("boss-fixtures/valid", file);
    const result = readBoss(text);
    expect(result.errors).toEqual([]);
    expect(keys(result.warnings)).toEqual(keys(valid[file].warnings));
    expect(schema(JSON.parse(text))).toBe(true);
  });
});

describe("the development catalog", () => {
  it.each(files("bosses"))("%s is valid and in canonical form", (file) => {
    const text = read("bosses", file);
    const result = readBoss(text);
    expect(result.errors).toEqual([]);
    expect(result.warnings).toEqual([]);
    expect(schema(JSON.parse(text))).toBe(true);
    expect(formatBoss(result.boss!)).toBe(text);
  });
});
