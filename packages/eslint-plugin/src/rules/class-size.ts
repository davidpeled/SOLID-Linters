import type { TSESTree } from "@typescript-eslint/utils";
import { className, classReportNode, methodsOf, type ClassNode } from "../utils/classes.js";
import { createRule, resolveOptions } from "../utils/create-rule.js";

interface ClassSizeOptions {
  maxLines: number;
  maxMethods: number;
}
type Options = [Partial<ClassSizeOptions>];

export const CLASS_SIZE_DEFAULTS: ClassSizeOptions = { maxLines: 300, maxMethods: 20 };

export const classSize = createRule<Options, "tooManyLines" | "tooManyMethods">({
  name: "class-size",
  meta: {
    type: "suggestion",
    docs: {
      description:
        "Keep classes under a line and method budget, so each keeps a single reason to change",
      code: "SOL001",
      principle: "SRP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      tooManyLines:
        "{{name}} is {{lines}} lines long (max {{max}}). A class this size usually has more than one reason to change: split it by responsibility.",
      tooManyMethods:
        "{{name}} has {{methods}} methods (max {{max}}). Group them by the state they use and move each group to its own class.",
    },
    schema: [
      {
        type: "object",
        properties: {
          maxLines: {
            type: "integer",
            minimum: 1,
            description: "Most lines a class may span, from `class` to its closing brace.",
          },
          maxMethods: {
            type: "integer",
            minimum: 1,
            description:
              "Most methods a class may declare (accessors, constructors and overload signatures excluded).",
          },
        },
        additionalProperties: false,
      },
    ],
  },
  defaultOptions: [CLASS_SIZE_DEFAULTS],
  create(context) {
    const options = resolveOptions(context, "class-size", CLASS_SIZE_DEFAULTS);
    if (!options) return {};
    const { sourceCode } = context;

    function check(node: ClassNode): void {
      const name = className(node);
      const lines = node.loc.end.line - node.loc.start.line + 1;
      if (lines > options!.maxLines) {
        context.report({
          node: classReportNode(node) as TSESTree.Node,
          messageId: "tooManyLines",
          data: { name, lines, max: options!.maxLines },
        });
      }
      const methods = new Set(
        methodsOf(node, sourceCode)
          .filter((method) => method.kind === "method" || method.kind === "field")
          .map((method) => `${method.isStatic ? "static " : ""}${method.name}`),
      );
      if (methods.size > options!.maxMethods) {
        context.report({
          node: classReportNode(node) as TSESTree.Node,
          messageId: "tooManyMethods",
          data: { name, methods: methods.size, max: options!.maxMethods },
        });
      }
    }

    return { ClassDeclaration: check, ClassExpression: check };
  },
});
