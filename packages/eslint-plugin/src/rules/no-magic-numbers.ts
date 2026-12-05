import { AST_NODE_TYPES, type TSESTree } from "@typescript-eslint/utils";
import { createRule, resolveOptions } from "../utils/create-rule.js";

interface MagicNumberOptions {
  ignoredNumbers: string[];
}
type Options = [Partial<MagicNumberOptions>];

export const NO_MAGIC_NUMBERS_DEFAULTS: MagicNumberOptions = { ignoredNumbers: ["-1", "0", "1"] };

const UPPER_CASE = /^[A-Z][A-Z0-9_]*$/;

/** Wrappers that do not change a value: `(x)`, `x as const`, `x satisfies T`, `x!`, `<T>x`. */
const TRANSPARENT = new Set<AST_NODE_TYPES>([
  AST_NODE_TYPES.TSAsExpression,
  AST_NODE_TYPES.TSSatisfiesExpression,
  AST_NODE_TYPES.TSNonNullExpression,
  AST_NODE_TYPES.TSTypeAssertion,
]);

/** Where a function, class or statement starts, a constant definition cannot be above. */
const BOUNDARIES = new Set<AST_NODE_TYPES>([
  AST_NODE_TYPES.ArrowFunctionExpression,
  AST_NODE_TYPES.FunctionExpression,
  AST_NODE_TYPES.FunctionDeclaration,
  AST_NODE_TYPES.ClassBody,
  AST_NODE_TYPES.BlockStatement,
  AST_NODE_TYPES.Program,
]);

function numericValue(node: TSESTree.Literal): number | undefined {
  if (typeof node.value === "number") return node.value;
  if ("bigint" in node && typeof node.bigint === "string") return Number(node.bigint);
  return undefined;
}

/** A `const` declarator that defines a constant: at module level, or named in UPPER_CASE. */
function isConstantDeclarator(node: TSESTree.VariableDeclarator): boolean {
  const declaration = node.parent;
  if (declaration.kind !== "const") return false;
  if (node.id.type === AST_NODE_TYPES.Identifier && UPPER_CASE.test(node.id.name)) return true;
  const holder = declaration.parent;
  return (
    holder.type === AST_NODE_TYPES.Program ||
    (holder.type === AST_NODE_TYPES.ExportNamedDeclaration &&
      holder.parent.type === AST_NODE_TYPES.Program)
  );
}

/**
 * Whether the number at `node` (the literal, or `-literal`) is named: the whole value of a binding, a default
 * value, anywhere inside a constant definition, or a type.
 */
function isNamed(node: TSESTree.Node): boolean {
  let child: TSESTree.Node = node;
  let whole = true;
  for (let parent = node.parent; parent; child = parent, parent = parent.parent) {
    if (TRANSPARENT.has(parent.type)) continue;
    switch (parent.type) {
      case AST_NODE_TYPES.TSLiteralType:
      case AST_NODE_TYPES.TSEnumMember:
        return true;
      case AST_NODE_TYPES.AssignmentPattern:
        return parent.right === child;
      case AST_NODE_TYPES.VariableDeclarator:
        return parent.init === child && (whole || isConstantDeclarator(parent));
      case AST_NODE_TYPES.PropertyDefinition:
        return parent.value === child && (whole || parent.readonly);
      case AST_NODE_TYPES.Property:
        if (parent.key === child) return true;
        break;
      default:
        if (BOUNDARIES.has(parent.type)) return false;
    }
    whole = false;
  }
  /* v8 ignore next */
  return false;
}

export const noMagicNumbers = createRule<Options, "magicNumber">({
  name: "no-magic-numbers",
  meta: {
    type: "suggestion",
    docs: {
      description:
        "Name the numbers that carry meaning (a constant, an enum member, a setting) instead of writing them inline",
      code: "SOL010",
      principle: "OCP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      magicNumber:
        "Magic number {{value}}. Name it (a constant, an enum member or a setting) so its meaning is clear and a change of policy edits one definition.",
    },
    schema: [
      {
        type: "object",
        properties: {
          ignoredNumbers: {
            type: "array",
            items: { type: "string" },
            description:
              'Numbers that are never magic, written as strings ("2", "0.5"), compared by value.',
          },
        },
        additionalProperties: false,
      },
    ],
  },
  defaultOptions: [NO_MAGIC_NUMBERS_DEFAULTS],
  create(context) {
    const options = resolveOptions(context, "no-magic-numbers", NO_MAGIC_NUMBERS_DEFAULTS);
    if (!options) return {};
    const ignored = new Set(options.ignoredNumbers.map(Number));

    return {
      Literal(literal) {
        const magnitude = numericValue(literal);
        if (magnitude === undefined) return;
        const negated =
          literal.parent.type === AST_NODE_TYPES.UnaryExpression && literal.parent.operator === "-";
        const node = negated ? literal.parent : literal;
        const value = negated ? -magnitude : magnitude;
        if (ignored.has(value) || isNamed(node)) return;
        context.report({
          node,
          messageId: "magicNumber",
          data: { value: context.sourceCode.getText(node) },
        });
      },
    };
  },
});
