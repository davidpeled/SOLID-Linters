import { readdirSync, readFileSync } from "node:fs";
import type { JSONSchema4ObjectSchema } from "@typescript-eslint/utils/json-schema";
import { describe, expect, it } from "vitest";
import plugin, { rules } from "../src/index.js";
import { DEFAULT_LAYERS } from "../src/utils/layers.js";
import { camelCase, catalog, typescriptDefault } from "./catalog.js";

const ruleNames = Object.keys(rules);
const docsDir = new URL("../../../docs/eslint-plugin/rules/", import.meta.url);
const testsDir = new URL("./rules/", import.meta.url);
const readme = readFileSync(new URL("../README.md", import.meta.url), "utf8");

describe("plugin", () => {
  it("exposes name and version metadata", () => {
    expect(plugin.meta.name).toBe("eslint-plugin-solid-principles");
    expect(plugin.meta.version).toEqual(expect.any(String));
  });

  it("exposes a recommended flat config that registers the plugin", () => {
    expect(plugin.configs.recommended.plugins).toEqual({ "solid-principles": plugin });
  });

  it("enables every rule in the recommended config at its catalog severity", () => {
    expect(plugin.configs.recommended.rules).toEqual(
      Object.fromEntries(
        catalog.rules.map((rule) => [`solid-principles/${rule.name}`, rule.severity]),
      ),
    );
  });
});

describe("catalog", () => {
  it("has the same rules, in the same order", () => {
    expect(ruleNames).toEqual(catalog.rules.map((rule) => rule.name));
  });

  it("uses the catalog's layer folders", () => {
    expect(DEFAULT_LAYERS).toEqual(catalog.settings.layers);
  });

  it.each(catalog.rules)(
    "$code $name has the catalog's code, principle, severity and defaults",
    (entry) => {
      const rule = rules[entry.name]!;
      expect(rule.meta.docs).toMatchObject({
        code: entry.code,
        principle: entry.principle,
        severity: entry.severity,
      });
      const expected = Object.fromEntries(
        Object.entries(entry.options).map(([key, value]) => [
          camelCase(key),
          typescriptDefault(value),
        ]),
      );
      expect(rule.defaultOptions?.[0] ?? {}).toEqual(expected);
      const schema = rule.meta.schema as JSONSchema4ObjectSchema[];
      const properties = schema[0]?.properties ?? {};
      expect(Object.keys(properties).sort()).toEqual(Object.keys(expected).sort());
    },
  );
});

describe("every rule", () => {
  const docs = readdirSync(docsDir).filter((f) => f.endsWith(".md"));
  const tests = readdirSync(testsDir).filter((f) => f.endsWith(".test.ts"));

  it.each(ruleNames)("%s has docs, a test, a README row and meta", (name) => {
    expect(docs).toContain(`${name}.md`);
    expect(tests).toContain(`${name}.test.ts`);
    const rule = rules[name]!;
    expect(rule.meta.docs?.description).toBeTruthy();
    const doc = readFileSync(new URL(`${name}.md`, docsDir), "utf8");
    expect(doc.split("\n")[0]).toBe(`# solid-principles/${name}`);
    expect(readme).toMatch(
      new RegExp(
        `^\\| ${rule.meta.docs!.code} \\| ${rule.meta.docs!.principle}\\s+\\| \\[${name}\\]`,
        "m",
      ),
    );
  });
});
