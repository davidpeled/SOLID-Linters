import { readFileSync } from "node:fs";

export interface CatalogRule {
  code: string;
  name: string;
  principle: string;
  severity: "warn" | "error";
  description: string;
  options: Record<string, unknown>;
}

export interface Catalog {
  prefix: string;
  rules: CatalogRule[];
  settings: { layers: Record<string, string> };
}

/** catalog/rules.json, the source of truth every plugin is checked against. */
export const catalog = JSON.parse(
  readFileSync(new URL("../../../catalog/rules.json", import.meta.url), "utf8"),
) as Catalog;

export const camelCase = (key: string): string =>
  key.replace(/_([a-z])/g, (_, letter: string) => letter.toUpperCase());

/** A catalog option's default for this plugin: per-language defaults pick the TypeScript one. */
export const typescriptDefault = (value: unknown): unknown =>
  typeof value === "object" && value !== null && !Array.isArray(value) && "typescript" in value
    ? value.typescript
    : value;
