import type { TSESLint } from "@typescript-eslint/utils";

/**
 * Shared, plugin-wide settings, read from `settings.solid` in the user's ESLint config:
 *
 * ```js
 * export default [{ settings: { solid: { layers: { presentation: "api" } } } }];
 * ```
 *
 * They override `solid.config.json` (the file shared with the Python and C# plugins) key by key.
 */
export interface SolidSettings {
  /** Layer name to folder name. Set a layer to `false` to turn it off; any other name defines a new layer. */
  layers?: Record<string, string | false>;
  /**
   * Import aliases that point into the source tree, e.g. `{ "@/": "src/" }` for `import x from "@/domain/user"`.
   * Values are relative to ESLint's working directory. Alias imports are resolved like relative imports.
   */
  aliases?: Record<string, string>;
  /** Skip the `solid.config.json` lookup. */
  ignoreSharedConfig?: boolean;
}

export function getSolidSettings(
  context: Readonly<TSESLint.RuleContext<string, readonly unknown[]>>,
): SolidSettings {
  const raw = context.settings["solid"];
  return typeof raw === "object" && raw !== null ? raw : {};
}
