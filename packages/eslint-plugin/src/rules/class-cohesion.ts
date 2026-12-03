import { AST_NODE_TYPES, type TSESLint, type TSESTree } from "@typescript-eslint/utils";
import { className, classReportNode, methodsOf, type ClassNode } from "../utils/classes.js";
import { createRule, resolveOptions } from "../utils/create-rule.js";

interface CohesionOptions {
  maxComponents: number;
  minMethods: number;
}
type Options = [Partial<CohesionOptions>];

export const CLASS_COHESION_DEFAULTS: CohesionOptions = { maxComponents: 1, minMethods: 4 };

/** Functions with their own `this`: a `this.x` inside them is not the class's. */
const OWN_THIS = new Set<string>([
  AST_NODE_TYPES.FunctionExpression,
  AST_NODE_TYPES.FunctionDeclaration,
  AST_NODE_TYPES.ClassDeclaration,
  AST_NODE_TYPES.ClassExpression,
]);

/** Every `this.name` (and `this.#name`) read or written in a method body, nested arrows included. */
function thisMembers(
  root: TSESTree.Node,
  visitorKeys: TSESLint.SourceCode.VisitorKeys,
): Set<string> {
  const names = new Set<string>();
  const visit = (node: TSESTree.Node): void => {
    if (
      node.type === AST_NODE_TYPES.MemberExpression &&
      node.object.type === AST_NODE_TYPES.ThisExpression &&
      !node.computed
    ) {
      names.add(
        node.property.type === AST_NODE_TYPES.PrivateIdentifier
          ? `#${node.property.name}`
          : node.property.name,
      );
    }
    for (const key of visitorKeys[node.type] ?? []) {
      const child = (node as unknown as Record<string, unknown>)[key];
      for (const item of Array.isArray(child) ? child : [child]) {
        if (item && typeof (item as TSESTree.Node).type === "string") {
          const next = item as TSESTree.Node;
          if (!OWN_THIS.has(next.type)) visit(next);
        }
      }
    }
  };
  visit(root);
  return names;
}

/** Groups of methods connected by shared fields or calls (LCOM4). Methods that touch no state are left out. */
export function cohesionGroups(methods: Map<string, Set<string>>): string[][] {
  const methodNames = new Set(methods.keys());
  const parent = new Map<string, string>();
  const find = (name: string): string => {
    let root = name;
    while (parent.get(root) !== root) root = parent.get(root)!;
    parent.set(name, root);
    return root;
  };
  const union = (a: string, b: string): void => {
    parent.set(find(a), find(b));
  };

  const fieldOwner = new Map<string, string>();
  const stateful = [...methods].filter(([, uses]) => uses.size > 0);
  for (const [name] of stateful) parent.set(name, name);
  for (const [name, uses] of stateful) {
    for (const use of uses) {
      if (methodNames.has(use)) {
        if (!parent.has(use)) parent.set(use, use);
        union(name, use);
      } else {
        const owner = fieldOwner.get(use);
        if (owner === undefined) fieldOwner.set(use, name);
        else union(name, owner);
      }
    }
  }
  const groups = new Map<string, string[]>();
  for (const name of parent.keys()) {
    const root = find(name);
    groups.set(root, [...(groups.get(root) ?? []), name]);
  }
  return [...groups.values()];
}

export const classCohesion = createRule<Options, "lowCohesion">({
  name: "class-cohesion",
  meta: {
    type: "suggestion",
    docs: {
      description:
        "Require a class's methods to share its state; groups of methods that share nothing are separate responsibilities",
      code: "SOL002",
      principle: "SRP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      lowCohesion:
        "{{name}} has {{count}} groups of methods that share no fields: {{groups}}. Each group is a separate responsibility; move it to its own class.",
    },
    schema: [
      {
        type: "object",
        properties: {
          maxComponents: {
            type: "integer",
            minimum: 1,
            description: "Most unconnected groups of methods a class may have.",
          },
          minMethods: {
            type: "integer",
            minimum: 2,
            description: "Classes with fewer stateful methods than this are not checked.",
          },
        },
        additionalProperties: false,
      },
    ],
  },
  defaultOptions: [CLASS_COHESION_DEFAULTS],
  create(context) {
    const options = resolveOptions(context, "class-cohesion", CLASS_COHESION_DEFAULTS);
    if (!options) return {};
    const { sourceCode } = context;

    function check(node: ClassNode): void {
      const uses = new Map<string, Set<string>>();
      for (const method of methodsOf(node, sourceCode)) {
        if (method.isStatic || method.body === undefined) continue;
        const seen = thisMembers(method.body, sourceCode.visitorKeys);
        seen.delete(method.name);
        const existing = uses.get(method.name);
        uses.set(method.name, existing ? new Set([...existing, ...seen]) : seen);
      }
      const statefulCount = [...uses.values()].filter((set) => set.size > 0).length;
      if (statefulCount < options!.minMethods) return;
      const groups = cohesionGroups(uses);
      if (groups.length <= options!.maxComponents) return;
      context.report({
        node: classReportNode(node) as TSESTree.Node,
        messageId: "lowCohesion",
        data: {
          name: className(node),
          count: groups.length,
          groups: groups.map((group) => `[${group.join(", ")}]`).join(", "),
        },
      });
    }

    return { ClassDeclaration: check, ClassExpression: check };
  },
});
