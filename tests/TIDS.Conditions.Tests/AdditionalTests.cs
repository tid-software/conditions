namespace TIDS.Conditions.Tests;

[TestClass]
public sealed class AdditionalTests
{
    [TestMethod]
    public void NumbersCollectionsAndTime()
    {
        Condition.Requires(-0.0).IsZero();
        Condition.Requires(-1m).IsNegative();
        Condition.Requires(42L).IsPositive();
        Assert.IsTrue(Condition.Check(double.NaN).IsPositive().IsFailed);
        Condition.Requires(FileAccess.ReadWrite).HasFlag(FileAccess.Read).IsDefined();
        Condition.Requires(DateTimeOffset.UnixEpoch).IsInPast(new Clock());
        Condition.Requires(new[] { 1, 2, 3 }).HasCount(3).HasUniqueElements().AllSatisfy(static (int i) => i > 0);
        Assert.IsTrue(Condition.Check(new[] { 1, 2, 1 }).HasUniqueElements().IsFailed);
        Assert.IsTrue(Condition.Check(new string?[] { "a", null }).ContainsNoNulls().IsFailed);
    }

    [TestMethod]
    public void TextAndIdentity()
    {
        var item = new object();
        Condition.Requires(item).IsSameAs(item).IsNotSameAs(new object()).IsNotDefault();
        Condition.Requires(0).IsDefault();
        Condition.Requires("user@example.org").IsEmailAddress();
        Condition.Requires("https://example.org").IsUrl();
        Condition.Requires(Guid.Empty.ToString()).IsGuid();
        Condition.Requires("abc").MatchesRegex(new System.Text.RegularExpressions.Regex("^[a-z]+$"));
        Assert.IsTrue(Condition.Check("file:///notes").IsUrl().IsFailed);
        Assert.IsTrue(Condition.Check("invalid").IsEmailAddress().IsFailed);
        Assert.AreEqual("value", Condition.Check("private literal").IsEmpty().ToResult().Error!.Field);
    }

    [TestMethod]
    public void ResultsPropagateTheFirstError()
    {
        var result = Condition.Check(1).IsPositive().ToResult()
            .Map(n => n + 1).Bind(n => Condition.Check(n).IsGreaterThan(1).ToResult());
        Assert.IsTrue(result.TryGetValue(out int number));
        Assert.AreEqual(2, number);
        var error = Condition.Check(0).IsPositive().ToResult();
        Assert.AreSame(error.Error, error.Map<int>(_ => throw new InvalidOperationException()).Error);
        Assert.AreSame(error.Error, error.Bind<int>(_ => throw new InvalidOperationException()).Error);
        Assert.ThrowsExactly<ArgumentException>(() => error.GetValueOrThrow());
    }

    [TestMethod]
    public void LaterCallsSeeChangesToACapturedVariable()
    {
        int limit = 3;
        System.Linq.Expressions.Expression<Func<int, bool>> rule = n => n < limit;
        Condition.Requires(2).Evaluate(rule);
        limit = 1;
        Assert.IsTrue(Condition.Check(2).Evaluate(rule).IsFailed);
        Assert.ThrowsExactly<InvalidOperationException>(() => Condition.CheckAll().Check(1, _ => default));
    }

    private sealed class Clock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddDays(1);
    }
}
