using Microsoft.Extensions.Logging;

namespace TIDS.Conditions;

/// <summary>Opt-in logging through an application-owned Microsoft logger.</summary>
public static class ConditionLogging
{
    /// <summary>Log one event per failed chain. The caller retains ownership of the logger.</summary>
    public static ConditionConfiguration WithLogger(this ConditionConfiguration configuration, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(logger);
        return configuration.WithObserver(new LoggingObserver(logger));
    }

    /// <summary>Report an individual result. Skip this if the policy already logs it.</summary>
    public static ValidationResult<T> LogFailure<T>(this ValidationResult<T> result, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        if (result.Error is { } failure) ConditionEvents.Write(logger, failure);
        return result;
    }

    /// <summary>Log only the number of failed fields. Returns the same report.</summary>
    public static ValidationReport LogFailure(this ValidationReport report, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(logger);
        if (!report.IsSuccess) ConditionEvents.BatchFailed(logger, report.Errors.Count);
        return report;
    }

    private sealed class LoggingObserver(ILogger logger) : IValidationFailureObserver
    {
        public void OnFailure(in ValidationFailure failure) => ConditionEvents.Write(logger, failure);
    }
}

internal static partial class ConditionEvents
{
    // Field names can be arbitrary caller expressions, including literal arguments.
    internal static void Write(ILogger logger, ValidationFailure failure)
    {
        switch (failure.Kind)
        {
            case FailureKind.Postcondition:
                PostconditionFailed(logger, failure.Code);
                break;
            case FailureKind.Precondition:
                PreconditionFailed(logger, failure.Code);
                break;
            default:
                ValidationFailed(logger, failure.Code);
                break;
        }
    }

    [LoggerMessage(1001, LogLevel.Warning, "Validation failed ({ErrorCode})")]
    private static partial void ValidationFailed(ILogger logger, string errorCode);

    [LoggerMessage(1002, LogLevel.Error, "Postcondition failed ({ErrorCode})")]
    private static partial void PostconditionFailed(ILogger logger, string errorCode);

    [LoggerMessage(1003, LogLevel.Warning, "Precondition failed ({ErrorCode})")]
    private static partial void PreconditionFailed(ILogger logger, string errorCode);

    [LoggerMessage(1004, LogLevel.Warning, "Validation failed for {FailureCount} fields")]
    internal static partial void BatchFailed(ILogger logger, int failureCount);
}
