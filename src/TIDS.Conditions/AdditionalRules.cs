using System.Collections;

namespace TIDS.Conditions;

public static partial class ValidatorExtensions
{
    /// <summary>Checks object identity, including two null references.</summary>
    public static ConditionValidator<T> IsSameAs<T>(this ConditionValidator<T> check, T other, string? message = null) where T : class? =>
        check.IsFailed || ReferenceEquals(check.Value, other) ? check : check.Fail("identity", message ?? "Must be the same instance.");

    /// <summary>Rejects the same object reference.</summary>
    public static ConditionValidator<T> IsNotSameAs<T>(this ConditionValidator<T> check, T other, string? message = null) where T : class? =>
        check.IsFailed || !ReferenceEquals(check.Value, other) ? check : check.Fail("same_instance", message ?? "Must be a different instance.");

    /// <summary>Requires the default value of the input type.</summary>
    public static ConditionValidator<T> IsDefault<T>(this ConditionValidator<T> check, string? message = null) =>
        check.IsEqualTo(default!, message ?? "Must be the default value.");

    /// <summary>Rejects the default value of the input type.</summary>
    public static ConditionValidator<T> IsNotDefault<T>(this ConditionValidator<T> check, string? message = null) =>
        check.IsNotEqualTo(default!, message ?? "Must not be the default value.");

    /// <summary>Requires the specified number of elements.</summary>
    public static ConditionValidator<T> HasCount<T>(this ConditionValidator<T> check, int count, string? message = null)
        where T : IEnumerable? => check.HasLength(count, message);

    /// <summary>Rejects a missing sequence or a null element.</summary>
    public static ConditionValidator<T> ContainsNoNulls<T>(this ConditionValidator<T> check, string? message = null)
        where T : IEnumerable?
    {
        if (check.IsFailed) return check;
        if (check.Value is null) return check.Fail("required", message ?? "A sequence is required.");
        foreach (object? item in check.Value)
            if (item is null) return check.Fail("null_element", message ?? "Elements must not be null.");

        return check;
    }

    /// <summary>Rejects a missing sequence or a repeated value using object equality.</summary>
    public static ConditionValidator<T> HasUniqueElements<T>(this ConditionValidator<T> check, string? message = null)
        where T : IEnumerable?
    {
        if (check.IsFailed) return check;
        if (check.Value is null) return check.Fail("required", message ?? "A sequence is required.");
        var seen = new HashSet<object?>();
        foreach (object? item in check.Value)
            if (!seen.Add(item)) return check.Fail("duplicate", message ?? "Elements must be unique.");

        return check;
    }

    /// <summary>Checks each item until the first failure. Use an explicitly typed predicate.</summary>
    public static ConditionValidator<T> AllSatisfy<T, TElement>(this ConditionValidator<T> check,
        Func<TElement, bool> predicate, string? message = null) where T : IEnumerable<TElement>? =>
        check.IsFailed || (check.Value is not null && check.Value.All(predicate))
            ? check : check.Fail("invalid_element", message ?? "An element failed validation.");

    /// <summary>Requires a declared enum value. Unnamed flag combinations are rejected.</summary>
    public static ConditionValidator<T> IsDefined<T>(this ConditionValidator<T> check, string? message = null)
        where T : struct, Enum =>
        check.IsFailed || Enum.IsDefined(typeof(T), check.Value) ? check : check.Fail("undefined", message ?? "Must be a declared value.");

    /// <summary>Requires every bit in the supplied flag mask.</summary>
    public static ConditionValidator<T> HasFlag<T>(this ConditionValidator<T> check, T flag, string? message = null)
        where T : struct, Enum =>
        check.IsFailed || check.Value.HasFlag(flag) ? check : check.Fail("flag", message ?? "Required flags are missing.");

    /// <summary>Checks an absolute HTTP or HTTPS URL without performing a network request.</summary>
    public static ConditionValidator<T> IsUrl<T>(this ConditionValidator<T> check, string? message = null)
        where T : IEnumerable<char>? =>
        check.IsFailed || (Uri.TryCreate(AsString(check.Value), UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
            ? check : check.Fail("url", message ?? "Must be an HTTP or HTTPS URL.");

#if NET11_0_OR_GREATER
    /// <summary>Checks a single mail address without a display name. Does not verify delivery.</summary>
    public static ConditionValidator<T> IsEmailAddress<T>(this ConditionValidator<T> check, string? message = null)
        where T : IEnumerable<char>?
    {
        if (check.IsFailed) return check;
        var text = AsString(check.Value);
        return System.Net.Mail.MailAddress.TryCreate(text, out var address) && address.Address == text
            ? check : check.Fail("email", message ?? "Must be an email address.");
    }

    /// <summary>Requires a number strictly greater than zero.</summary>
    public static ConditionValidator<T> IsPositive<T>(this ConditionValidator<T> check, string? message = null)
        where T : System.Numerics.INumber<T> =>
        check.IsFailed || check.Value > T.Zero ? check : check.Fail("positive", message ?? "Must be positive.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Requires a number strictly less than zero.</summary>
    public static ConditionValidator<T> IsNegative<T>(this ConditionValidator<T> check, string? message = null)
        where T : System.Numerics.INumber<T> =>
        check.IsFailed || check.Value < T.Zero ? check : check.Fail("negative", message ?? "Must be negative.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Requires numeric zero, including signed zero.</summary>
    public static ConditionValidator<T> IsZero<T>(this ConditionValidator<T> check, string? message = null)
        where T : System.Numerics.INumber<T> =>
        check.IsFailed || T.IsZero(check.Value) ? check : check.Fail("zero", message ?? "Must be zero.");

    /// <summary>Requires an instant before the supplied reference time.</summary>
    public static ConditionValidator<DateTimeOffset> IsBefore(this ConditionValidator<DateTimeOffset> check, DateTimeOffset time, string? message = null) =>
        check.IsLessThan(time, message ?? "Must be earlier than the reference time.");

    /// <summary>Requires an instant after the supplied reference time.</summary>
    public static ConditionValidator<DateTimeOffset> IsAfter(this ConditionValidator<DateTimeOffset> check, DateTimeOffset time, string? message = null) =>
        check.IsGreaterThan(time, message ?? "Must be later than the reference time.");

    /// <summary>Checks a past instant against an optional clock.</summary>
    public static ConditionValidator<DateTimeOffset> IsInPast(this ConditionValidator<DateTimeOffset> check, TimeProvider? clock = null) =>
        check.IsFailed ? check : check.IsBefore((clock ?? TimeProvider.System).GetUtcNow());

    /// <summary>Checks a future instant against an optional clock.</summary>
    public static ConditionValidator<DateTimeOffset> IsInFuture(this ConditionValidator<DateTimeOffset> check, TimeProvider? clock = null) =>
        check.IsFailed ? check : check.IsAfter((clock ?? TimeProvider.System).GetUtcNow());
#endif
}
