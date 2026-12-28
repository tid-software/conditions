using System.Text.RegularExpressions;

namespace TIDS.Conditions;

public static partial class ValidatorExtensions
{
    /// <summary>Requires a missing or empty string.</summary>
    public static ConditionValidator<T> IsNullOrEmpty<T>(this ConditionValidator<T> check, string? message = null)
        where T : IEnumerable<char>? =>
        check.IsFailed || IsEmptyText(check.Value) ? check : check.Fail("null_or_empty", message ?? "Must be null or empty.");

    /// <summary>Requires at least one character.</summary>
    public static ConditionValidator<T> IsNotNullOrEmpty<T>(this ConditionValidator<T> check, string? message = null)
        where T : IEnumerable<char>? =>
        check.IsFailed || !IsEmptyText(check.Value) ? check : check.Fail("required", message ?? "A non-empty string is required.");

    /// <summary>Requires a missing, empty or whitespace-only string.</summary>
    public static ConditionValidator<T> IsNullOrWhiteSpace<T>(this ConditionValidator<T> check, string? message = null)
        where T : IEnumerable<char>? =>
        check.IsFailed || IsBlank(check.Value) ? check : check.Fail("blank", message ?? "Must be blank.");

    /// <summary>Requires at least one non-whitespace character.</summary>
    public static ConditionValidator<T> IsNotNullOrWhiteSpace<T>(this ConditionValidator<T> check,
        string? message = null, string errorCode = "required")
        where T : IEnumerable<char>? =>
        check.IsFailed || !IsBlank(check.Value) ? check : check.Fail(errorCode, message ?? "A non-blank string is required.");

    /// <summary>Checks a caller-provided regular expression, including source-generated expressions.</summary>
    public static ConditionValidator<T> MatchesRegex<T>(this ConditionValidator<T> check, Regex regex, string? message = null)
        where T : IEnumerable<char>? =>
        check.IsFailed || (check.Value is not null && regex.IsMatch(AsString(check.Value)!))
            ? check : check.Fail("pattern", message ?? "Must match the required pattern.");

    /// <summary>Requires a GUID string.</summary>
    public static ConditionValidator<T> IsGuid<T>(this ConditionValidator<T> check, string? message = null)
        where T : IEnumerable<char>? =>
        check.IsFailed || Guid.TryParse(AsString(check.Value), out _) ? check : check.Fail("guid", message ?? "Must be a GUID.");

    /// <summary>Must start with the specified text. Uses StringComparison.CurrentCulture.</summary>
    public static ConditionValidator<T> StartsWith<T>(this ConditionValidator<T> check, string? value, string? message = null)
        where T : IEnumerable<char>? =>
        check.StartsWith(value, StringComparison.CurrentCulture, message);

    /// <summary>Must start with the specified text. Two nulls count as a match.</summary>
    public static ConditionValidator<T> StartsWith<T>(this ConditionValidator<T> check,
        string? value, StringComparison comparison, string? message = null)
        where T : IEnumerable<char>?
    {
        if (check.IsFailed) return check;
        var text = AsString(check.Value);
        bool matches = text is null ? value is null : value is not null && text.StartsWith(value, comparison);
        return matches ? check : check.Fail("prefix", message ?? "Must start with the specified text.");
    }

    /// <summary>Must not start with the specified text. Uses StringComparison.CurrentCulture.</summary>
    public static ConditionValidator<T> DoesNotStartWith<T>(this ConditionValidator<T> check, string? value, string? message = null)
        where T : IEnumerable<char>? =>
        check.DoesNotStartWith(value, StringComparison.CurrentCulture, message);

    /// <summary>Must not start with the specified text. Two nulls count as a match.</summary>
    public static ConditionValidator<T> DoesNotStartWith<T>(this ConditionValidator<T> check,
        string? value, StringComparison comparison, string? message = null)
        where T : IEnumerable<char>?
    {
        if (check.IsFailed) return check;
        var text = AsString(check.Value);
        bool matches = text is null ? value is null : value is not null && text.StartsWith(value, comparison);
        return !matches ? check : check.Fail("excluded_prefix", message ?? "Must not start with the specified text.");
    }

