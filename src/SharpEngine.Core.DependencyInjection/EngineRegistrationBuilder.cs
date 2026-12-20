using Microsoft.Extensions.DependencyInjection;

namespace SharpEngine.Core.DependencyInjection;

/// <summary>
///     Provides a fluent interface for registering engine handlers with a dependency injection service collection.
/// </summary>
/// <remarks>
///     Registers each handler type once and retains its registration configuration for application to engine.
/// </remarks>
public sealed class EngineRegistrationBuilder
{
    private readonly IServiceCollection _services;
    private readonly Dictionary<Type, object> _handlerRegistrations = [];

    /// <summary>
    ///     Initializes a new instance of the <see cref="EngineRegistrationBuilder"/>.
    /// </summary>
    /// <param name="services">The service collection used to register engine dependencies.</param>
    public EngineRegistrationBuilder(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _services = services;
    }

    /// <summary>
    ///     Registers a handler of the specified type.
    /// </summary>
    /// <remarks>
    ///     Returns the existing registration builder when the handler type is already registered.
    /// </remarks>
    /// <typeparam name="THandler">The type of handler to register.</typeparam>
    /// <returns>A handler registration builder for the specified handler type.</returns>
    public HandlerRegistrationBuilder<THandler> AddHandler<THandler>() where THandler : class
    {
        if (_handlerRegistrations.TryGetValue(typeof(THandler), out var existing))
            return (HandlerRegistrationBuilder<THandler>)existing;

        _ = _services.AddSingleton<THandler>();

        var registration = new HandlerRegistrationBuilder<THandler>();
        _handlerRegistrations.Add(typeof(THandler), registration);
        return registration;
    }

    internal void Apply(IServiceProvider serviceProvider, Engine engine)
    {
        foreach (var registration in _handlerRegistrations.Values)
            ((IHandlerRegistration)registration).Apply(serviceProvider, engine);
    }
}