import type { TSESLint } from "@typescript-eslint/utils";
import type { SolidRuleDocs } from "../utils/create-rule.js";
import { classCohesion } from "./class-cohesion.js";
import { classSize } from "./class-size.js";
import { consistentOverrideSignature } from "./consistent-override-signature.js";
import { constructorDependencies } from "./constructor-dependencies.js";
import { dependOnAbstractions } from "./depend-on-abstractions.js";
import { maxInterfaceMembers } from "./max-interface-members.js";
import { noEmptyImplementation } from "./no-empty-implementation.js";
import { noTypeSwitch } from "./no-type-switch.js";
import { noUnsupportedOverride } from "./no-unsupported-override.js";
import { noMagicNumbers } from "./no-magic-numbers.js";
import { noMagicStrings } from "./no-magic-strings.js";
// new-rule: imports

/**
 * Registry of every rule in the plugin, keyed by rule name, in catalog order (SOL001 first).
 *
 * Add new rules with `npm run new-rule <rule-name>`, which creates the rule,
 * its test and its doc, and registers it here. Add the rule to catalog/rules.json first.
 */
export type SolidRule = TSESLint.RuleModule<string, readonly unknown[], SolidRuleDocs>;

export const rules: Record<string, SolidRule> = {
  "class-size": classSize,
  "class-cohesion": classCohesion,
  "constructor-dependencies": constructorDependencies,
  "no-type-switch": noTypeSwitch,
  "no-unsupported-override": noUnsupportedOverride,
  "consistent-override-signature": consistentOverrideSignature,
  "max-interface-members": maxInterfaceMembers,
  "no-empty-implementation": noEmptyImplementation,
  "depend-on-abstractions": dependOnAbstractions,
  "no-magic-numbers": noMagicNumbers,
  "no-magic-strings": noMagicStrings,
  // new-rule: entries
};
