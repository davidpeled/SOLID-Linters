using System.Collections.Generic;

namespace SolidPrinciples.Analyzers.Rules;

/// <summary>Every rule, in catalog order. Codes never change meaning and are never reused.</summary>
internal static class RuleRegistry
{
    public static IReadOnlyList<Rule> Rules { get; } =
    [
        new ClassSize(),
        new ClassCohesion(),
        new ConstructorDependencies(),
        new NoTypeSwitch(),
        new NoUnsupportedOverride(),
        new ConsistentOverrideSignature(),
        new MaxInterfaceMembers(),
        new NoEmptyImplementation(),
        new DependOnAbstractions(),
        new NoMagicNumbers(),
        new NoMagicStrings(),
    ];
}
