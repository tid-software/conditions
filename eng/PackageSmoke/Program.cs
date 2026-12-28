using TIDS.Conditions;
#if NET11_0_OR_GREATER
using Microsoft.Extensions.Logging.Abstractions;
using TIDS.Conditions.Generation;
#endif

int age = 15;
var result = Condition.Check(age).IsInRange(18, 120).ToResult();
if (result.Error is not { Code: "out_of_range", Field: "age" })
    throw new InvalidOperationException("Expected captured age failure.");

Condition.Requires("ABC").Contains("a", StringComparison.OrdinalIgnoreCase);
Console.WriteLine(typeof(Condition).Assembly.GetName().Name);

#if NET11_0_OR_GREATER
var local = new ConditionConfiguration().UseResults().WithLogger(NullLogger.Instance).Create();
if (local.Validate(42).IsPositive().ToResult() is not Valid<int> { Value: 42 })
    throw new InvalidOperationException("A valid age was rejected.");

if (new Model { Age = age }.Validate(local).IsSuccess)
    throw new InvalidOperationException("Expected generated validation to reject the age.");

[GenerateConditions]
internal partial class Model
{
    [InRange(18, 120)]
    public int Age { get; init; }
}
#endif
