import { AST_NODE_TYPES, type TSESLint, type TSESTree } from "@typescript-eslint/utils";
import { createRule, resolveOptions } from "../utils/create-rule.js";

interface TypeSwitchOptions {
  minBranches: number;
  discriminants: string[];
}
type Options = [Partial<TypeSwitchOptions>];

export const NO_TYPE_SWITCH_DEFAULTS: TypeSwitchOptions = { minBranches: 3, discriminants: [] };

const unwrap = (node: TSESTree.Node): TSESTree.Node =>
  node.type === AST_NODE_TYPES.TSNonNullExpression ? unwrap(node.expression) : node;

/** `x.constructor` or `x.constructor.name`: the subject is `x`. */
function constructorSubject(node: TSESTree.Node): TSESTree.Node | undefined {
  let current = unwrap(node);
  if (
    current.type === AST_NODE_TYPES.MemberExpression &&
    !current.computed &&
    current.property.type === AST_NODE_TYPES.Identifier &&
    current.property.name === "name"
  )
    current = unwrap(current.object);
  if (
    current.type === AST_NODE_TYPES.MemberExpression &&
    !current.computed &&
    current.property.type === AST_NODE_TYPES.Identifier &&
    current.property.name === "constructor"
  )
    return current.object;
  return undefined;
}

/** `x.kind` where `kind` is a configured discriminant: the subject is `x.kind`. */
function isDiscriminant(node: TSESTree.Node, discriminants: readonly string[]): boolean {
  const current = unwrap(node);
  return (
    current.type === AST_NODE_TYPES.MemberExpression &&
    !current.computed &&
    current.property.type === AST_NODE_TYPES.Identifier &&
    discriminants.includes(current.property.name)
  );
}

const isLiteralLike = (node: TSESTree.Node): boolean =>
  node.type === AST_NODE_TYPES.Literal ||
  node.type === AST_NODE_TYPES.TemplateLiteral ||
  node.type === AST_NODE_TYPES.Identifier ||
  node.type === AST_NODE_TYPES.MemberExpression;

/** The value whose type a condition tests, as source text, or undefined when it is not a type test. */
function testedSubject(
  test: TSESTree.Expression,
  discriminants: readonly string[],
  sourceCode: Readonly<TSESLint.SourceCode>,
): string | undefined {
  if (test.type === AST_NODE_TYPES.LogicalExpression && test.operator === "||") {
    const left = testedSubject(test.left, discriminants, sourceCode);
    return left !== undefined && left === testedSubject(test.right, discriminants, sourceCode)
      ? left
      : undefined;
  }
  if (test.type !== AST_NODE_TYPES.BinaryExpression) return undefined;
  if (test.operator === "instanceof") return sourceCode.getText(unwrap(test.left));
  if (test.operator !== "===" && test.operator !== "==") return undefined;
  for (const [side, other] of [
    [test.left, test.right],
    [test.right, test.left],
  ] as const) {
    const subject = constructorSubject(side);
    if (subject) return `${sourceCode.getText(subject)}.constructor`;
    if (isDiscriminant(side, discriminants) && isLiteralLike(other))
      return sourceCode.getText(unwrap(side));
  }
  return undefined;
}

export const noTypeSwitch = createRule<Options, "typeSwitch">({
  name: "no-type-switch",
  meta: {
    type: "suggestion",
    docs: {
      description:
        "Disallow if/else and switch ladders over the runtime type of a value; use polymorphism so new types need no edits",
      code: "SOL004",
      principle: "OCP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      typeSwitch:
        "This {{statement}} branches on the type of `{{subject}}` {{count}} times. Every new type means editing it again: move the behaviour into the types (a method, a strategy or a lookup table).",
    },
    schema: [
      {
        type: "object",
        properties: {
          minBranches: {
            type: "integer",
            minimum: 2,
            description: "Fewest type-testing branches that make a ladder.",
          },
          discriminants: {
            type: "array",
            items: { type: "string" },
            description:
              "Property names that act as type tags (`kind`, `type`); comparing them to literals counts as a type test.",
          },
        },
        additionalProperties: false,
      },
    ],
  },
  defaultOptions: [NO_TYPE_SWITCH_DEFAULTS],
  create(context) {
    const options = resolveOptions(context, "no-type-switch", NO_TYPE_SWITCH_DEFAULTS);
    if (!options) return {};
    const { sourceCode } = context;

    function reportLargest(node: TSESTree.Node, statement: string, subjects: string[]): void {
      const counts = new Map<string, number>();
      for (const subject of subjects) counts.set(subject, (counts.get(subject) ?? 0) + 1);
      const [subject, count] = [...counts].sort((a, b) => b[1] - a[1])[0] ?? ["", 0];
      if (count < options!.minBranches) return;
      context.report({
        node,
        loc: sourceCode.getFirstToken(node)!.loc,
        messageId: "typeSwitch",
        data: { statement, subject: subject.replace(/\.constructor$/, ""), count },
      });
    }

    return {
      IfStatement(node) {
        // Only the head of an else-if chain.
        if (node.parent.type === AST_NODE_TYPES.IfStatement && node.parent.alternate === node)
          return;
        const subjects: string[] = [];
        for (
          let current: TSESTree.Statement | null = node;
          current?.type === AST_NODE_TYPES.IfStatement;
          current = current.alternate
        ) {
          const subject = testedSubject(current.test, options.discriminants, sourceCode);
          if (subject !== undefined) subjects.push(subject);
        }
        reportLargest(node, "if/else chain", subjects);
      },
      SwitchStatement(node) {
        const cases = node.cases.filter((switchCase) => switchCase.test !== null);
        const discriminant = unwrap(node.discriminant);
        if (discriminant.type === AST_NODE_TYPES.Literal && discriminant.value === true) {
          const subjects = cases.flatMap((switchCase) => {
            const subject = testedSubject(switchCase.test!, options.discriminants, sourceCode);
            return subject === undefined ? [] : [subject];
          });
          reportLargest(node, "switch", subjects);
          return;
        }
        const subject = constructorSubject(discriminant);
        if (subject) {
          reportLargest(
            node,
            "switch",
            cases.map(() => sourceCode.getText(subject)),
          );
        } else if (isDiscriminant(discriminant, options.discriminants)) {
          reportLargest(
            node,
            "switch",
            cases.map(() => sourceCode.getText(discriminant)),
          );
        }
      },
    };
  },
});
