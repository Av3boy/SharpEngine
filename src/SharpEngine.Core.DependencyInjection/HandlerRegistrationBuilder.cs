using Microsoft.Extensions.DependencyInjection;
using SharpEngine.Core.Handlers;

namespace SharpEngine.Core.DependencyInjection;

/// <summary>
///     Builds the registration of an engine handler.
/// </summary>
/// <remarks>The handler must derive from EngineHandler.</remarks>
/// <typeparam name="THandler">The type of the engine handler.</typeparam>
public sealed class HandlerRegistrationBuilder<THandler> : IHandlerRegistration where THandler : class
{
    private readonly List<Action<IServiceProvider, THandler, Engine>> _configurations = [];

    /// <summary>
    ///     Adds a configuration action for the handler.
    /// </summary>
    /// <param name="configure">The action that configures the handler with the service provider and engine.</param>
    /// <returns>The current handler registration builder.</returns>
    public HandlerRegistrationBuilder<THandler> Configure(Action<IServiceProvider, THandler, Engine> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        _configurations.Add(configure);
        return this;
    }

    /// <inheritdoc />
    public void Apply(IServiceProvider serviceProvider, Engine engine)
    {
        var handler = serviceProvider.GetRequiredService<THandler>();

        if (handler is not EngineHandler engineHandler)
            throw new InvalidOperationException($"The service '{typeof(THandler).Name}' must derive from {nameof(EngineHandler)}.");

        foreach (var configure in _configurations)
            configure(serviceProvider, handler, engine);

        engine.ServicesManager.RegisterHandler(engineHandler);
    }
}