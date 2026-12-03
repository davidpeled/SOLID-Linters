import { AST_NODE_TYPES, type TSESLint, type TSESTree } from "@typescript-eslint/utils";

export type ClassNode = TSESTree.ClassDeclaration | TSESTree.ClassExpression;

/** A class member written as a method: a method, accessor, or a field holding a function. */
export interface MethodInfo {
  name: string;
  node: TSESTree.MethodDefinition | TSESTree.PropertyDefinition;
  kind: "method" | "get" | "set" | "field";
  isStatic: boolean;
  /** The function body, absent for overload signatures and declared methods. */
  body: TSESTree.BlockStatement | TSESTree.Expression | undefined;
  params: TSESTree.Parameter[];
}

/** A member's name as written: `run`, `#run`, `"run"`, or the source text of a computed key. */
export function memberName(
  key: TSESTree.Expression | TSESTree.PrivateIdentifier,
  computed: boolean,
  sourceCode: Readonly<TSESLint.SourceCode>,
): string {
  if (!computed && key.type === AST_NODE_TYPES.Identifier) return key.name;
  if (key.type === AST_NODE_TYPES.PrivateIdentifier) return `#${key.name}`;
  if (key.type === AST_NODE_TYPES.Literal) return String(key.value);
  return `[${sourceCode.getText(key)}]`;
}

export function className(node: ClassNode): string {
  if (node.id) return node.id.name;
  const parent = node.parent;
  if (
    parent.type === AST_NODE_TYPES.VariableDeclarator &&
    parent.id.type === AST_NODE_TYPES.Identifier
  )
    return parent.id.name;
  return "This class";
}

/** Where to report a class problem: its name, or the `class` keyword of an anonymous class. */
export function classReportNode(node: ClassNode): TSESTree.Node | TSESTree.Token {
  return node.id ?? node;
}

const isFunction = (
  value: TSESTree.Node | null,
): value is TSESTree.ArrowFunctionExpression | TSESTree.FunctionExpression =>
  value?.type === AST_NODE_TYPES.ArrowFunctionExpression ||
  value?.type === AST_NODE_TYPES.FunctionExpression;

/** The methods of a class, in source order, constructors excluded. */
export function methodsOf(
  node: ClassNode,
  sourceCode: Readonly<TSESLint.SourceCode>,
): MethodInfo[] {
  const methods: MethodInfo[] = [];
  for (const member of node.body.body) {
    if (member.type === AST_NODE_TYPES.MethodDefinition) {
      if (member.kind === "constructor") continue;
      const value = member.value;
      methods.push({
        name: memberName(member.key, member.computed, sourceCode),
        node: member,
        kind: member.kind,
        isStatic: member.static,
        body:
          value.type === AST_NODE_TYPES.FunctionExpression ? (value.body ?? undefined) : undefined,
        params: value.params,
      });
    } else if (member.type === AST_NODE_TYPES.PropertyDefinition && isFunction(member.value)) {
      methods.push({
        name: memberName(member.key, member.computed, sourceCode),
        node: member,
        kind: "field",
        isStatic: member.static,
        body: member.value.body,
        params: member.value.params,
      });
    }
  }
  return methods;
}

export function constructorOf(node: ClassNode): TSESTree.MethodDefinition | undefined {
  return node.body.body.find(
    (member): member is TSESTree.MethodDefinition =>
      member.type === AST_NODE_TYPES.MethodDefinition && member.kind === "constructor",
  );
}

export interface UnsupportedOptions {
  exceptions: string[];
  messages: string[];
}

function calleeName(callee: TSESTree.Expression): string | undefined {
  if (callee.type === AST_NODE_TYPES.Identifier) return callee.name;
  if (callee.type === AST_NODE_TYPES.MemberExpression && !callee.computed)
    return callee.property.type === AST_NODE_TYPES.Identifier ? callee.property.name : undefined;
  return undefined;
}

function literalText(argument: TSESTree.Node | undefined): string | undefined {
  if (argument?.type === AST_NODE_TYPES.Literal && typeof argument.value === "string")
    return argument.value;
  if (argument?.type === AST_NODE_TYPES.TemplateLiteral)
    return argument.quasis.map((quasi) => quasi.value.cooked ?? "").join(" ");
  return undefined;
}

/** Whether a thrown value says "not implemented" or "not supported", by its class or its message. */
export function isUnsupportedError(
  thrown: TSESTree.Expression,
  options: UnsupportedOptions,
): boolean {
  if (thrown.type !== AST_NODE_TYPES.NewExpression && thrown.type !== AST_NODE_TYPES.CallExpression)
    return false;
  const name = calleeName(thrown.callee);
  if (name !== undefined && options.exceptions.includes(name)) return true;
  const message = literalText(thrown.arguments[0])?.toLowerCase().replace(/\s+/g, " ");
  return (
    message !== undefined &&
    options.messages.some((pattern) => message.includes(pattern.toLowerCase()))
  );
}

/** Whether a method body does nothing but throw a "not implemented" or "not supported" error. */
export function onlyThrowsUnsupported(
  body: MethodInfo["body"],
  options: UnsupportedOptions,
): boolean {
  if (body?.type !== AST_NODE_TYPES.BlockStatement || body.body.length !== 1) return false;
  const [statement] = body.body;
  return (
    statement?.type === AST_NODE_TYPES.ThrowStatement &&
    statement.argument !== null &&
    isUnsupportedError(statement.argument, options)
  );
}

/** Whether a method body is `{}` with no comment explaining why. */
export function isEmptyBody(
  body: MethodInfo["body"],
  sourceCode: Readonly<TSESLint.SourceCode>,
): boolean {
  return (
    body?.type === AST_NODE_TYPES.BlockStatement &&
    body.body.length === 0 &&
    sourceCode.getCommentsInside(body).length === 0
  );
}
