using System.Reflection;
using System.Runtime.Versioning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TIDS.Conditions;
using TIDS.Conditions.Generation;

var target = AppContext.TargetFrameworkName ?? throw new InvalidOperationException("Missing application target.");
VerifyTarget(typeof(ConditionLogging), target);
VerifyTarget(typeof(TIDS.Conditions.ServiceCollectionExtensions), target);
#if NET10_0
VerifyTarget(typeof(Condition), ".NETStandard,Version=v2.0");
#else
VerifyTarget(typeof(Condition), target);
#endif

Condition.Requires("ABC").Contains("a", StringComparison.OrdinalIgnoreCase);

var logger = new SmokeLogger();
using var provider = new ServiceCollection()
    .AddSingleton<ILogger<IConditions>>(logger)
    .AddConditions(options => options.UseResults().WithLogging())
    .AddConditions("strict", options => options.ThrowOnFailure())
    .BuildServiceProvider();

int age = 15;
var local = provider.GetRequiredService<IConditions>();
var result = local.Validate(age).IsInRange(18, 120).ToResult();
if (result.Error is not { Code: "out_of_range", Field: "age" } || !logger.Events.SequenceEqual([1001]))
    throw new InvalidOperationException("Expected one logged age failure.");

var strict = provider.GetRequiredKeyedService<IConditions>("strict");
try
{
    strict.Validate(age).IsInRange(18, 120);
    throw new InvalidOperationException("The keyed policy did not throw.");
}
catch (ArgumentOutOfRangeException error) when (error.ParamName == nameof(age))
{
    if (logger.Events.Count != 1) throw new InvalidOperationException("The keyed policy used the default logger.");
}

if (new Model { Age = age }.Validate(local).IsSuccess || !logger.Events.SequenceEqual([1001, 1001]))
    throw new InvalidOperationException("Expected generated validation to report the age through the same policy.");

#if NET11_0_OR_GREATER
if (local.Validate(42).IsPositive().ToResult() is not Valid<int> { Value: 42 })
    throw new InvalidOperationException("A valid age was rejected.");
#endif

static void VerifyTarget(Type type, string expected)
{
    var assembly = type.Assembly;
    var actual = assembly.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName;
    Console.WriteLine($"{assembly.GetName().Name} loaded {actual}");
    if (actual != expected) throw new InvalidOperationException($"Expected {expected} for {type.Name}.");
}

internal sealed class SmokeLogger : ILogger<IConditions>
{
    public List<int> Events { get; } = [];
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => true;
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter) => Events.Add(id.Id);
}

[GenerateConditions]
internal partial class Model
{
    [InRange(18, 120)]
    public int Age { get; init; }
}
