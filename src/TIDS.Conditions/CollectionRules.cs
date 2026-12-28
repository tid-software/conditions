using System.Collections;

namespace TIDS.Conditions;

public static partial class ValidatorExtensions
{
    /// <summary>Requires an empty string. For other sequences null counts as empty.</summary>
    public static ConditionValidator<T> IsEmpty<T>(this ConditionValidator<T> check, string? message = null) where T : IEnumerable?
    {
        if (check.IsFailed) return check;
        if ((typeof(T) == typeof(string) && check.Value is null) || CountUpTo(check.Value, 1) > 0)
            return check.Fail("empty", message ?? "Must be empty.");

        return check;
    }

    /// <summary>Rejects an empty string. For other sequences rejects both null and empty.</summary>
    public static ConditionValidator<T> IsNotEmpty<T>(this ConditionValidator<T> check, string? message = null) where T : IEnumerable? =>
        check.IsFailed || (typeof(T) == typeof(string) && check.Value is null)
            ? check : check.IsLongerThan(0, message ?? "Must not be empty.");

    // Read only as far as the comparison requires. Never reopen the sequence to format a failure.
    private static long CountUpTo(IEnumerable? sequence, long limit)
    {
        if (limit <= 0 || sequence is null) return 0;
        if (sequence is string text) return text.Length;
        if (sequence is ICollection collection) return collection.Count;

        var cursor = sequence.GetEnumerator();
        try
        {
            long count = 0;
            while (count < limit && cursor.MoveNext()) count++;
            return count;
        }
        finally
        {
            (cursor as IDisposable)?.Dispose();
        }
    }

    /// <summary>Must have exactly the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> HasLength<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length + 1L) == length
            ? check : check.Fail("length", message ?? $"Must have exactly {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must not have exactly the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> DoesNotHaveLength<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length + 1L) != length
            ? check : check.Fail("not_length", message ?? $"Must not have exactly {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must have fewer than the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> IsShorterThan<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length) < length
            ? check : check.Fail("shorter_than", message ?? $"Must have fewer than {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must have at least the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> IsNotShorterThan<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length) >= length
            ? check : check.Fail("not_shorter_than", message ?? $"Must have at least {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must have at most the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> IsShorterOrEqual<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length + 1L) <= length
            ? check : check.Fail("at_most", message ?? $"Must have at most {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must have more than the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> IsNotShorterOrEqual<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length + 1L) > length
            ? check : check.Fail("not_at_most", message ?? $"Must have more than {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must have more than the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> IsLongerThan<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length + 1L) > length
            ? check : check.Fail("longer_than", message ?? $"Must have more than {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must have at most the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> IsNotLongerThan<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length + 1L) <= length
            ? check : check.Fail("not_longer_than", message ?? $"Must have at most {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must have at least the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> IsLongerOrEqual<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length) >= length
            ? check : check.Fail("at_least", message ?? $"Must have at least {length} {(length == 1 ? "element" : "elements")}.");

    /// <summary>Must have fewer than the specified number of elements. Null has length zero.</summary>
    public static ConditionValidator<T> IsNotLongerOrEqual<T>(this ConditionValidator<T> check, int length, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || CountUpTo(check.Value, length) < length
            ? check : check.Fail("not_at_least", message ?? $"Must have fewer than {length} {(length == 1 ? "element" : "elements")}.");
}
