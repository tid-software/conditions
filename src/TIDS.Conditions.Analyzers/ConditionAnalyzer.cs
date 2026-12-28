using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace TIDS.Conditions.Analyzers;

/// <summary>Reports reversed constant bounds and incompatible adjacent fluent rules.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ConditionAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Reversed = new("TIDS001", "Reversed validation bounds",
        "Minimum {0} exceeds maximum {1}", "Validation", DiagnosticSeverity.Warning, true);
    private static readonly DiagnosticDescriptor Contradiction = new("TIDS002", "Contradictory rules",
        "'{0}' conflicts with '{1}'", "Validation", DiagnosticSeverity.Warning, true);
    private static readonly DiagnosticDescriptor Redundant = new("TIDS003", "Redundant rule",
        "'{0}' already checks for null", "Validation", DiagnosticSeverity.Info, true);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Reversed, Contradiction, Redundant];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            var extensions = start.Compilation.GetTypeByMetadataName("TIDS.Conditions.ValidatorExtensions");
            if (extensions is null) return;
            start.RegisterOperationAction(operation => Inspect(operation, extensions), OperationKind.Invocation);
        });
    }

    private static void Inspect(OperationAnalysisContext context, INamedTypeSymbol extensions)
    {
        var call = (IInvocationOperation)context.Operation;
        if (!SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, extensions)) return;
        var name = call.TargetMethod.Name;
        if (name is "IsInRange" or "IsNotInRange")
        {
            var min = Argument(call, "min")?.ConstantValue;
            var max = Argument(call, "max")?.ConstantValue;
            if (min is { HasValue: true, Value: IComparable lower } && max is { HasValue: true, Value: { } upper }
                && lower is not string && lower.GetType() == upper.GetType() && lower.CompareTo(upper) > 0)
                context.ReportDiagnostic(Diagnostic.Create(Reversed, call.Syntax.GetLocation(), lower, upper));
        }

        if (Argument(call, "check") is not IInvocationOperation previous ||
            !SymbolEqualityComparer.Default.Equals(previous.TargetMethod.ContainingType, extensions)) return;

        var first = previous.TargetMethod.Name;
        var rule = (first, name) switch
        {
            ("IsNull", "IsNotNull" or "IsNotNullOrEmpty" or "IsNotNullOrWhiteSpace") or
            ("IsNotNull" or "IsNotNullOrEmpty" or "IsNotNullOrWhiteSpace", "IsNull") or
            ("IsEmpty", "IsNotEmpty") or ("IsNotEmpty", "IsEmpty") => Contradiction,
            ("IsEmpty", "Contains") when call.TargetMethod.TypeArguments[0].SpecialType != SpecialType.System_String => Contradiction,
            ("IsNotNull", "IsNotNull" or "IsNotNullOrEmpty" or "IsNotNullOrWhiteSpace") => Redundant,
            _ => null
        };
        if (rule is not null)
            context.ReportDiagnostic(Diagnostic.Create(rule, call.Syntax.GetLocation(), name, first));
    }

    private static IOperation? Argument(IInvocationOperation call, string name) =>
        call.Arguments.FirstOrDefault(arg => arg.Parameter?.Name == name)?.Value;
}
