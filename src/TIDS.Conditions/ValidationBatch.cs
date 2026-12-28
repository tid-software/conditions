using System.Runtime.CompilerServices;

namespace TIDS.Conditions;

/// <summary>Independent field checks for a single request. Create a fresh batch for each operation.</summary>
public sealed class ValidationBatch
{
    private readonly IConditions conditions;
    private readonly bool stopOnFirst;
    private List<ValidationFailure>? failures;

    internal ValidationBatch(IConditions conditions, bool stopOnFirst)
    {
        this.conditions = conditions;
        this.stopOnFirst = stopOnFirst;
    }

    /// <summary>Check a field and capture its first error. A failed field skips its remaining rules.</summary>
    public ValidationBatch Check<T>(T value, Func<ConditionValidator<T>, ConditionValidator<T>> rules,
        [CallerArgumentExpression(nameof(value))] string field = "value")
    {
        if (stopOnFirst && failures is not null) return this;
        if (rules is null) throw new ArgumentNullException(nameof(rules));
        var chain = rules(conditions.Check(value, field));
        if (!chain.IsInitialised) throw new InvalidOperationException("The field rule returned a default chain.");
        if (chain.Error is { } error)
            (failures ??= []).Add(error);

        return this;
    }

    /// <summary>Returns an immutable snapshot in field order.</summary>
    public ValidationReport ToResult() => failures is null
        ? ValidationReport.Success
        : new ValidationReport(Array.AsReadOnly(failures.ToArray()));
}

/// <summary>Errors from independent fields.</summary>
public sealed class ValidationReport
{
    internal static readonly ValidationReport Success = new(Array.Empty<ValidationFailure>());

    internal ValidationReport(IReadOnlyList<ValidationFailure> errors) => Errors = errors;

    /// <summary>Failures in the order that fields were checked.</summary>
    public IReadOnlyList<ValidationFailure> Errors { get; }

    /// <summary>Whether all checked fields passed.</summary>
    public bool IsSuccess => Errors.Count == 0;
}
