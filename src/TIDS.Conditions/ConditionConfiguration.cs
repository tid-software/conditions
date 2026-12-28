using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace TIDS.Conditions;

/// <summary>Determines how Validate handles the first failed rule in a chain.</summary>
public enum FailureMode
{
    /// <summary>Report the failure and throw immediately.</summary>
    Throw,
    /// <summary>Keep the failure for ToResult.</summary>
    ReturnResult,
    /// <summary>Report the failure and allow the caller to continue. The chain still short-circuits.</summary>
    Continue
}

/// <summary>Builds independent policies. Changes after Create apply only to future instances.</summary>
public class ConditionConfiguration
{
    private readonly List<IValidationFailureObserver> observers = [];
    private FailureMode mode;
    private bool stopAfterFieldFailure;
    private Func<string, Exception>? exceptionFactory;

    /// <summary>Make Validate throw on a failed rule. This is the default.</summary>
    public ConditionConfiguration ThrowOnFailure() => SetMode(FailureMode.Throw);

    /// <summary>Make Validate capture the failure instead of throwing.</summary>
    public ConditionConfiguration UseResults() => SetMode(FailureMode.ReturnResult);

    /// <summary>Make Validate notify observers without requiring the caller to consume a result.</summary>
    public ConditionConfiguration ContinueOnFailure() => SetMode(FailureMode.Continue);

    private ConditionConfiguration SetMode(FailureMode value)
    {
        mode = value;
        return this;
    }

    /// <summary>Stop a batch after its first failing field.</summary>
    public ConditionConfiguration StopOnFirstFailure()
    {
        stopAfterFieldFailure = true;
        return this;
    }

    /// <summary>Check every independent field in a batch. This is the default.</summary>
    public ConditionConfiguration CollectAllFailures()
    {
        stopAfterFieldFailure = false;
        return this;
    }

    /// <summary>Register an observer called before failure handling, in registration order.</summary>
    public ConditionConfiguration WithObserver(IValidationFailureObserver observer)
    {
        observers.Add(observer ?? throw new ArgumentNullException(nameof(observer)));
        return this;
    }

    /// <summary>Overrides exceptions for Requires and throwing Validate calls.</summary>
    public ConditionConfiguration WithException(Func<string, Exception> factory)
    {
        exceptionFactory = factory ?? throw new ArgumentNullException(nameof(factory));
        return this;
    }

    /// <summary>Use a public single-string constructor for throwing argument rules.</summary>
    public ConditionConfiguration WithException<
#if NET11_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
        TException>() where TException : Exception
    {
        if (Condition.CustomException<TException>.Policy is null)
            throw Condition.CustomException<TException>.InvalidType();

        return WithException(Condition.CustomException<TException>.Create);
    }

    /// <summary>Creates an immutable snapshot. The application retains ownership of its observers.</summary>
    public IConditions Create() => new Conditions(mode, observers.ToArray(), exceptionFactory, stopAfterFieldFailure);
}

internal sealed class Conditions(FailureMode mode, IValidationFailureObserver[] observers,
    Func<string, Exception>? exceptionFactory, bool stopAfterFieldFailure) : IConditions
{
    public ConditionValidator<T> Requires<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value")
        => new(this, value, argumentName, FailureKind.Precondition, FailureMode.Throw);

    public ConditionValidator<T> Ensures<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value")
        => new(this, value, argumentName, FailureKind.Postcondition, FailureMode.Throw);

    public ConditionValidator<T> Check<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value")
        => new(this, value, argumentName, FailureKind.Validation, FailureMode.ReturnResult);

    public ConditionValidator<T> Validate<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value")
        => new(this, value, argumentName, FailureKind.Validation, mode);

    public ValidationBatch CheckAll() => new(this, stopAfterFieldFailure);

    internal void Report(ValidationFailure failure, FailureMode handling, ConstraintViolationType violation)
    {
        foreach (var observer in observers)
            observer.OnFailure(in failure);

        if (handling != FailureMode.Throw) return;

        var message = failure.Message;
        if (failure.Kind == FailureKind.Postcondition)
            throw new PostconditionException($"{failure.Field}: {message}");

        if (exceptionFactory is not null)
            throw exceptionFactory(message);

        throw violation switch
        {
            ConstraintViolationType.OutOfRangeViolation => new ArgumentOutOfRangeException(failure.Field, message),
            ConstraintViolationType.NullViolation => new ArgumentNullException(failure.Field, message),
            ConstraintViolationType.InvalidEnumViolation => new System.ComponentModel.InvalidEnumArgumentException(message),
            _ => new ArgumentException(message, failure.Field)
        };
    }
}
