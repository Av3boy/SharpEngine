using System;

namespace SharpEngine.Core.Entities.Interfaces;

/// <summary>
///     Contains definitions for objects that can be clicked on.
/// </summary>
public interface IClickable
{
    /// <summary>
    ///     An event that is raised when the object is clicked on.
    /// </summary>
    /// <param name="e">The event data associated with the click.</param>
    void OnClick(PointerClickEvent e);
}

/// <summary>
///     Contains data associated with a pointer click event.
/// </summary>
public class PointerClickEvent
{
}

/// <summary>
///     Represents a component that can be attached to a game object to make it clickable.
/// </summary>
public class ClickableComponent : IComponent
{
    /// <summary>
    ///     An event raised when the object is clicked on.
    /// </summary>
    public event Action<PointerClickEvent>? Clicked;

    /// <summary>
    ///     Raises the Clicked event.
    /// </summary>
    /// <param name="e">The event data associated with the click.</param>
    internal void Onclick(PointerClickEvent e) => Clicked?.Invoke(e);
}