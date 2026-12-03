import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import tsParser from "@typescript-eslint/parser";
import { Linter } from "eslint";
import { afterAll, beforeEach, describe, expect, it } from "vitest";
import plugin, { recommendedRules } from "../src/index.js";
import {
  clearSharedConfigCache,
  findSharedConfig,
  sharedRuleConfig,
  validateSharedConfig,
} from "../src/utils/shared-config.js";

const root = mkdtempSync(join(tmpdir(), "solid-shared-config-"));
afterAll(() => rmSync(root, { recursive: true, force: true }));
beforeEach(() => clearSharedConfigCache());

function project(name: string, config: unknown): string {
  const dir = join(root, name);
  mkdirSync(join(dir, "src", "application"), { recursive: true });
  writeFileSync(
    join(dir, "solid.config.json"),
    typeof config === "string" ? config : JSON.stringify(config),
  );
  return dir;
}

function lint(dir: string, code: string, file = "src/application/x.ts"): string[] {
  const linter = new Linter({ cwd: dir });
  return linter
    .verify(
      code,
      [
        { files: ["**/*.ts"], languageOptions: { parser: tsParser } },
        {
          files: ["**/*.ts"],
          plugins: { "solid-principles": plugin },
          rules: recommendedRules(dir),
        },
      ] as Linter.Config[],
      { filename: join(dir, file) },
    )
    .map((message) => `${message.ruleId} ${message.severity}`);
}

const FAT = "interface IFat { a(): void; b(): void; c(): void }";

describe("solid.config.json", () => {
  it("sets thresholds and severities for the recommended config", () => {
    const dir = project("thresholds", {
      rules: { "max-interface-members": { severity: "error", max_members: 2 } },
    });
    expect(lint(dir, FAT)).toEqual(["solid-principles/max-interface-members 2"]);
    expect(recommendedRules(dir)["solid-principles/max-interface-members"]).toBe("error");
  });

  it("turns rules off", () => {
    const dir = project("off", { rules: { "max-interface-members": "off" } });
    expect(
      lint(
        dir,
        FAT.replace(
          "c(): void",
          "c(): void; d(): void; e(): void; f(): void; g(): void; h(): void",
        ),
      ),
    ).toEqual([]);
  });

  it("renames layers", () => {
    const dir = project("layers", { layers: { infrastructure: "adapters" } });
    expect(lint(dir, 'import { Db } from "../adapters/db.js";')).toEqual([
      "solid-principles/depend-on-abstractions 2",
    ]);
  });

  it("is found from nested folders and cached", () => {
    const dir = project("nested", {});
    mkdirSync(join(dir, "src", "a", "b"), { recursive: true });
    expect(findSharedConfig(join(dir, "src", "a", "b"))?.path).toBe(join(dir, "solid.config.json"));
    expect(findSharedConfig(join(dir, "src", "a"))?.path).toBe(join(dir, "solid.config.json"));
  });

  it("is optional", () => {
    expect(findSharedConfig("/")).toBeUndefined();
    expect(sharedRuleConfig(undefined, "class-size")).toEqual({ severity: undefined, options: {} });
  });

  it("reports what it cannot use", () => {
    const bad =
      (config: unknown): (() => void) =>
      () =>
        validateSharedConfig(config, "solid.config.json");
    expect(bad([])).toThrow("must hold a JSON object");
    expect(bad({ thresholds: {} })).toThrow('unknown key "thresholds"');
    expect(bad({ layers: [] })).toThrow('"layers" must map');
    expect(bad({ layers: { domain: 1 } })).toThrow("layers.domain must be a folder name or false");
    expect(bad({ rules: 1 })).toThrow('"rules" must map');
    expect(bad({ rules: { a: "loud" } })).toThrow('rules.a must be "off", "warn" or "error"');
    expect(bad({ rules: { a: [] } })).toThrow("rules.a must be a severity or an object");
    expect(bad({ rules: { a: { severity: "x" } } })).toThrow("rules.a.severity must be");
    expect(validateSharedConfig({ layers: { presentation: false } }, "x")).toEqual({
      layers: { presentation: false },
    });
    const dir = project("broken", "{ not json");
    expect(() => findSharedConfig(dir)).toThrow("is not valid JSON");
  });
});
