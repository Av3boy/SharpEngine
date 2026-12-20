namespace SharpEngine.Core.DependencyInjection;

/// <summary>
/// Defines a registration that applies dependency injection configuration to an engine.
/// </summary>
public interface IHandlerRegistration
{
    /// <summary>
    ///     Applies the registration configuration to the specified engine.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve registered services.</param>
    /// <param name="engine">The engine to configure.</param>
    void Apply(IServiceProvider serviceProvider, Engine engine);
}
