# TIDS.Conditions

Fluent argument guards, postconditions and non-throwing validation for .NET. Pick a failure policy once per service, or call the static API directly. The core has no third-party runtime dependencies.

```csharp
using TIDS.Conditions;

Condition.Requires(name).IsNotNullOrWhiteSpace().IsShorterOrEqual(100);
Condition.Ensures(total).IsGreaterOrEqual(0m);

var result = Condition.Check(age)
    .IsInRange(18, 120, message: "Age must be 18 to 120.", errorCode: "age_limit")
    .ToResult();

return result.Match(
    accepted => $"Accepted age {accepted}",
    failure => $"{failure.Field}: {failure.Message}");
```

TIDS.Conditions is an independent continuation of [CuttingEdge.Conditions](https://github.com/mgnz/cuttingedge.conditions/tree/f230c78f014cc8c51a50373a3129537ea3bca16b) by S. van Deursen and its contributors. The rule vocabulary and compatibility tests come from that project. TID Software rewrote the validation engine around immutable chains, local policies, typed outcomes and compile-time tooling. See [migration notes](#moving-from-cuttingedgeconditions) and the [MIT licence](LICENSE).

## Choose an entry point

| Call | On the first failed rule |
| --- | --- |
| `Condition.Requires(value)` | Throws an argument exception immediately |
| `Condition.Ensures(value)` | Throws `PostconditionException` immediately |
| `Condition.Check(value)` | Captures the failure for `.ToResult()` |
| `conditions.Validate(value)` | Applies the local policy, throwing by default |
| `Condition.CheckAll()` | Returns a batch for independent fields |

Each chain stops on its first failed rule. Keep the returned chain when composing checks. Use `.Satisfies(static value => ...)` to defer a predicate. C# evaluates a boolean argument before calling `.Evaluate(bool)`. Exceptions thrown by your predicate, enumerator or observer propagate.

## Packages

Use the same package IDs on .NET 10 and .NET 11. NuGet selects the appropriate build when you restore. You can upgrade the application framework without renaming any package references.

| Package | Purpose | .NET 10 | .NET 11 |
| --- | --- | --- | --- |
| `TIDS.Conditions` | Guards, results and policies | `netstandard2.0` with a portable result | `net11.0` with a C# union |
| `TIDS.Conditions.Logging` | Source-generated Microsoft `ILogger` events | `net10.0` | `net11.0` |
| `TIDS.Conditions.DependencyInjection` | Default and keyed policies with opt-in host logging | `net10.0` | `net11.0` |
| `TIDS.Conditions.Generators` | Optional validation for partial models | Roslyn 5.0+ | Roslyn 5.0+ |
| `TIDS.Conditions.Analyzers` | Optional diagnostics for inconsistent rules | Roslyn 5.0+ | Roslyn 5.0+ |

The core also supports other .NET Standard 2.0 consumers. The generator and analyzer run in the compiler. They share the core's version. Logging and DI follow it by default and can release independently. See the [versioning policy](https://github.com/tid-software/conditions/blob/master/eng/Versioning.md).

Build the packages from source using the [verification commands](#build-and-verify). To use a local build from another directory, replace the feed path below with your absolute path.

```sh
dotnet add package TIDS.Conditions --source /path/to/conditions/artifacts/packages
```

## Configure an instance

```csharp
var conditions = new ConditionConfiguration()
    .UseResults()
    .WithLogger(logger)
    .Create();

var result = conditions.Validate(age).IsInRange(18, 120).ToResult();
```

The builder is mutable. Each `Create()` snapshots its settings. Reuse instances across threads with thread-safe observers and factories. The static API has no mutable global configuration.

- `ThrowOnFailure()` selects throwing validation. Supply a factory such as `.WithException(static message => new DomainException(message))` to customise the exception for Requires and throwing Validate calls.
- `UseResults()` returns a chain that captures a failure. `ContinueOnFailure()` allows an observer-only call where the caller discards the result. Both let the next independent validation run.
- `Requires`, `Ensures` and `Check` keep their explicit behaviour under every policy.
- `WithObserver(...)` registers an `IValidationFailureObserver`. Observers run in registration order before a validation exception is thrown.

On .NET 11, `ValidationResult<T>` is a C# union. A successful null lives inside `Valid<T>`. A default-initialised result has no case. On both targets you can use `Match`, `TryGetValue`, `Map`, `Bind`, `GetValueOrThrow`, `IsSuccess`, `IsFailure` and `Error`.

```csharp
return result switch
{
    Valid<int> valid => $"Age {valid.Value}",
    ValidationFailure error => error.Message,
    null => throw new InvalidOperationException("Uninitialised result.")
};
```

### Multiple fields

```csharp
var report = Condition.CheckAll()
    .Check(request.Name, name => name.IsNotNullOrWhiteSpace().IsShorterOrEqual(100), "name")
    .Check(request.Age, age => age.IsInRange(18, 120), "age")
    .ToResult();

foreach (var error in report.Errors)
    Console.WriteLine($"{error.Field}: {error.Code}");
```

Use a new batch per operation. A batch collects one failure per field in order. Configure `.StopOnFirstFailure()` to skip subsequent rule delegates or `.CollectAllFailures()` for the default. Field arguments are evaluated by C# before the delegate runs.

### Logging and dependency injection

Use `WithLogger(ILogger)` to supply an application logger, including an `ILogger<T>`. The host owns filtering, scopes, providers, sinks and disposal. The logging extension emits the rule code only. Neither values, caller expressions nor custom messages are sent to the logger. Use stable, non-sensitive error codes. Pass a safe public field name when exposing a validation failure to clients.

```csharp
builder.Services.AddConditions(options => options.UseResults().WithLogging());
builder.Services.AddConditions("domain", options => options.ThrowOnFailure());
```

Inject `IConditions` or use `[FromKeyedServices("domain")] IConditions conditions`. The DI adapter resolves the host's `ILogger<IConditions>` only when requested.

On .NET 10, NuGet restores Microsoft's logging and DI abstraction packages as needed. Keep nuget.org available alongside the local feed when testing those integrations. On .NET 11, the shared framework supplies both abstractions. Your application chooses the logging provider and DI container.

For a single operation use `result.LogFailure(logger)` or `report.LogFailure(logger)`. A configured logger already observes each failure, so use just one path to avoid duplicate events. IDs 1001, 1002 and 1003 identify validation, postcondition and precondition failures. Explicit report logging emits event 1004 with the failure count.

## Compile-time validation

Reference the core and the generator. Mark a top-level, non-generic partial class or record with `[GenerateConditions]`.

```csharp
using TIDS.Conditions.Generation;

[GenerateConditions]
public partial class Customer
{
    [NotNullOrWhiteSpace, MaxLength(100)]
    public string? Name { get; init; }

    [InRange(18, 120)]
    public int Age { get; init; }
}
```

Call `customer.Validate()` or `customer.Validate(conditions)` for a `ValidationReport`. The generator supports `[NotNull]`, string checks and inclusive integer ranges. It emits direct field checks and reports unsupported declarations as TIDS100. The separate analyzer detects reversed constant bounds (TIDS001), contradictory adjacent checks (TIDS002) and redundant null checks (TIDS003).

## Moving from CuttingEdge.Conditions

Change the namespace and package reference to `TIDS.Conditions`. Recompile callers. This is a source migration, with some intentional differences.

- `ConditionValidator<T>` is a readonly struct. Replace subclasses with extension methods returning the updated chain. Check `IsFailed` before doing work, then return `check.Fail(code, message)` for a custom rejection.
- Common rule names are preserved. Caller expressions supply default field names. Complex expressions fall back to `value` on failure. Messages omit actual values and arbitrary object formatting. Use `{0}` in a custom message to insert the field name.
- Equality uses the default equality comparer, including for NaN and nullable NaN. Ordering uses the default comparer. Range endpoints are inclusive. String prefix and suffix checks retain current-culture defaults. Substring checks use ordinal comparison by default.
- For compatibility, a null sequence has length zero. A null string satisfies `IsNotEmpty()` but fails `IsNotNullOrEmpty()`. Use an explicit null check when null is invalid.
- Membership uses default equality even for collections with a custom comparer. Each sequence rule consumes its inputs at most once and never reopens them for diagnostics. Separate chained rules still read the input independently. For multiple checks on a one-shot source, materialise it first. Use finite candidate collections for unbounded source streams.
- Prefer `Satisfies` to expression-tree `Evaluate`. Use factory-based exceptions for trimming across runtimes. The .NET 11 build also preserves the public constructor used by `WithExceptionOnFailure<TException>()`.
- Generic math, mail address checks and clock-aware time rules use .NET 11 APIs. The portable result exposes the active case through `Value` and the same result helpers.

## Build and verify

Use the SDK in [global.json](global.json), a .NET 10 runtime and a native toolchain for AOT. Run from the repository root. Clear the ignored `artifacts/consumer-cache` before testing a rebuild of the same package version.

```sh
dotnet build TIDS.Conditions.slnx -c Release
dotnet test --solution TIDS.Conditions.slnx -c Release --no-build
dotnet pack TIDS.Conditions.slnx -c Release --no-build -o artifacts/packages
dotnet run --project eng/PackageSmoke -c Release -f net10.0
dotnet run --project eng/PackageSmoke -c Release -f net11.0
dotnet publish samples/TIDS.Conditions.NativeAot -c Release -r linux-x64 -o artifacts/native
./artifacts/native/TIDS.Conditions.NativeAot
```

The [package smoke test](eng/PackageSmoke/Program.cs) consumes all five packages from the local feed on each runtime. It checks which assemblies loaded, captures a logged failure, exercises a keyed throwing policy and validates a generated model.

The [Native AOT example](samples/TIDS.Conditions.NativeAot/Program.cs) exercises logging, generated model checks, a union and a custom exception. [BenchmarkDotNet cases](benchmarks/TIDS.Conditions.Benchmarks/Program.cs) cover successful guards, failed results and sequence searches. The benchmark project pins a BenchmarkDotNet preview for .NET 11 support. Run the cases with `dotnet run -c Release --project benchmarks/TIDS.Conditions.Benchmarks -- --filter '*'`. Append `--job Dry` to check execution without collecting representative measurements.

The compatibility suite ports 1,373 behavioural tests from the upstream snapshot. Old harness, resource and formatter-serialization tests are excluded. The separate tests cover TIDS policies, observers, source generation, compiler diagnostics and one-shot inputs.
