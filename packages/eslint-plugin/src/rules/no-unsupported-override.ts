import type { JSONSchema4 } from "@typescript-eslint/utils/json-schema";
import {
  className,
  methodsOf,
  onlyThrowsUnsupported,
  type ClassNode,
  type UnsupportedOptions,
} from "../utils/classes.js";
import { createRule, resolveOptions } from "../utils/create-rule.js";

type Options = [Partial<UnsupportedOptions>];

export const UNSUPPORTED_DEFAULTS: UnsupportedOptions = {
  exceptions: ["NotImplementedError", "NotSupportedError", "UnsupportedOperationError"],
  messages: ["not implemented", "not yet implemented", "not supported", "unsupported"],
};

export const UNSUPPORTED_SCHEMA: JSONSchema4[] = [
  {
    type: "object",
    properties: {
      exceptions: {
        type: "array",
        items: { type: "string" },
        description: "Error classes that mean “this member is not supported” when thrown.",
      },
      messages: {
        type: "array",
        items: { type: "string" },
        description:
          "Case-insensitive phrases; any error thrown with a message containing one counts.",
      },
    },
    additionalProperties: false,
  },
];

export const noUnsupportedOverride = createRule<Options, "unsupportedOverride">({
  name: "no-unsupported-override",
  meta: {
    type: "problem",
    docs: {
      description:
        "Disallow overrides that only throw a not-implemented or not-supported error, which breaks callers of the base class",
      code: "SOL005",
      principle: "LSP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      unsupportedOverride:
        "{{name}}.{{method}} overrides a member of {{base}} only to throw. Code written against {{base}} breaks when handed a {{name}}: do not extend {{base}}, or split it so {{name}} only inherits what it supports.",
    },
    schema: UNSUPPORTED_SCHEMA,
  },
  defaultOptions: [UNSUPPORTED_DEFAULTS],
  create(context) {
    const options = resolveOptions(context, "no-unsupported-override", UNSUPPORTED_DEFAULTS);
    if (!options) return {};
    const { sourceCode } = context;

    function check(node: ClassNode): void {
      if (!node.superClass) return;
      for (const method of methodsOf(node, sourceCode)) {
        if (method.isStatic || !onlyThrowsUnsupported(method.body, options!)) continue;
        context.report({
          node: method.node.key,
          messageId: "unsupportedOverride",
          data: {
            name: className(node),
            method: method.name,
            base: sourceCode.getText(node.superClass),
          },
        });
      }
    }

    return { ClassDeclaration: check, ClassExpression: check };
  },
});
