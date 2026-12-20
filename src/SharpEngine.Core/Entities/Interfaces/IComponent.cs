using SharpEngine.Core.Scenes;
using System;
using System.Linq;

namespace SharpEngine.Core.Entities.Interfaces;

/// <summary>
///     Represents a component that can be attached to a game object.
/// </summary>
public interface IComponent
{
}

/// <summary>
///     Contains extension methods for the <see cref="GameObject" /> class.
/// </summary>
public static class GameObjectExtensions
{
    /// <summary>
    ///     Gets the first component of the specified type, or the default value if no matching component exists.
    /// </summary>
    /// <typeparam name="TComponent">The type of component to find.</typeparam>
    /// <param name="gameObject">The game object whose components are searched.</param>
    /// <returns>The first matching component, or <see langword="null"/> if no matching component exists.</returns>
    public static TComponent? GetComponentOrDefault<TComponent>(this GameObject gameObject) where TComponent : IComponent
    {
        var component = gameObject.Components.OfType<TComponent>().FirstOrDefault();
        return component;
    }

    /// <summary>
    ///     Creates a new game object of the given type.
    /// </summary>
    /// <remarks>
    ///     Once the game object is created, the <see cref="SceneNode.OnCreated" /> method is called which informs the scene of the addition.
    /// </remarks>
    /// <typeparam name="T">The type of the game object.</typeparam>
    /// <param name="instance">The game object to create.</param>
    /// <returns>The specified game object after creation.</returns>
    public static T Create<T>(T instance) where T : GameObject
    {
        instance.OnCreated();
        return instance;
    }

    /// <summary>
    ///     Creates and initializes a new game object.
    /// </summary>
    /// <remarks>
    ///     Once the game object is created, the <see cref="SceneNode.OnCreated" /> method is called which informs the scene of the addition.
    /// </remarks>
    /// <typeparam name="T">The type of game object to create.</typeparam>
    /// <param name="configure">An optional action that configures the new instance.</param>
    /// <returns>The newly created and initialized game object.</returns>
    public static T Create<T>(Action<T>? configure = null) where T : GameObject, new()
    {
        var instance = new T();
        configure?.Invoke(instance);
        instance.OnCreated();
        return instance;
    }
}
