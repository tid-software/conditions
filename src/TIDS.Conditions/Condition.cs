using System.Runtime.CompilerServices;
using System.Diagnostics.CodeAnalysis;

namespace TIDS.Conditions;

/// <summary>A local validation policy. Reuse across threads with thread-safe observers and factories.</summary>
public interface IConditions
{
    /// <summary>Throws on the first failed argument rule.</summary>
    ConditionValidator<T> Requires<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value");

    /// <summary>Throws a <see cref="PostconditionException"/> on the first failed rule.</summary>
    ConditionValidator<T> Ensures<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value");

    /// <summary>Captures a rule failure without throwing a validation exception.</summary>
    ConditionValidator<T> Check<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value");

    /// <summary>Applies the failure policy selected when this instance was created.</summary>
    ConditionValidator<T> Validate<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value");

    /// <summary>Starts a result-based batch of independent fields.</summary>
    ValidationBatch CheckAll();
}

/// <summary>Entry points using the immutable default policy.</summary>
public static class Condition
{
    private static readonly IConditions Default = new ConditionConfiguration().Create();

    /// <summary>Throws on the first failed argument rule.</summary>
    public static ConditionValidator<T> Requires<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value")
        => Default.Requires(value, argumentName);

    /// <summary>Throws a <see cref="PostconditionException"/> on the first failed rule.</summary>
    public static ConditionValidator<T> Ensures<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value")
        => Default.Ensures(value, argumentName);

    /// <summary>Captures a failure. Call ToResult on the returned chain to inspect the outcome.</summary>
    public static ConditionValidator<T> Check<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value")
        => Default.Check(value, argumentName);

    /// <summary>Validates with the default throwing policy.</summary>
    public static ConditionValidator<T> Validate<T>(T value, [CallerArgumentExpression(nameof(value))] string argumentName = "value")
        => Default.Validate(value, argumentName);

    /// <summary>Collects the first failure for each independent field.</summary>
    public static ValidationBatch CheckAll() => Default.CheckAll();

    /// <summary>Creates local guards using a reflection-free exception factory.</summary>
    public static IConditions WithException(Func<string, Exception> factory) =>
        new ConditionConfiguration().WithException(factory).Create();

    /// <summary>Uses an exception with a public single-string constructor.</summary>
    public static IConditions WithExceptionOnFailure<
#if NET11_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
        TException>() where TException : Exception =>
        CustomException<TException>.Policy ?? throw CustomException<TException>.InvalidType();

    internal static class CustomException<
#if NET11_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
        TException> where TException : Exception
    {
        private static readonly System.Reflection.ConstructorInfo? Constructor =
            typeof(TException).IsAbstract ? null : typeof(TException).GetConstructor([typeof(string)]);

        internal static readonly IConditions? Policy = Constructor is null ? null : WithException(Create);

        internal static Exception Create(string message) => (Exception)Constructor!.Invoke([message]);

        internal static ArgumentException InvalidType() => new(
            "The type must be concrete and have a public constructor with a single string argument.", nameof(TException));
    }
}
