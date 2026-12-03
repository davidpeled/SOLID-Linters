import { readFileSync, statSync } from "node:fs";
import { dirname, join, parse, resolve } from "node:path";

/** The file every SOLID plugin reads (see catalog/config.schema.json). */
export const SHARED_CONFIG_FILE = "solid.config.json";

export type Severity = "off" | "warn" | "error";

export interface SharedRuleConfig {
  severity?: Severity;
  [option: string]: unknown;
}

/** `solid.config.json`: thresholds, severities and layer folders shared by the ESLint, Python and C# plugins. */
export interface SharedConfig {
  layers?: Record<string, string | false>;
  rules?: Record<string, Severity | SharedRuleConfig>;
}

export interface LoadedSharedConfig {
  path: string;
  config: SharedConfig;
}

const SEVERITIES = new Set<string>(["off", "warn", "error"]);
const TOP_LEVEL_KEYS = new Set(["$schema", "layers", "rules"]);

/** Directory -> nearest config at or above it, so each folder is looked up once per process. */
const byDirectory = new Map<string, LoadedSharedConfig | null>();

function isFile(path: string): boolean {
  try {
    return statSync(path).isFile();
  } catch {
    return false;
  }
}

/** Throws a readable error for a config the plugins cannot use. */
export function validateSharedConfig(raw: unknown, path: string): SharedConfig {
  const fail = (message: string): never => {
    throw new Error(`${path}: ${message}`);
  };
  if (typeof raw !== "object" || raw === null || Array.isArray(raw))
    fail("must hold a JSON object");
  const config = raw as Record<string, unknown>;
  for (const key of Object.keys(config))
    if (!TOP_LEVEL_KEYS.has(key)) fail(`unknown key "${key}". Allowed: layers, rules`);

  const { layers, rules } = config;
  if (layers !== undefined) {
    if (typeof layers !== "object" || layers === null || Array.isArray(layers))
      fail('"layers" must map a layer name to a folder name or false');
    for (const [name, folder] of Object.entries(layers as object))
      if (folder !== false && (typeof folder !== "string" || folder === ""))
        fail(`layers.${name} must be a folder name or false`);
  }
  if (rules !== undefined) {
    if (typeof rules !== "object" || rules === null || Array.isArray(rules))
      fail('"rules" must map a rule name to a severity or an object');
    for (const [name, value] of Object.entries(rules as object)) {
      if (typeof value === "string") {
        if (!SEVERITIES.has(value)) fail(`rules.${name} must be "off", "warn" or "error"`);
      } else if (typeof value !== "object" || value === null || Array.isArray(value)) {
        fail(`rules.${name} must be a severity or an object`);
      } else {
        const severity = (value as SharedRuleConfig).severity;
        if (severity !== undefined && !SEVERITIES.has(severity))
          fail(`rules.${name}.severity must be "off", "warn" or "error"`);
      }
    }
  }
  return config;
}

function load(path: string): LoadedSharedConfig {
  let raw: unknown;
  try {
    raw = JSON.parse(readFileSync(path, "utf8"));
  } catch (error) {
    throw new Error(`${path} is not valid JSON: ${(error as Error).message}`, { cause: error });
  }
  return { path, config: validateSharedConfig(raw, path) };
}

/** The nearest `solid.config.json` at or above `directory`, or undefined. */
export function findSharedConfig(directory: string): LoadedSharedConfig | undefined {
  const visited: string[] = [];
  let current = resolve(directory);
  let found: LoadedSharedConfig | null = null;
  for (;;) {
    const cached = byDirectory.get(current);
    if (cached !== undefined) {
      found = cached;
      break;
    }
    visited.push(current);
    const candidate = join(current, SHARED_CONFIG_FILE);
    if (isFile(candidate)) {
      found = load(candidate);
      break;
    }
    if (current === parse(current).root) break;
    current = dirname(current);
  }
  for (const folder of visited) byDirectory.set(folder, found);
  return found ?? undefined;
}

/** The severity and options a shared config gives a rule (options in snake_case, as written). */
export function sharedRuleConfig(
  config: SharedConfig | undefined,
  rule: string,
): { severity: Severity | undefined; options: Record<string, unknown> } {
  const entry = config?.rules?.[rule];
  if (entry === undefined) return { severity: undefined, options: {} };
  if (typeof entry === "string") return { severity: entry, options: {} };
  const { severity, ...options } = entry;
  return { severity, options };
}

/** Forget cached lookups (tests, long-running editors). */
export function clearSharedConfigCache(): void {
  byDirectory.clear();
}
