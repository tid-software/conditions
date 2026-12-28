namespace TIDS.Conditions.CompatibilityTests;

internal static class ExtendabilityExtensions
{
    internal static ConditionValidator<T> MyExtension<T>(this ConditionValidator<T> validator, IEnumerable<T> collection) =>
        validator.IsFailed || collection.Contains(validator.Value)
            ? validator : validator.Fail("missing", "Must be in the supplied collection.");
}
