import { className, constructorOf, type ClassNode } from "../utils/classes.js";
import { createRule, resolveOptions } from "../utils/create-rule.js";

interface DependencyOptions {
  maxDependencies: number;
}
type Options = [Partial<DependencyOptions>];

export const CONSTRUCTOR_DEPENDENCIES_DEFAULTS: DependencyOptions = { maxDependencies: 5 };

export const constructorDependencies = createRule<Options, "tooManyDependencies">({
  name: "constructor-dependencies",
  meta: {
    type: "suggestion",
    docs: {
      description:
        "Limit the dependencies a constructor takes; a long list means the class does too much",
      code: "SOL003",
      principle: "SRP",
      severity: "warn",
      recommended: true,
    },
    messages: {
      tooManyDependencies:
        "{{name}} takes {{count}} constructor dependencies (max {{max}}). A class that needs this many collaborators usually has more than one responsibility.",
    },
    schema: [
      {
        type: "object",
        properties: {
          maxDependencies: {
            type: "integer",
            minimum: 0,
            description: "Most parameters a constructor may take.",
          },
        },
        additionalProperties: false,
      },
    ],
  },
  defaultOptions: [CONSTRUCTOR_DEPENDENCIES_DEFAULTS],
  create(context) {
    const options = resolveOptions(
      context,
      "constructor-dependencies",
      CONSTRUCTOR_DEPENDENCIES_DEFAULTS,
    );
    if (!options) return {};

    function check(node: ClassNode): void {
      const constructor = constructorOf(node);
      if (!constructor) return;
      const count = constructor.value.params.length;
      if (count <= options!.maxDependencies) return;
      context.report({
        node: constructor.key,
        messageId: "tooManyDependencies",
        data: { name: className(node), count, max: options!.maxDependencies },
      });
    }

    return { ClassDeclaration: check, ClassExpression: check };
  },
});
