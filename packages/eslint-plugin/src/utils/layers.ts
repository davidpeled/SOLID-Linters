import type { TSESLint } from "@typescript-eslint/utils";
import { dirname, isAbsolute, relative, resolve } from "node:path";
import { getSolidSettings, type SolidSettings } from "./settings.js";
import { findSharedConfig, type SharedConfig } from "./shared-config.js";

/** Default layer folders (catalog/rules.json `settings.layers`). Overridable per layer. */
export const DEFAULT_LAYERS: Readonly<Record<string, string>> = {
  domain: "domain",
  application: "application",
  infrastructure: "infrastructure",
  presentation: "presentation",
};

/** Lower-case and drop `-`, `_` and `.` so `useCases`, `use-cases` and `use_cases` compare equal. */
export const normalize = (value: string): string => value.toLowerCase().replace(/[-_.]/g, "");

const TEST_FILE = /\.(spec|test)\.[cm]?[jt]sx?$/;
const TEST_FOLDERS = new Set(["__tests__", "__mocks__", "tests", "test"]);

/** Test files (`*.test.ts`, `*.spec.ts`) and anything under a test folder. No rule checks them. */
export function isTestFile(path: string): boolean {
  const segments = path.replace(/\\/g, "/").split("/");
  return TEST_FILE.test(segments.at(-1) ?? "") || segments.some((s) => TEST_FOLDERS.has(s));
}

export interface ResolvedLayers {
  /** Normalized folder -> layer name. */
  byFolder: Map<string, string>;
  /** Alias prefix -> absolute target folder. */
  aliases: [string, string][];
  cwd: string;
  /** File path -> layer name (or null), so the rules share one classification per file. */
  fileCache: Map<string, string | null>;
}

const cache = new WeakMap<object, Map<string, ResolvedLayers>>();
const NO_SETTINGS: SolidSettings = {};

export function resolveLayers(
  settings: SolidSettings,
  shared: SharedConfig | undefined,
  cwd: string,
): ResolvedLayers {
  const key = `${cwd}\0${JSON.stringify(shared?.layers ?? {})}`;
  let perSettings = cache.get(settings);
  if (!perSettings) cache.set(settings, (perSettings = new Map<string, ResolvedLayers>()));
  const cached = perSettings.get(key);
  if (cached) return cached;

  const merged: Record<string, string | false> = {
    ...DEFAULT_LAYERS,
    ...(shared?.layers ?? {}),
    ...(settings.layers ?? {}),
  };
  const byFolder = new Map<string, string>();
  for (const [name, folder] of Object.entries(merged))
    if (folder !== false) byFolder.set(normalize(folder), name);
  const aliases = Object.entries(settings.aliases ?? {}).map(
    ([prefix, target]) => [prefix, resolve(cwd, target)] as [string, string],
  );
  const resolved: ResolvedLayers = { byFolder, aliases, cwd, fileCache: new Map() };
  perSettings.set(key, resolved);
  return resolved;
}

/** The innermost folder of `path` (relative to the working directory) that names a layer. */
export function layerOfPath(path: string, layers: ResolvedLayers): string | undefined {
  const rel = relative(layers.cwd, path);
  const inside = rel !== "" && !rel.startsWith("..") && !isAbsolute(rel);
  const segments = (inside ? rel : path).replace(/\\/g, "/").split("/").filter(Boolean);
  if (segments.some((segment) => TEST_FOLDERS.has(segment))) return undefined;
  for (let index = segments.length - 1; index >= 0; index--) {
    const layer = layers.byFolder.get(normalize(segments[index]!));
    if (layer) return layer;
  }
  return undefined;
}

/** The layer an import specifier points into, or undefined for packages and files outside every layer. */
export function layerOfImport(
  specifier: string,
  fromFile: string,
  layers: ResolvedLayers,
): string | undefined {
  if (specifier.startsWith(".")) return layerOfPath(resolve(dirname(fromFile), specifier), layers);
  for (const [prefix, target] of layers.aliases)
    if (specifier.startsWith(prefix))
      return layerOfPath(resolve(target, specifier.slice(prefix.length)), layers);
  return undefined;
}

/** The layers and the current file's layer. Test files are outside every layer. */
export function getContextLayers(
  context: Readonly<TSESLint.RuleContext<string, readonly unknown[]>>,
): {
  layers: ResolvedLayers;
  layer: string | undefined;
} {
  const settings = getSolidSettings(context);
  const shared = settings.ignoreSharedConfig
    ? undefined
    : findSharedConfig(dirname(context.physicalFilename))?.config;
  const layers = resolveLayers(
    Object.keys(settings).length ? settings : NO_SETTINGS,
    shared,
    context.cwd,
  );
  const { filename } = context;
  if (!layers.fileCache.has(filename)) {
    const name = filename.replace(/\\/g, "/").split("/").pop() ?? "";
    layers.fileCache.set(
      filename,
      TEST_FILE.test(name) ? null : (layerOfPath(dirname(filename), layers) ?? null),
    );
  }
  return { layers, layer: layers.fileCache.get(filename) ?? undefined };
}
