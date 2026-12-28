namespace TIDS.Conditions;

public static partial class ValidatorExtensions
{
    /// <summary>Must be NaN.</summary>
    public static ConditionValidator<float> IsNaN(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || float.IsNaN(check.Value) ? check : check.Fail("nan", message ?? "Must be NaN.");

    /// <summary>Must not be NaN.</summary>
    public static ConditionValidator<float> IsNotNaN(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || !float.IsNaN(check.Value) ? check : check.Fail("not_nan", message ?? "Must not be NaN.");

    /// <summary>Must be infinite.</summary>
    public static ConditionValidator<float> IsInfinity(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || float.IsInfinity(check.Value) ? check : check.Fail("infinite", message ?? "Must be infinite.");

    /// <summary>Must not be infinite.</summary>
    public static ConditionValidator<float> IsNotInfinity(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || !float.IsInfinity(check.Value) ? check : check.Fail("not_infinite", message ?? "Must not be infinite.");

    /// <summary>Must be positive infinity.</summary>
    public static ConditionValidator<float> IsPositiveInfinity(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || float.IsPositiveInfinity(check.Value) ? check : check.Fail("positive_infinity", message ?? "Must be positive infinity.");

    /// <summary>Must not be positive infinity.</summary>
    public static ConditionValidator<float> IsNotPositiveInfinity(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || !float.IsPositiveInfinity(check.Value) ? check : check.Fail("not_positive_infinity", message ?? "Must not be positive infinity.");

    /// <summary>Must be negative infinity.</summary>
    public static ConditionValidator<float> IsNegativeInfinity(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || float.IsNegativeInfinity(check.Value) ? check : check.Fail("negative_infinity", message ?? "Must be negative infinity.");

    /// <summary>Must not be negative infinity.</summary>
    public static ConditionValidator<float> IsNotNegativeInfinity(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || !float.IsNegativeInfinity(check.Value) ? check : check.Fail("not_negative_infinity", message ?? "Must not be negative infinity.");

    /// <summary>Must be finite.</summary>
    public static ConditionValidator<float> IsFinite(this ConditionValidator<float> check, string? message = null) =>
        check.IsFailed || (!float.IsNaN(check.Value) && !float.IsInfinity(check.Value)) ? check : check.Fail("finite", message ?? "Must be finite.");

    /// <summary>Must be NaN.</summary>
    public static ConditionValidator<double> IsNaN(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || double.IsNaN(check.Value) ? check : check.Fail("nan", message ?? "Must be NaN.");

    /// <summary>Must not be NaN.</summary>
    public static ConditionValidator<double> IsNotNaN(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || !double.IsNaN(check.Value) ? check : check.Fail("not_nan", message ?? "Must not be NaN.");

    /// <summary>Must be infinite.</summary>
    public static ConditionValidator<double> IsInfinity(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || double.IsInfinity(check.Value) ? check : check.Fail("infinite", message ?? "Must be infinite.");

    /// <summary>Must not be infinite.</summary>
    public static ConditionValidator<double> IsNotInfinity(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || !double.IsInfinity(check.Value) ? check : check.Fail("not_infinite", message ?? "Must not be infinite.");

    /// <summary>Must be positive infinity.</summary>
    public static ConditionValidator<double> IsPositiveInfinity(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || double.IsPositiveInfinity(check.Value) ? check : check.Fail("positive_infinity", message ?? "Must be positive infinity.");

    /// <summary>Must not be positive infinity.</summary>
    public static ConditionValidator<double> IsNotPositiveInfinity(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || !double.IsPositiveInfinity(check.Value) ? check : check.Fail("not_positive_infinity", message ?? "Must not be positive infinity.");

    /// <summary>Must be negative infinity.</summary>
    public static ConditionValidator<double> IsNegativeInfinity(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || double.IsNegativeInfinity(check.Value) ? check : check.Fail("negative_infinity", message ?? "Must be negative infinity.");

    /// <summary>Must not be negative infinity.</summary>
    public static ConditionValidator<double> IsNotNegativeInfinity(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || !double.IsNegativeInfinity(check.Value) ? check : check.Fail("not_negative_infinity", message ?? "Must not be negative infinity.");

    /// <summary>Must be finite.</summary>
    public static ConditionValidator<double> IsFinite(this ConditionValidator<double> check, string? message = null) =>
        check.IsFailed || (!double.IsNaN(check.Value) && !double.IsInfinity(check.Value)) ? check : check.Fail("finite", message ?? "Must be finite.");

}
