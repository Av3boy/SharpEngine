using SharpEngine.Core.Entities.Interfaces;

namespace SharpEngine.Core.UI.Entities;

/// <summary>
///     Represents a UI element that can be dragged.
/// </summary>
public abstract class DraggableUIElement : UIElement, IClickable
{
    private bool _isDragging;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DraggableUIElement"/> class with the specified name.
    /// </summary>
    /// <param name="name">The name of the UI element.</param>
    public DraggableUIElement(string name) : base(name)
    {
    }

    /// <inheritdoc />
    public void OnClick(PointerClickEvent e)
        => _isDragging = !_isDragging;
}
