namespace TIDS.Conditions;

/// <summary>A successful validation, including a successfully validated null.</summary>
public sealed record Valid<T>(T Value);

/// <summary>The entry point that reported a failed rule.</summary>
public enum FailureKind
{
    /// <summary>A checked value or a configured validation.</summary>
    Validation,
    /// <summary>A required argument.</summary>
    Precondition,
    /// <summary>A promised return value or state.</summary>
    Postcondition
}

/// <summary>A single rule violation. No checked value is retained.</summary>
public sealed record ValidationFailure(string Field, string Code, string Message,
    FailureKind Kind = FailureKind.Validation);

/// <summary>The first rule failure or the original validated value.</summary>
#if NET11_0_OR_GREATER
public union ValidationResult<T>(Valid<T>, ValidationFailure)
#else
public readonly struct ValidationResult<T>
#endif
{
#if NETSTANDARD2_0
    private ValidationResult(object value) => Value = value;

    /// <summary>The active case, or null for an uninitialised result.</summary>
    public object? Value { get; }

    /// <summary>Returns a successful result.</summary>
    public static implicit operator ValidationResult<T>(Valid<T> success) => new(success);

    /// <summary>Returns a failed result.</summary>
    public static implicit operator ValidationResult<T>(ValidationFailure failure) => new(failure);
#endif
    /// <summary>Whether all executed rules passed.</summary>
    public bool IsSuccess => Value is Valid<T>;

    /// <summary>Whether a rule failed.</summary>
    public bool IsFailure => Value is ValidationFailure;

    /// <summary>The first error, if any.</summary>
    public ValidationFailure? Error => Value as ValidationFailure;

    /// <summary>Dispatches to one of the two cases. A default result is uninitialised.</summary>
    public TResult Match<TResult>(Func<T, TResult> success, Func<ValidationFailure, TResult> failure) =>
        Value switch
        {
            Valid<T> valid => success(valid.Value),
            ValidationFailure error => failure(error),
            _ => throw new InvalidOperationException("The result was never initialised.")
        };

    /// <summary>Reads a successful value, including a successful null.</summary>
    public bool TryGetValue(out T? value)
    {
        if (Value is Valid<T> success)
        {
            value = success.Value;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Transforms a successful value, preserving the original error on failure.</summary>
    public ValidationResult<TResult> Map<TResult>(Func<T, TResult> transform) =>
        Match<ValidationResult<TResult>>(value => new Valid<TResult>(transform(value)), static error => error);

    /// <summary>Runs a dependent check only on success.</summary>
    public ValidationResult<TResult> Bind<TResult>(Func<T, ValidationResult<TResult>> next) =>
        Match<ValidationResult<TResult>>(next, static error => error);

    /// <summary>Returns the validated value or throws an argument exception on failure.</summary>
    public T GetValueOrThrow() => Match(static value => value,
        static error => throw new ArgumentException(error.Message, error.Field));
}

/// <summary>Receives a failure once, before a guard throws or a check returns.</summary>
public interface IValidationFailureObserver
{
    /// <summary>Receives structured diagnostics. Observer exceptions propagate to the caller.</summary>
    void OnFailure(in ValidationFailure failure);
}

/// <summary>A failed postcondition.</summary>
public sealed class PostconditionException : Exception
{
    /// <summary>Creates an exception with a default message.</summary>
    public PostconditionException() : base("Postcondition failed.") { }

    /// <summary>Creates an exception with the supplied message.</summary>
    public PostconditionException(string message) : base(message) { }

    /// <summary>Preserves the reason the postcondition failed.</summary>
    public PostconditionException(string message, Exception inner) : base(message, inner) { }
}
