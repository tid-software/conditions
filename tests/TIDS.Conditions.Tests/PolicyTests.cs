using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace TIDS.Conditions.Tests;

[TestClass]
public sealed class PolicyTests
{
    [TestMethod]
    public void DefaultsDoNotChangeWhenBuildingALocalPolicy()
    {
        int age = 16;
        var builder = new ConditionConfiguration().UseResults();
        var local = builder.Create();
        var strict = builder.ThrowOnFailure().WithException(static message => new DomainException(message)).Create();
        var outcome = local.Validate(age).IsInRange(18, 120, "Invalid {0}", "age_limit").ToResult();

        Assert.IsTrue(outcome is ValidationFailure { Field: "age", Code: "age_limit", Message: "Invalid age" });
        Assert.ThrowsExactly<DomainException>(() => strict.Validate(age).IsInRange(18, 120));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => local.Requires(age).IsInRange(18, 120));
        Assert.ThrowsExactly<PostconditionException>(() => strict.Ensures(age).IsGreaterThan(17));
        Assert.IsTrue(strict.Check(age).IsGreaterThan(17).ToResult().IsFailure);
        Assert.AreEqual(nameof(age), Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => Condition.Requires(age).IsGreaterThan(17)).ParamName);
    }

    [TestMethod]
    public void NullSuccessAndDefaultAreDistinct()
    {
        string? name = null;
        var success = Condition.Check(name).IsNull().ToResult();
        Assert.IsTrue(success is Valid<string?> { Value: null });
        Assert.IsNull(success.GetValueOrThrow());
        Assert.IsTrue(success.Match(v => v is null, _ => false));
        Assert.ThrowsExactly<InvalidOperationException>(() => default(ValidationResult<int>).GetValueOrThrow());
        Assert.ThrowsExactly<InvalidOperationException>(() => default(ConditionValidator<int>).ToResult());
    }

    [TestMethod]
    public void RejectsOnlyOnceAndSkipsDependentWork()
    {
        var observer = new Observer();
        var policy = new ConditionConfiguration().WithObserver(observer).ContinueOnFailure().Create();
        var chain = policy.Validate<string?>(null, "name").IsNotNull()
            .Satisfies(static _ => throw new InvalidOperationException())
            .IsNotNullOrWhiteSpace();
        Assert.IsTrue(chain.ToResult().IsFailure);
        Assert.AreSame(chain.ToResult().Error, observer.Errors.Single());
        Assert.ThrowsExactly<OperationCanceledException>(() =>
            policy.Check(10).Satisfies(static _ => throw new OperationCanceledException()));
        Assert.HasCount(1, observer.Errors);
    }

    [TestMethod]
    public void CheckAllSeparatesFieldsAndSnapshotsReports()
    {
        var batch = Condition.CheckAll()
            .Check("", x => x.IsNotNullOrWhiteSpace().HasLength(3), "name")
            .Check(16, x => x.IsInRange(18, 120), "age");
        var snapshot = batch.ToResult();
        batch.Check(false, x => x.IsTrue(), "accepted");
        CollectionAssert.AreEqual(new[] { "name", "age" }, snapshot.Errors.Select(e => e.Field).ToArray());
        Assert.HasCount(3, batch.ToResult().Errors);
        var first = new ConditionConfiguration().StopOnFirstFailure().Create().CheckAll()
            .Check(false, x => x.IsTrue())
            .Check(3, _ => throw new InvalidOperationException())
            .ToResult();
        Assert.HasCount(1, first.Errors);
    }

    [TestMethod]
    public void GeneratedLogsAreStructuredAndDoNotIncludeValuesOrCallerExpressions()
    {
        var logger = new CaptureLogger();
        var conditions = new ConditionConfiguration().WithLogger(logger).UseResults().Create();
        conditions.Validate(18).IsInRange(18, 120);
        Assert.IsEmpty(logger.Entries);
        conditions.Validate("private-literal").IsEmpty("private-message").IsNull();
        Assert.ThrowsExactly<ArgumentException>(() => conditions.Requires(1).IsEqualTo(2));
        Assert.ThrowsExactly<PostconditionException>(() => conditions.Ensures(1).IsEqualTo(2));

        CollectionAssert.AreEqual(new[] { 1001, 1003, 1002 }, logger.Entries.Select(x => x.Id).ToArray());
        Assert.AreEqual(LogLevel.Error, logger.Entries.Last().Level);
        foreach (var e in logger.Entries)
        {
            Assert.IsTrue(e.Fields.ContainsKey("ErrorCode"));
            Assert.IsFalse(e.Fields.Values.Any(v => v?.ToString()?.Contains("private") == true));
        }
    }

    [TestMethod]
    public void ExplicitLoggingReturnsTheSameCase()
    {
        var logger = new CaptureLogger();
        var result = Condition.Check(0).IsGreaterThan(0).ToResult();
        Assert.AreSame(result.Error, result.LogFailure(logger).Error);
        var report = Condition.CheckAll().Check(0, x => x.IsGreaterThan(0)).ToResult();
        Assert.AreSame(report, report.LogFailure(logger));
        Assert.AreEqual(1004, logger.Entries.Last().Id);
        Assert.AreEqual(1, logger.Entries.Last().Fields["FailureCount"]);
    }

    [TestMethod]
    public void KeyedPoliciesAndApplicationLoggerRemainIndependent()
    {
        var logger = new CaptureLogger();
        using var provider = new ServiceCollection()
            .AddSingleton<ILogger<IConditions>>(logger)
            .AddConditions(c => c.UseResults().WithLogging())
            .AddConditions("domain", c => c.WithException<DomainException>())
            .BuildServiceProvider();
        var api = provider.GetRequiredService<IConditions>();
        var domain = provider.GetRequiredKeyedService<IConditions>("domain");
        Assert.AreSame(api, provider.GetRequiredService<IConditions>());
        Assert.IsTrue(api.Validate(0).IsGreaterThan(1).ToResult().IsFailure);
        Assert.ThrowsExactly<DomainException>(() => domain.Validate(0).IsGreaterThan(1));
        Assert.HasCount(1, logger.Entries);
    }

    private sealed class Observer : IValidationFailureObserver
    {
        public List<ValidationFailure> Errors { get; } = [];
        public void OnFailure(in ValidationFailure failure) => Errors.Add(failure);
    }

    private sealed class DomainException(string message) : Exception(message);

    private sealed class CaptureLogger : ILogger<IConditions>
    {
        public List<(int Id, LogLevel Level, Dictionary<string, object?> Fields)> Entries { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            var fields = (IEnumerable<KeyValuePair<string, object?>>)(object)state!;
            Entries.Add((id.Id, level, fields.ToDictionary()));
        }
    }
}
