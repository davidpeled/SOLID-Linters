import {
  className,
  isEmptyBody,
  methodsOf,
  onlyThrowsUnsupported,
  type ClassNode,
  type UnsupportedOptions,
} from "../utils/classes.js";
import { createRule, resolveOptions } from "../utils/create-rule.js";
import { UNSUPPORTED_DEFAULTS, UNSUPPORTED_SCHEMA } from "./no-unsupported-override.js";

type Options = [Partial<UnsupportedOptions>];

export const noEmptyImplementation = createRule<
  Options,
  "emptyImplementation" | "throwingImplementation"
>({
  name: "no-empty-implementation",
  meta: {
    type: "problem",
    docs: {
      description:
        "Disallow implementing an interface member with an empty body or a not-implemented error; the interface is too wide for the class",
      code: "SOL008",
      principle: "ISP",
      severity: "error",
      recommended: true,
    },
    messages: {
      emptyImplementation:
        "{{name}}.{{method}} implements {{interfaces}} with an empty body. If {{name}} has nothing to do here, the interface is too wide for it: split it so {{name}} implements only what it uses. If doing nothing is correct, say why in a comment inside the body.",
      throwingImplementation:
        "{{name}}.{{method}} implements {{interfaces}} only to throw. Split the interface so {{name}} implements only what it supports.",
    },
    schema: UNSUPPORTED_SCHEMA,
  },
  defaultOptions: [UNSUPPORTED_DEFAULTS],
  create(context) {
    const options = resolveOptions(context, "no-empty-implementation", UNSUPPORTED_DEFAULTS);
    if (!options) return {};
    const { sourceCode } = context;

    function check(node: ClassNode): void {
      if (node.implements.length === 0) return;
      const interfaces = node.implements.map((clause) => sourceCode.getText(clause)).join(", ");
      for (const method of methodsOf(node, sourceCode)) {
        if (method.isStatic) continue;
        const data = { name: className(node), method: method.name, interfaces };
        if (isEmptyBody(method.body, sourceCode)) {
          context.report({ node: method.node.key, messageId: "emptyImplementation", data });
        } else if (!node.superClass && onlyThrowsUnsupported(method.body, options!)) {
          // With a base class, a throwing member is an override: no-unsupported-override reports it.
          context.report({ node: method.node.key, messageId: "throwingImplementation", data });
        }
      }
    }

    return { ClassDeclaration: check, ClassExpression: check };
  },
});
