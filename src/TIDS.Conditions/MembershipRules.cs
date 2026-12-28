using System.Collections;

namespace TIDS.Conditions;

public static partial class ValidatorExtensions
{
    /// <summary>Must contain the specified element. Uses default equality.</summary>
    public static ConditionValidator<T> Contains<T, TElement>(this ConditionValidator<T> check, TElement value, string? message = null)
        where T : IEnumerable<TElement>? =>
        check.IsFailed || ContainsValue<TElement>(check.Value, value)
            ? check : check.Fail("missing_element", message ?? "Must contain the specified element.");

    /// <summary>Must contain the specified element. Uses default equality.</summary>
    public static ConditionValidator<T> Contains<T>(this ConditionValidator<T> check, object? value, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || ContainsValue<object?>(check.Value?.Cast<object?>(), value)
            ? check : check.Fail("missing_element", message ?? "Must contain the specified element.");

    /// <summary>Must not contain the specified element. Uses default equality.</summary>
    public static ConditionValidator<T> DoesNotContain<T, TElement>(this ConditionValidator<T> check, TElement value, string? message = null)
        where T : IEnumerable<TElement>? =>
        check.IsFailed || !ContainsValue<TElement>(check.Value, value)
            ? check : check.Fail("excluded_element", message ?? "Must not contain the specified element.");

    /// <summary>Must not contain the specified element. Uses default equality.</summary>
    public static ConditionValidator<T> DoesNotContain<T>(this ConditionValidator<T> check, object? value, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || !ContainsValue<object?>(check.Value?.Cast<object?>(), value)
            ? check : check.Fail("excluded_element", message ?? "Must not contain the specified element.");

    /// <summary>Must contain any of the specified elements. Uses default equality.</summary>
    public static ConditionValidator<T> ContainsAny<T, TElement>(this ConditionValidator<T> check, IEnumerable<TElement>? values, string? message = null)
        where T : IEnumerable<TElement>? =>
        check.IsFailed || MatchesSet<TElement>(check.Value, values, all: false)
            ? check : check.Fail("missing_any", message ?? "Must contain any of the specified elements.");

    /// <summary>Must contain any of the specified elements. Uses default equality.</summary>
    public static ConditionValidator<T> ContainsAny<T>(this ConditionValidator<T> check, IEnumerable? values, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || MatchesUntypedSet(check.Value, values, all: false)
            ? check : check.Fail("missing_any", message ?? "Must contain any of the specified elements.");

    /// <summary>Must not contain any of the specified elements. Uses default equality.</summary>
    public static ConditionValidator<T> DoesNotContainAny<T, TElement>(this ConditionValidator<T> check, IEnumerable<TElement>? values, string? message = null)
        where T : IEnumerable<TElement>? =>
        check.IsFailed || !MatchesSet<TElement>(check.Value, values, all: false)
            ? check : check.Fail("excluded_any", message ?? "Must not contain any of the specified elements.");

    /// <summary>Must not contain any of the specified elements. Uses default equality.</summary>
    public static ConditionValidator<T> DoesNotContainAny<T>(this ConditionValidator<T> check, IEnumerable? values, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || !MatchesUntypedSet(check.Value, values, all: false)
            ? check : check.Fail("excluded_any", message ?? "Must not contain any of the specified elements.");

    /// <summary>Must contain all of the specified elements. Uses default equality.</summary>
    public static ConditionValidator<T> ContainsAll<T, TElement>(this ConditionValidator<T> check, IEnumerable<TElement>? values, string? message = null)
        where T : IEnumerable<TElement>? =>
        check.IsFailed || MatchesSet<TElement>(check.Value, values, all: true)
            ? check : check.Fail("missing_all", message ?? "Must contain all of the specified elements.");

    /// <summary>Must contain all of the specified elements. Uses default equality.</summary>
    public static ConditionValidator<T> ContainsAll<T>(this ConditionValidator<T> check, IEnumerable? values, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || MatchesUntypedSet(check.Value, values, all: true)
            ? check : check.Fail("missing_all", message ?? "Must contain all of the specified elements.");

    /// <summary>Must not contain all of the specified elements. Uses default equality.</summary>
    public static ConditionValidator<T> DoesNotContainAll<T, TElement>(this ConditionValidator<T> check, IEnumerable<TElement>? values, string? message = null)
        where T : IEnumerable<TElement>? =>
        check.IsFailed || !MatchesSet<TElement>(check.Value, values, all: true)
            ? check : check.Fail("excluded_all", message ?? "Must not contain all of the specified elements.");

    /// <summary>Must not contain all of the specified elements. Uses default equality.</summary>
    public static ConditionValidator<T> DoesNotContainAll<T>(this ConditionValidator<T> check, IEnumerable? values, string? message = null)
        where T : IEnumerable? =>
        check.IsFailed || !MatchesUntypedSet(check.Value, values, all: true)
            ? check : check.Fail("excluded_all", message ?? "Must not contain all of the specified elements.");

    private static bool ContainsValue<T>(IEnumerable<T>? source, T value)
    {
        if (source is null) return false;
        foreach (var item in source)
            if (EqualityComparer<T>.Default.Equals(item, value)) return true;

        return false;
    }

    private static bool MatchesUntypedSet(IEnumerable? source, IEnumerable? values, bool all)
    {
        if (values is null) return all;
        if (ReferenceEquals(source, values)) return all || CountUpTo(source, 1) != 0;
        return MatchesSet(source?.Cast<object?>(), values.Cast<object?>(), all);
    }

    private static bool MatchesSet<T>(IEnumerable<T>? source, IEnumerable<T>? values, bool all)
    {
        if (values is null) return all;
        if (ReferenceEquals(source, values)) return all || source.Any();

        // Buffer finite candidates. With a single candidate a scan needs no set.
        if (values is ICollection<T> known)
        {
            if (known.Count == 0) return all;
            if (source is null) return false;
            if (known.Count == 1) return ContainsValue(source, known.First());

            var remaining = new HashSet<T>(known, EqualityComparer<T>.Default);
            foreach (var item in source)
                if (remaining.Remove(item) && (!all || remaining.Count == 0)) return true;

            return false;
        }

        // Unknown-length candidates can themselves be infinite. Advance the source
        // on demand and retain its prefix so later candidates never reopen it.
        using var candidates = values.GetEnumerator();
        if (!candidates.MoveNext()) return all;
        if (source is null) return false;
        using var cursor = source.GetEnumerator();
        var seen = new HashSet<T>();
        bool finished = false;
        do
        {
            var wanted = candidates.Current;
            bool found = seen.Contains(wanted);
            while (!found && !finished)
            {
                if (!cursor.MoveNext())
                {
                    finished = true;
                    if (seen.Count == 0) return false;
                    break;
                }

                var item = cursor.Current;
                seen.Add(item);
                found = EqualityComparer<T>.Default.Equals(item, wanted);
            }

            if (found != all) return found;
        } while (candidates.MoveNext());

        return all;
    }
}
