using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using TIDS.Conditions.Analyzers;
using TIDS.Conditions.Generators;

namespace TIDS.Conditions.Tests;

[TestClass]
public sealed class ToolingTests
{
    [TestMethod]
    public async Task DiagnosesReversedBoundsAndImpossibleChains()
    {
        var compilation = Compile("""
            using TIDS.Conditions;
            class Examples
            {
                public void Check(string value)
                {
                    Condition.Requires(5).IsInRange(8, 1);
                    Condition.Requires(value).IsNull().IsNotNull();
                    Condition.Check(value).IsNotNull().IsNotNullOrWhiteSpace();
                    Condition.Check(new[] { 1 }).IsEmpty().Contains(1);
                    Condition.Check("").IsEmpty().Contains("");
                    Condition.Requires(4).IsInRange(4, 8);
                }
            }
            """);
        EnsureCompiles(compilation);
        var diagnostics = await compilation.WithAnalyzers([new ConditionAnalyzer()]).GetAnalyzerDiagnosticsAsync();
        CollectionAssert.AreEquivalent(new[] { "TIDS001", "TIDS002", "TIDS002", "TIDS003" },
            diagnostics.Select(d => d.Id).ToArray());
    }

    [TestMethod]
    public void GeneratorEmitsACompilableBatch()
    {
        var compilation = Compile("""
            using TIDS.Conditions.Generation;
            namespace Application;
            [GenerateConditions]
            public partial record Customer
            {
                [NotNullOrWhiteSpace, MaxLength(10)]
                public string Name { get; init; }
                [InRange(18, 120)]
                public int Age { get; init; }
            }
            """);
        var driver = CSharpGeneratorDriver.Create(new ValidationGenerator());
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var generated, out var diagnostics);
        Assert.IsEmpty(diagnostics);
        EnsureCompiles(generated);
        Assert.HasCount(1, generated.GetTypeByMetadataName("Application.Customer")!.GetMembers("Validate"));
    }

    [TestMethod]
    public void InvalidGeneratedRangeIsACompileTimeError()
    {
        var compilation = Compile("""
            using TIDS.Conditions.Generation;
            [GenerateConditions]
            partial class Customer
            {
                [InRange(18, 12)]
                public int Age { get; init; }
            }
            """);
        var driver = CSharpGeneratorDriver.Create(new ValidationGenerator());
        driver.RunGeneratorsAndUpdateCompilation(compilation, out _, out var diagnostics);
        Assert.AreEqual("TIDS100", diagnostics.Single().Id);
    }

    private static CSharpCompilation Compile(string source)
    {
        var assemblies = new[] { typeof(object).Assembly, typeof(Condition).Assembly, System.Reflection.Assembly.Load("System.Runtime") };
        return CSharpCompilation.Create("Example", [CSharpSyntaxTree.ParseText(source)],
            assemblies.Select(a => MetadataReference.CreateFromFile(a.Location)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    }

    private static void EnsureCompiles(Compilation compilation)
    {
        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));
    }
}
