namespace TIDS.Conditions;

/// <summary>Rules shared by throwing guards, captured results and field batches.</summary>
public static partial class ValidatorExtensions
{
    /// <summary>Requires a null value.</summary>
    public static ConditionValidator<T> IsNull<T>(this ConditionValidator<T> check, string? message = null) =>
        check.IsFailed || check.Value is null ? check : check.Fail("must_be_null", message ?? "Must be null.");

    /// <summary>Requires a value, including a populated nullable value type.</summary>
    public static ConditionValidator<T> IsNotNull<T>(this ConditionValidator<T> check, string? message = null, string errorCode = "required") =>
        check.IsFailed || check.Value is not null ? check : check.Fail(errorCode, message ?? "A value is required.");

    /// <summary>Requires an instance of the given type or a derived type.</summary>
    public static ConditionValidator<T> IsOfType<T>(this ConditionValidator<T> check, Type type, string? message = null)
    {
        if (check.IsFailed) return check;
        if (type is null) throw new ArgumentNullException(nameof(type));
        return type.IsInstanceOfType(check.Value) ? check : check.Fail("wrong_type", message ?? $"Must be a {type.Name}.");
    }

    /// <summary>Rejects instances of the given type. Null is accepted.</summary>
    public static ConditionValidator<T> IsNotOfType<T>(this ConditionValidator<T> check, Type type, string? message = null)
    {
        if (check.IsFailed) return check;
        if (type is null) throw new ArgumentNullException(nameof(type));
        return !type.IsInstanceOfType(check.Value) ? check : check.Fail("excluded_type", message ?? $"Must not be a {type.Name}.");
    }

    /// <summary>Requires true.</summary>
    public static ConditionValidator<bool> IsTrue(this ConditionValidator<bool> check, string? message = null) =>
        check.IsFailed || check.Value ? check : check.Fail("must_be_true", message ?? "Must be true.");

    /// <summary>Requires false.</summary>
    public static ConditionValidator<bool> IsFalse(this ConditionValidator<bool> check, string? message = null) =>
        check.IsFailed || !check.Value ? check : check.Fail("must_be_false", message ?? "Must be false.");

    /// <summary>Requires a populated true value.</summary>
    public static ConditionValidator<bool?> IsTrue(this ConditionValidator<bool?> check, string? message = null) =>
        check.IsFailed || check.Value == true ? check : check.Fail("must_be_true", message ?? "Must be true.");

    /// <summary>Requires a populated false value.</summary>
    public static ConditionValidator<bool?> IsFalse(this ConditionValidator<bool?> check, string? message = null) =>
        check.IsFailed || check.Value == false ? check : check.Fail("must_be_false", message ?? "Must be false.");

    /// <summary>Checks equality using the default equality comparer.</summary>
    public static ConditionValidator<T> IsEqualTo<T>(this ConditionValidator<T> check, T expected, string? message = null) =>
        check.IsFailed || EqualityComparer<T>.Default.Equals(check.Value, expected)
            ? check : check.Fail("not_equal", message ?? "Must equal the expected value.");

    /// <summary>Rejects an equal value using the default equality comparer.</summary>
    public static ConditionValidator<T> IsNotEqualTo<T>(this ConditionValidator<T> check, T excluded, string? message = null) =>
        check.IsFailed || !EqualityComparer<T>.Default.Equals(check.Value, excluded)
            ? check : check.Fail("equal", message ?? "Must differ from the excluded value.");

    /// <summary>Requires an inclusive range. Supply a custom message to describe public bounds.</summary>
    public static ConditionValidator<T> IsInRange<T>(this ConditionValidator<T> check, T min, T max,
        string? message = null, string errorCode = "out_of_range") =>
        check.IsFailed || InRange(check.Value, min, max) ? check :
            check.Fail(errorCode, message ?? "Must be within the allowed range.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Rejects the inclusive range.</summary>
    public static ConditionValidator<T> IsNotInRange<T>(this ConditionValidator<T> check, T min, T max, string? message = null) =>
        check.IsFailed || !InRange(check.Value, min, max) ? check :
            check.Fail("excluded_range", message ?? "Must be outside the excluded range.");

    private static bool InRange<T>(T value, T min, T max) =>
        Comparer<T>.Default.Compare(value, min) >= 0 && Comparer<T>.Default.Compare(value, max) <= 0;

    /// <summary>Must be greater than the bound.</summary>
    public static ConditionValidator<T> IsGreaterThan<T>(this ConditionValidator<T> check, T bound, string? message = null) =>
        check.IsFailed || Comparer<T>.Default.Compare(check.Value, bound) > 0 ? check :
            check.Fail("greater_than", message ?? "Must be greater than the bound.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Must not be greater than the bound.</summary>
    public static ConditionValidator<T> IsNotGreaterThan<T>(this ConditionValidator<T> check, T bound, string? message = null) =>
        check.IsFailed || !(Comparer<T>.Default.Compare(check.Value, bound) > 0) ? check :
            check.Fail("not_greater_than", message ?? "Must not be greater than the bound.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Must be greater than or equal to the bound.</summary>
    public static ConditionValidator<T> IsGreaterOrEqual<T>(this ConditionValidator<T> check, T bound, string? message = null) =>
        check.IsFailed || Comparer<T>.Default.Compare(check.Value, bound) >= 0 ? check :
            check.Fail("greater_or_equal", message ?? "Must be greater than or equal to the bound.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Must not be greater than or equal to the bound.</summary>
    public static ConditionValidator<T> IsNotGreaterOrEqual<T>(this ConditionValidator<T> check, T bound, string? message = null) =>
        check.IsFailed || !(Comparer<T>.Default.Compare(check.Value, bound) >= 0) ? check :
            check.Fail("not_greater_or_equal", message ?? "Must not be greater than or equal to the bound.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Must be less than the bound.</summary>
    public static ConditionValidator<T> IsLessThan<T>(this ConditionValidator<T> check, T bound, string? message = null) =>
        check.IsFailed || Comparer<T>.Default.Compare(check.Value, bound) < 0 ? check :
            check.Fail("less_than", message ?? "Must be less than the bound.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Must not be less than the bound.</summary>
    public static ConditionValidator<T> IsNotLessThan<T>(this ConditionValidator<T> check, T bound, string? message = null) =>
        check.IsFailed || !(Comparer<T>.Default.Compare(check.Value, bound) < 0) ? check :
            check.Fail("not_less_than", message ?? "Must not be less than the bound.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Must be less than or equal to the bound.</summary>
    public static ConditionValidator<T> IsLessOrEqual<T>(this ConditionValidator<T> check, T bound, string? message = null) =>
        check.IsFailed || Comparer<T>.Default.Compare(check.Value, bound) <= 0 ? check :
            check.Fail("less_or_equal", message ?? "Must be less than or equal to the bound.", ConstraintViolationType.OutOfRangeViolation);

    /// <summary>Must not be less than or equal to the bound.</summary>
    public static ConditionValidator<T> IsNotLessOrEqual<T>(this ConditionValidator<T> check, T bound, string? message = null) =>
        check.IsFailed || !(Comparer<T>.Default.Compare(check.Value, bound) <= 0) ? check :
            check.Fail("not_less_or_equal", message ?? "Must not be less than or equal to the bound.", ConstraintViolationType.OutOfRangeViolation);
}