    /// <summary>Must end with the specified text. Uses StringComparison.CurrentCulture.</summary>
    public static ConditionValidator<T> EndsWith<T>(this ConditionValidator<T> check, string? value, string? message = null)
        where T : IEnumerable<char>? =>
        check.EndsWith(value, StringComparison.CurrentCulture, message);

    /// <summary>Must end with the specified text. Two nulls count as a match.</summary>
    public static ConditionValidator<T> EndsWith<T>(this ConditionValidator<T> check,
        string? value, StringComparison comparison, string? message = null)
        where T : IEnumerable<char>?
    {
        if (check.IsFailed) return check;
        var text = AsString(check.Value);
        bool matches = text is null ? value is null : value is not null && text.EndsWith(value, comparison);
        return matches ? check : check.Fail("suffix", message ?? "Must end with the specified text.");
    }

    /// <summary>Must not end with the specified text. Uses StringComparison.CurrentCulture.</summary>
    public static ConditionValidator<T> DoesNotEndWith<T>(this ConditionValidator<T> check, string? value, string? message = null)
        where T : IEnumerable<char>? =>
        check.DoesNotEndWith(value, StringComparison.CurrentCulture, message);

    /// <summary>Must not end with the specified text. Two nulls count as a match.</summary>
    public static ConditionValidator<T> DoesNotEndWith<T>(this ConditionValidator<T> check,
        string? value, StringComparison comparison, string? message = null)
        where T : IEnumerable<char>?
    {
        if (check.IsFailed) return check;
        var text = AsString(check.Value);
        bool matches = text is null ? value is null : value is not null && text.EndsWith(value, comparison);
        return !matches ? check : check.Fail("excluded_suffix", message ?? "Must not end with the specified text.");
    }

    /// <summary>Must contain the specified text. Uses StringComparison.Ordinal.</summary>
    public static ConditionValidator<T> Contains<T>(this ConditionValidator<T> check, string? value, string? message = null)
        where T : IEnumerable<char>? =>
        check.Contains(value, StringComparison.Ordinal, message);

    /// <summary>Must contain the specified text. Two nulls count as a match.</summary>
    public static ConditionValidator<T> Contains<T>(this ConditionValidator<T> check,
        string? value, StringComparison comparison, string? message = null)
        where T : IEnumerable<char>?
    {
        if (check.IsFailed) return check;
        var text = AsString(check.Value);
        bool matches = text is null ? value is null : value is not null && text.IndexOf(value, comparison) >= 0;
        return matches ? check : check.Fail("substring", message ?? "Must contain the specified text.");
    }

    /// <summary>Must not contain the specified text. Uses StringComparison.Ordinal.</summary>
    public static ConditionValidator<T> DoesNotContain<T>(this ConditionValidator<T> check, string? value, string? message = null)
        where T : IEnumerable<char>? =>
        check.DoesNotContain(value, StringComparison.Ordinal, message);

    /// <summary>Must not contain the specified text. Two nulls count as a match.</summary>
    public static ConditionValidator<T> DoesNotContain<T>(this ConditionValidator<T> check,
        string? value, StringComparison comparison, string? message = null)
        where T : IEnumerable<char>?
    {
        if (check.IsFailed) return check;
        var text = AsString(check.Value);
        bool matches = text is null ? value is null : value is not null && text.IndexOf(value, comparison) >= 0;
        return !matches ? check : check.Fail("excluded_substring", message ?? "Must not contain the specified text.");
    }

    private static bool IsEmptyText(IEnumerable<char>? text) =>
        text is string s ? s.Length == 0 : text is null || !text.Any();

    private static bool IsBlank(IEnumerable<char>? text) =>
        text is string s ? string.IsNullOrWhiteSpace(s) : text is null || text.All(char.IsWhiteSpace);

    private static string? AsString(IEnumerable<char>? text) => text switch
    {
        null => null,
        string s => s,
        char[] chars => new string(chars),
        _ => new string(text.ToArray())
    };
}
