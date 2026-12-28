using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace TIDS.Conditions;

/// <summary>Register a default policy or named policies using Microsoft dependency injection.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Register one immutable default policy per service provider.</summary>
    public static IServiceCollection AddConditions(this IServiceCollection services, Action<ConditionConfiguration>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.AddSingleton(provider => Create(provider, configure));
    }

    /// <summary>Register an independent keyed singleton policy.</summary>
    public static IServiceCollection AddConditions(this IServiceCollection services, string key, Action<ConditionConfiguration> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(configure);
        return services.AddKeyedSingleton<IConditions>(key, (provider, _) => Create(provider, configure));
    }

    /// <summary>Use the host's ILogger&lt;IConditions&gt; during AddConditions. For a local instance use WithLogger.</summary>
    public static ConditionConfiguration WithLogging(this ConditionConfiguration configuration)
    {
        if (configuration is not ServiceConfiguration registration)
            throw new InvalidOperationException("Use WithLogging inside AddConditions or supply a logger with WithLogger.");

        return registration.AttachLogger();
    }

    private static IConditions Create(IServiceProvider provider, Action<ConditionConfiguration>? configure)
    {
        var configuration = new ServiceConfiguration(provider);
        configure?.Invoke(configuration);
        return configuration.Create();
    }

    private sealed class ServiceConfiguration(IServiceProvider provider) : ConditionConfiguration
    {
        internal ConditionConfiguration AttachLogger() => this.WithLogger(provider.GetRequiredService<ILogger<IConditions>>());
    }
}
