using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace TIDS.Conditions;

/// <summary>Exception classification for throwing preconditions.</summary>
public enum ConstraintViolationType
{
    /// <summary>An invalid argument.</summary>
    Default,
    /// <summary>An argument outside its permitted range.</summary>
    OutOfRangeViolation,
    /// <summary>An invalid enumeration member.</summary>
    InvalidEnumViolation,
    /// <summary>A missing required value.</summary>
    NullViolation
}

/// <summary>
/// An immutable validation chain. Keep the return value when composing non-throwing checks.
/// Custom rules should skip work when IsFailed is true and return Fail on rejection.
/// </summary>
public readonly struct ConditionValidator<T>
{
    private readonly Conditions policy;
    private readonly FailureKind kind;
    private readonly FailureMode mode;
    private readonly ValidationFailure? error;

    internal ConditionValidator(Conditions policy, T value, string name, FailureKind kind,
        FailureMode mode, ValidationFailure? error = null)
    {
        this.policy = policy;
        Value = value;
        ArgumentName = name;
        this.kind = kind;
        this.mode = mode;
        this.error = error;
    }

    /// <summary>The original input, including null when the type allows it.</summary>
    public T Value { get; }

    /// <summary>The supplied field name or captured caller expression.</summary>
    public string ArgumentName { get; }

    /// <summary>True after the first failed rule.</summary>
    public bool IsFailed => error is not null;

    /// <summary>Returns the validated value or the first failure without notifying observers again.</summary>
    public ValidationResult<T> ToResult()
    {
        if (policy is null) throw new InvalidOperationException("Start a chain through Condition or IConditions.");
        if (error is not null) return error;
        return new Valid<T>(Value);
    }

    internal ValidationFailure? Error => error;
    internal bool IsInitialised => policy is not null;

    /// <summary>Report a custom failure. Use a stable, non-sensitive error code.</summary>
    public ConditionValidator<T> Fail(string code, string message,
        ConstraintViolationType violation = ConstraintViolationType.Default)
    {
        if (IsFailed) return this;
        if (policy is null) throw new InvalidOperationException("Start a chain through Condition or IConditions.");
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Supply a rule code.", nameof(code));
        if (message is null) throw new ArgumentNullException(nameof(message));

        // A captured expression can contain an inline literal. Only use simple field paths in diagnostics.
        var field = FieldName(ArgumentName);
        var failure = new ValidationFailure(field, code, message.Replace("{0}", field), kind);
        if (typeof(T).IsEnum)
            violation = ConstraintViolationType.InvalidEnumViolation;
        else if (violation == ConstraintViolationType.Default && Value is null)
            violation = ConstraintViolationType.NullViolation;

        policy.Report(failure, mode, violation);
        return new(policy, Value, ArgumentName, kind, mode, failure);
    }

    private static string FieldName(string? name)
    {
        if (string.IsNullOrEmpty(name) || name!.Length > 256 || char.IsDigit(name[0])) return "value";
        foreach (char c in name)
            if (!(char.IsLetterOrDigit(c) || c is '_' or '.' or '-')) return "value";

        return name;
    }

    /// <summary>Reports a custom condition using the current chain's failure policy.</summary>
    public ConditionValidator<T> ThrowException(string condition, string? additionalMessage = null,
        ConstraintViolationType type = ConstraintViolationType.Default) =>
        Fail("custom", string.IsNullOrEmpty(additionalMessage) ? condition : $"{condition}. {additionalMessage}", type);

    /// <summary>Invoke a predicate only while the chain is valid. Exceptions from the predicate propagate.</summary>
    public ConditionValidator<T> Satisfies(Func<T, bool> predicate, string errorCode = "invalid", string message = "Invalid value.")
    {
        if (IsFailed) return this;
        if (predicate is null) throw new ArgumentNullException(nameof(predicate));
        return predicate(Value) ? this : Fail(errorCode, message);
    }

    /// <summary>Checks an already evaluated condition. Use Satisfies to defer work.</summary>
    public ConditionValidator<T> Evaluate(bool condition, string? message = null) =>
        IsFailed || condition ? this : Fail("invalid", message ?? "Invalid value.");

    // A weak key permits captured objects to be reclaimed with the expression.
    private static readonly ConditionalWeakTable<Expression<Func<T, bool>>, Func<T, bool>> Expressions = new();

    /// <summary>Compatibility overload for expression trees. Prefer Satisfies for reusable delegates.</summary>
    public ConditionValidator<T> Evaluate(Expression<Func<T, bool>>? expression, string? message = null) =>
        IsFailed || (expression is not null && Expressions.GetValue(expression, static tree => tree.Compile(preferInterpretation: true))(Value))
            ? this : Fail("invalid", message ?? "Invalid value.");
}
