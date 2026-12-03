import { AST_NODE_TYPES, type TSESTree } from "@typescript-eslint/utils";
import { methodsOf, type ClassNode, type MethodInfo } from "../utils/classes.js";
import { createRule, resolveOptions } from "../utils/create-rule.js";

type Options = [];

/** Parameters a caller must pass: those before the first optional, defaulted or rest parameter. */
export function requiredCount(params: readonly TSESTree.Parameter[]): number {
  let count = 0;
  for (const param of params) {
    const inner = param.type === AST_NODE_TYPES.TSParameterProperty ? param.parameter : param;
    if (
      inner.type === AST_NODE_TYPES.AssignmentPattern ||
      inner.type === AST_NODE_TYPES.RestElement ||
      ("optional" in inner && inner.optional)
    )
      break;
    count++;
  }
  return count;
}

export const consistentOverrideSignature = createRule<Options, "requiresMore">({
  name: "consistent-override-signature",
  meta: {
    type: "problem",
    docs: {
      description:
        "Require an override to accept every call its base method accepts, so it can stand in for the base class",
      code: "SOL006",
      principle: "LSP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      requiresMore:
        "{{name}}.{{method}} requires {{derived}} argument(s), but {{base}}.{{method}} requires {{expected}}. Callers written against {{base}} pass too few: make the extra parameters optional.",
    },
    schema: [],
  },
  defaultOptions: [],
  create(context) {
    if (!resolveOptions(context, "consistent-override-signature", {})) return {};
    const { sourceCode } = context;
    const classes = new Map<string, ClassNode>();
    const derived: ClassNode[] = [];

    function collect(node: ClassNode): void {
      if (node.id) classes.set(node.id.name, node);
      if (node.superClass?.type === AST_NODE_TYPES.Identifier) derived.push(node);
    }

    /** The nearest method named `name` up the chain of base classes declared in this file. */
    function baseMethod(
      node: ClassNode,
      name: string,
    ): { owner: string; method: MethodInfo } | undefined {
      const seen = new Set<ClassNode>([node]);
      let current = node;
      while (current.superClass?.type === AST_NODE_TYPES.Identifier) {
        const base = classes.get(current.superClass.name);
        if (!base || seen.has(base)) return undefined;
        seen.add(base);
        const method = methodsOf(base, sourceCode).find(
          (candidate) =>
            candidate.name === name &&
            !candidate.isStatic &&
            candidate.kind !== "get" &&
            candidate.kind !== "set",
        );
        if (method) return { owner: base.id?.name ?? current.superClass.name, method };
        current = base;
      }
      return undefined;
    }

    return {
      ClassDeclaration: collect,
      ClassExpression: collect,
      "Program:exit"() {
        for (const node of derived) {
          for (const method of methodsOf(node, sourceCode)) {
            if (method.isStatic || method.kind === "get" || method.kind === "set") continue;
            const base = baseMethod(node, method.name);
            if (!base) continue;
            const expected = requiredCount(base.method.params);
            const actual = requiredCount(method.params);
            if (actual <= expected) continue;
            context.report({
              node: method.node.key,
              messageId: "requiresMore",
              data: {
                name: node.id?.name ?? "This class",
                method: method.name,
                derived: actual,
                base: base.owner,
                expected,
              },
            });
          }
        }
      },
    };
  },
});
