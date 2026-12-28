using System.Linq.Expressions;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using TIDS.Conditions;

BenchmarkSwitcher.FromAssembly(typeof(GuardBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
public class GuardBenchmarks
{
    private readonly Expression<Func<int, bool>> predicate = n => n > 0;
    private readonly int[] source = Enumerable.Range(0, 10_000).ToArray();
    private readonly int[] first = [0];
    private readonly int[] missing = [-1, -2];

    [Benchmark] public int Range() => Condition.Requires(42).IsInRange(0, 100).Value;
    [Benchmark] public int Delegate() => Condition.Requires(42).Satisfies(static n => n > 0).Value;
    [Benchmark] public int Expression() => Condition.Requires(42).Evaluate(predicate).Value;
    [Benchmark] public int[] FirstMatch() => Condition.Requires(source).ContainsAny(first).Value;
    [Benchmark] public ValidationResult<int[]> NoMatch() => Condition.Check(source).ContainsAny(missing).ToResult();
    [Benchmark] public ValidationResult<int> FailedCheck() => Condition.Check(11).IsInRange(1, 10).ToResult();
}
