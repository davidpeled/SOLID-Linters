import { AST_NODE_TYPES, type TSESTree } from "@typescript-eslint/utils";
import { createRule, resolveOptions } from "../utils/create-rule.js";
import { getContextLayers, layerOfImport } from "../utils/layers.js";

interface DipOptions {
  abstractLayers: string[];
  concreteLayers: string[];
}
type Options = [Partial<DipOptions>];

export const DEPEND_ON_ABSTRACTIONS_DEFAULTS: DipOptions = {
  abstractLayers: ["domain", "application"],
  concreteLayers: ["infrastructure", "presentation"],
};

export const dependOnAbstractions = createRule<Options, "concreteDependency">({
  name: "depend-on-abstractions",
  meta: {
    type: "problem",
    docs: {
      description:
        "Disallow high-level layers (domain, application) from importing concrete low-level layers (infrastructure, presentation)",
      code: "SOL009",
      principle: "DIP",
      severity: "error",
      recommended: true,
    },
    messages: {
      concreteDependency:
        "{{from}} code imports {{to}} code (`{{source}}`). High-level policy must not depend on details: declare the abstraction it needs in the {{from}} layer and let {{to}} implement it.",
    },
    schema: [
      {
        type: "object",
        properties: {
          abstractLayers: {
            type: "array",
            items: { type: "string" },
            description: "Layers that hold policy and may only depend on abstractions.",
          },
          concreteLayers: {
            type: "array",
            items: { type: "string" },
            description: "Layers that hold details the abstract layers must not import.",
          },
        },
        additionalProperties: false,
      },
    ],
  },
  defaultOptions: [DEPEND_ON_ABSTRACTIONS_DEFAULTS],
  create(context) {
    const options = resolveOptions(
      context,
      "depend-on-abstractions",
      DEPEND_ON_ABSTRACTIONS_DEFAULTS,
    );
    if (!options) return {};
    const { layers, layer } = getContextLayers(context);
    if (!layer || !options.abstractLayers.includes(layer)) return {};

    function check(source: TSESTree.Node | null | undefined): void {
      if (source?.type !== AST_NODE_TYPES.Literal || typeof source.value !== "string") return;
      const target = layerOfImport(source.value, context.filename, layers);
      if (!target || !options!.concreteLayers.includes(target)) return;
      context.report({
        node: source,
        messageId: "concreteDependency",
        data: { from: layer, to: target, source: source.value },
      });
    }

    return {
      ImportDeclaration: (node) => check(node.source),
      ExportNamedDeclaration: (node) => check(node.source),
      ExportAllDeclaration: (node) => check(node.source),
      ImportExpression: (node) => check(node.source),
      TSImportEqualsDeclaration(node) {
        if (node.moduleReference.type === AST_NODE_TYPES.TSExternalModuleReference)
          check(node.moduleReference.expression);
      },
      CallExpression(node) {
        if (node.callee.type === AST_NODE_TYPES.Identifier && node.callee.name === "require")
          check(node.arguments[0]);
      },
    };
  },
});
