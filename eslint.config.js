// @ts-check
import js from "@eslint/js";
import eslintPlugin from "eslint-plugin-eslint-plugin";
import tseslint from "typescript-eslint";

export default tseslint.config(
  {
    ignores: [
      "**/dist/**",
      "**/node_modules/**",
      "**/coverage/**",
      // Deliberately broken fixtures, linted by packages/eslint-plugin/tests/examples.test.ts.
      "examples/typescript/billing-service-violations/**",
    ],
  },
  js.configs.recommended,
  ...tseslint.configs.recommendedTypeChecked,
  {
    languageOptions: {
      parserOptions: {
        projectService: {
          allowDefaultProject: ["*.js", "scripts/*.mjs"],
        },
        tsconfigRootDir: import.meta.dirname,
      },
    },
  },
  {
    rules: {
      "@typescript-eslint/no-unused-vars": [
        "error",
        { argsIgnorePattern: "^_", varsIgnorePattern: "^_", caughtErrorsIgnorePattern: "^_" },
      ],
    },
  },
  {
    // Lint rules for the ESLint rule source files themselves.
    files: ["packages/eslint-plugin/src/rules/**/*.ts"],
    ...eslintPlugin.configs.recommended,
    rules: {
      ...eslintPlugin.configs.recommended.rules,
      // ESLint merges meta.defaultOptions into context.options, which would hide the user's options from
      // the solid.config.json layer. Defaults live in createRule's defaultOptions and resolveOptions()
      // applies them (see packages/eslint-plugin/src/utils/create-rule.ts).
      "eslint-plugin/require-meta-default-options": "off",
    },
  },
  {
    // Node scripts.
    files: ["scripts/**/*.mjs"],
    languageOptions: { globals: { console: "readonly", process: "readonly" } },
  },
  {
    files: ["**/*.js", "**/*.mjs"],
    ...tseslint.configs.disableTypeChecked,
  },
);
