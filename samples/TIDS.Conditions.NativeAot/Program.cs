using Microsoft.Extensions.Logging.Abstractions;
using TIDS.Conditions;
using TIDS.Conditions.Generation;

var policy = new ConditionConfiguration().UseResults().WithLogger(NullLogger.Instance).Create();
var result = policy.Validate(22).IsInRange(18, 120).Satisfies(static n => n > 0).ToResult();
if (result is not Valid<int> { Value: 22 }) throw new InvalidOperationException("Expected a valid age.");

var invalid = new Customer { Name = " ", Age = 12 }.Validate(policy);
if (invalid.Errors.Count != 2) throw new InvalidOperationException("Expected two field failures.");
Condition.Requires(new[] { "a", "b" }).ContainsAll(new[] { "b", "a" });
Condition.Requires(3).Evaluate(n => n > 0);
try
{
    Condition.WithExceptionOnFailure<DomainException>().Requires(0).IsGreaterThan(0);
    throw new InvalidOperationException("Expected a custom exception.");
}
catch (DomainException)
{
    Console.WriteLine("TIDS.Conditions smoke checks passed.");
}

internal sealed class DomainException(string message) : Exception(message);

[GenerateConditions]
internal sealed partial class Customer
{
    [NotNullOrWhiteSpace, MaxLength(100)]
    public string? Name { get; init; }

    [InRange(18, 120)]
    public int Age { get; init; }
}
