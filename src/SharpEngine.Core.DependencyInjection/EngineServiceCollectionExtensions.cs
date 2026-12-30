using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using SharpEngine.Core.Timing;

namespace SharpEngine.Core.DependencyInjection;

/// <summary>
///     Provides extension methods for registering SharpEngine services.
/// </summary>
public static class EngineServiceCollectionExtensions
{
    /// <summary>
    ///     Registers SharpEngine and its configuration with the dependency injection container.
    /// </summary>
    /// <remarks>
    ///     The engine is registered as a singleton. <br />
    ///     The <see cref="ITimerService"/> is also registered, so that any handler can use it for recurring work.
    /// </remarks>
    /// <param name="services">The service collection to add the engine registration to.</param>
    /// <param name="configure">The action that configures engine registrations.</param>
    /// <returns>The same service collection instance.</returns>
    public static IServiceCollection AddEngine(this IServiceCollection services, Action<EngineRegistrationBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.TryAddSingleton<ITimerService, TimerService>();

        var builder = new EngineRegistrationBuilder(services);
        configure(builder);

        return services.AddSingleton<Engine>(serviceProvider =>
        {
            var engine = new Engine();
            builder.Apply(serviceProvider, engine);
            return engine;
        });
    }
}
