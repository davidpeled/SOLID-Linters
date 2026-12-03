import { ESLintUtils, type TSESLint } from "@typescript-eslint/utils";
import { dirname, relative } from "node:path";
import { isTestFile } from "./layers.js";
import { getSolidSettings } from "./settings.js";
import { findSharedConfig, sharedRuleConfig } from "./shared-config.js";

const DOCS_BASE_URL =
  "https://github.com/davidpeled/solid-principles-linters/blob/main/docs/eslint-plugin/rules";

export type Principle = "SRP" | "OCP" | "LSP" | "ISP" | "DIP";

export interface SolidRuleDocs {
  /** The stable code shared with the Python and C# plugins (`SOL001`). */
  code: string;
  /** The SOLID principle the rule protects. */
  principle: Principle;
  /** Severity in the `recommended` config, from catalog/rules.json. */
  severity: "warn" | "error";
  /** Whether the rule is enabled in the `recommended` config. */
  recommended?: boolean;
  /** Whether the rule needs type information (parserOptions.projectService). */
  requiresTypeChecking?: boolean;
}

/**
 * Factory for every rule in this plugin. Gives rules typed options,
 * typed message ids and a docs URL derived from the rule name.
 */
export const createRule = ESLintUtils.RuleCreator<SolidRuleDocs>(
  (name) => `${DOCS_BASE_URL}/${name}.md`,
);

const camelCase = (key: string): string =>
  key.replace(/_([a-z])/g, (_, letter: string) => letter.toUpperCase());

type AnyContext = Readonly<TSESLint.RuleContext<string, readonly unknown[]>>;

/**
 * A rule's effective options: the catalog defaults, overridden by `solid.config.json`, overridden by the
 * options given in the ESLint config. Returns undefined when `solid.config.json` turns the rule off, and
 * for test files, which no rule checks.
 */
export function resolveOptions<T extends object>(
  context: AnyContext,
  rule: string,
  defaults: T,
): T | undefined {
  if (isTestFile(relative(context.cwd, context.filename))) return undefined;
  const settings = getSolidSettings(context);
  const shared = settings.ignoreSharedConfig
    ? undefined
    : findSharedConfig(dirname(context.physicalFilename))?.config;
  const { severity, options } = sharedRuleConfig(shared, rule);
  if (severity === "off") return undefined;
  const fromShared = Object.fromEntries(
    Object.entries(options).map(([key, value]) => [camelCase(key), value]),
  );
  const given = (context.options[0] ?? {}) as Partial<T>;
  return { ...defaults, ...fromShared, ...given };
}
