import { AST_NODE_TYPES, type TSESTree } from "@typescript-eslint/utils";
import { createRule, resolveOptions } from "../utils/create-rule.js";

interface MagicStringOptions {
  ignoredStrings: string[];
}
type Options = [Partial<MagicStringOptions>];

export const NO_MAGIC_STRINGS_DEFAULTS: MagicStringOptions = { ignoredStrings: [] };

const EQUALITY = new Set(["===", "!==", "==", "!="]);

/** The text of a string literal or a template literal without substitutions, else undefined. */
function stringValue(node: TSESTree.Node): string | undefined {
  if (node.type === AST_NODE_TYPES.Literal && typeof node.value === "string") return node.value;
  if (node.type === AST_NODE_TYPES.TemplateLiteral && node.expressions.length === 0)
    return node.quasis[0]!.value.cooked ?? undefined;
  return undefined;
}

const isTypeof = (node: TSESTree.Node): boolean =>
  node.type === AST_NODE_TYPES.UnaryExpression && node.operator === "typeof";

export const noMagicStrings = createRule<Options, "magicString">({
  name: "no-magic-strings",
  meta: {
    type: "suggestion",
    docs: {
      description:
        "Do not branch on string literals: name the values that comparisons and case labels test",
      code: "SOL011",
      principle: "OCP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      magicString:
        'Magic string "{{value}}" decides a branch. Name it once (a constant, an enum or a union type) so a typo is a compile error and a new value is a change in one place.',
    },
    schema: [
      {
        type: "object",
        properties: {
          ignoredStrings: {
            type: "array",
            items: { type: "string" },
            description: "Strings that are never reported.",
          },
        },
        additionalProperties: false,
      },
    ],
  },
  defaultOptions: [NO_MAGIC_STRINGS_DEFAULTS],
  create(context) {
    const options = resolveOptions(context, "no-magic-strings", NO_MAGIC_STRINGS_DEFAULTS);
    if (!options) return {};
    const ignored = new Set(options.ignoredStrings);

    function check(node: TSESTree.Node): void {
      const value = stringValue(node);
      if (value === undefined || value === "" || ignored.has(value)) return;
      context.report({ node, messageId: "magicString", data: { value } });
    }

    return {
      BinaryExpression(node) {
        if (!EQUALITY.has(node.operator) || isTypeof(node.left) || isTypeof(node.right)) return;
        check(node.left);
        check(node.right);
      },
      SwitchStatement(node) {
        if (isTypeof(node.discriminant)) return;
        for (const switchCase of node.cases) if (switchCase.test) check(switchCase.test);
      },
    };
  },
});
