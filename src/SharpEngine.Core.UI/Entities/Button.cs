using SharpEngine.Core.Entities.Interfaces;

namespace SharpEngine.Core.UI.Entities;

internal class Button : UIElement, IClickable
{
    public void OnClick(PointerClickEvent e) => throw new NotImplementedException();
}
