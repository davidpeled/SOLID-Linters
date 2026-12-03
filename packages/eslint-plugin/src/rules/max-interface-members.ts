import { AST_NODE_TYPES, type TSESTree } from "@typescript-eslint/utils";
import { memberName } from "../utils/classes.js";
import { createRule, resolveOptions } from "../utils/create-rule.js";

interface InterfaceOptions {
  maxMembers: number;
}
type Options = [Partial<InterfaceOptions>];

export const MAX_INTERFACE_MEMBERS_DEFAULTS: InterfaceOptions = { maxMembers: 7 };

export const maxInterfaceMembers = createRule<Options, "tooManyMembers">({
  name: "max-interface-members",
  meta: {
    type: "suggestion",
    docs: {
      description: "Keep interfaces small, so clients depend only on the members they use",
      code: "SOL007",
      principle: "ISP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      tooManyMembers:
        "{{name}} declares {{count}} members (max {{max}}). Clients that use a few of them still depend on all of them: split it into role interfaces.",
    },
    schema: [
      {
        type: "object",
        properties: {
          maxMembers: {
            type: "integer",
            minimum: 1,
            description:
              "Most members an interface may declare itself (overloads count once, inherited members not at all).",
          },
        },
        additionalProperties: false,
      },
    ],
  },
  defaultOptions: [MAX_INTERFACE_MEMBERS_DEFAULTS],
  create(context) {
    const options = resolveOptions(
      context,
      "max-interface-members",
      MAX_INTERFACE_MEMBERS_DEFAULTS,
    );
    if (!options) return {};
    const { sourceCode } = context;

    function key(member: TSESTree.TypeElement, index: number): string {
      if (
        member.type === AST_NODE_TYPES.TSPropertySignature ||
        member.type === AST_NODE_TYPES.TSMethodSignature
      )
        return memberName(member.key, member.computed, sourceCode);
      return `${member.type}:${index}`;
    }

    return {
      TSInterfaceDeclaration(node) {
        const count = new Set(node.body.body.map(key)).size;
        if (count <= options.maxMembers) return;
        context.report({
          node: node.id,
          messageId: "tooManyMembers",
          data: { name: node.id.name, count, max: options.maxMembers },
        });
      },
    };
  },
});
