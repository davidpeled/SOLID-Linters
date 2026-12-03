import type { TSESLint } from "@typescript-eslint/utils";
import { rules } from "../rules/index.js";
import { findSharedConfig, sharedRuleConfig, type Severity } from "../utils/shared-config.js";

export const PLUGIN_PREFIX = "solid-principles";

/**
 * Every recommended rule at its catalog severity, or at the severity `solid.config.json` (looked up from
 * `cwd`) gives it, so one file sets severities for the ESLint, Python and C# plugins alike.
 */
export function recommendedRules(cwd: string = process.cwd()): TSESLint.Linter.RulesRecord {
  const shared = findSharedConfig(cwd)?.config;
  return Object.fromEntries(
    Object.entries(rules)
      .filter(([, rule]) => rule.meta.docs?.recommended === true)
      .map(([name, rule]): [string, Severity] => [
        `${PLUGIN_PREFIX}/${name}`,
        sharedRuleConfig(shared, name).severity ?? rule.meta.docs!.severity,
      ]),
  );
}
