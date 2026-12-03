import type { TSESLint } from "@typescript-eslint/utils";
import { createRequire } from "node:module";
import { PLUGIN_PREFIX, recommendedRules } from "./configs/recommended.js";
import { rules } from "./rules/index.js";

const require = createRequire(import.meta.url);
const { name, version } = require("../package.json") as { name: string; version: string };

const plugin = {
  meta: { name, version },
  rules,
  configs: {} as Record<"recommended", TSESLint.FlatConfig.Config>,
} satisfies TSESLint.FlatConfig.Plugin;

plugin.configs.recommended = {
  name: `${PLUGIN_PREFIX}/recommended`,
  plugins: { [PLUGIN_PREFIX]: plugin },
  rules: recommendedRules(),
};

export default plugin;
export { recommendedRules, rules };
export type { SolidRule } from "./rules/index.js";
export type { SolidSettings } from "./utils/settings.js";
export type { SharedConfig } from "./utils/shared-config.js";
