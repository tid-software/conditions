using System.Collections;

namespace TIDS.Conditions.Tests;

[TestClass]
public sealed class RuleTests
{
    [TestMethod]
    public void FailedLengthReadsOnlyOneExtraElementAndDisposes()
    {
        var source = new OneShot<int>([1, 2, 3], 2);
        Assert.ThrowsExactly<PostconditionException>(() => Condition.Ensures(source).HasLength(1));
        Assert.AreEqual(2, source.Reads);
        Assert.IsTrue(source.Disposed);
        Condition.Requires(new OneShot<int>([1], 0)).IsLongerOrEqual(0);
        Condition.Requires(new[] { 1 }).IsShorterOrEqual(int.MaxValue);
        Assert.Contains("at least 1 element", Condition.Check(Array.Empty<int>()).IsNotShorterThan(1).ToResult().Error!.Message);
    }

    [TestMethod]
    public void FirstMatchStopsEvenWithManySourceItems()
    {
        var source = new OneShot<int>([1, 2, 3], 1);
        Condition.Requires(source).ContainsAny(new[] { 1 });
        Assert.AreEqual(1, source.Reads);
        Assert.IsTrue(source.Disposed);
        Condition.Requires(new OneShot<int>([1, 2, 3], 2)).ContainsAll(new[] { 2, 1, 1 });
    }

    [TestMethod]
    public void BothSidesCanBeSingleUseIncludingOnFailure()
    {
        var source = new OneShot<int>([3, 2, 1]);
        var candidates = new OneShot<int>([2, 3, 4]);
        Assert.IsTrue(Condition.Check(source).ContainsAll(candidates).ToResult().IsFailure);
        Assert.IsTrue(source.Disposed && candidates.Disposed);
        Condition.Requires(new OneShot<int>([3, 1])).ContainsAny(new OneShot<int>([2, 1, 3], 2));
        Condition.Requires(new string?[] { null, "a" }).ContainsAll(new string?[] { null, "a", null });
    }

    [TestMethod]
    public void UntypedMembershipUsesEquality()
    {
        object a = new(), b = new();
        IEnumerable list = new ArrayList { a, b };
        Condition.Ensures(list).Contains(b).DoesNotContain(new object());
        Condition.Ensures(new[] { a, b }).Contains(b);
        IEnumerable once = new OneShot<int>([1, 2, 3], 1);
        Condition.Requires(once).ContainsAny(once);
    }

    [TestMethod]
    public void MessagesNeverFormatArbitraryInputs()
    {
        var invalid = Condition.Check(new Unprintable(), "model").Evaluate(false).ToResult();
        Assert.AreEqual("invalid", invalid.Error!.Code);
        string secret = "example-private-input";
        var error = Assert.ThrowsExactly<ArgumentException>(() => Condition.Requires(secret, "token").Evaluate(false, "Invalid token."));
        Assert.DoesNotContain(secret, error.Message);
        Assert.AreEqual("type", Assert.ThrowsExactly<ArgumentNullException>(() => Condition.Check(1).IsOfType(null!)).ParamName);
    }

    [TestMethod]
    public void TextComparisonAndFloatingPointEdgeCases()
    {
        Condition.Requires("Alpha").Contains("ALP", StringComparison.OrdinalIgnoreCase).DoesNotContain("X");
        Condition.Requires(double.NaN).IsEqualTo(double.NaN);
        Condition.Requires<double?>(double.NaN).IsEqualTo(double.NaN);
        Assert.AreEqual("Must be NaN.", Condition.Check(1d).IsNaN().ToResult().Error!.Message);
        Assert.AreEqual("Must not be NaN.", Condition.Check(float.NaN).IsNotNaN().ToResult().Error!.Message);
        Assert.IsTrue(Condition.Check(double.PositiveInfinity).IsFinite().ToResult().IsFailure);
    }

    private sealed class Unprintable
    {
        public override string ToString() => throw new InvalidOperationException("Do not format values.");
    }

    private sealed class OneShot<T>(T[] values, int maxReads = int.MaxValue) : IEnumerable<T>
    {
        private bool opened;
        public int Reads { get; private set; }
        public bool Disposed { get; private set; }

        public IEnumerator<T> GetEnumerator()
        {
            if (opened) throw new InvalidOperationException("Sequence was opened twice.");
            opened = true;
            try
            {
                foreach (var item in values)
                {
                    if (++Reads > maxReads) throw new InvalidOperationException("Read past decision point.");
                    yield return item;
                }
            }
            finally
            {
                Disposed = true;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
