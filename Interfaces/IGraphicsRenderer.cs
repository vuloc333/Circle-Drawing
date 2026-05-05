using ArcDrawer.Models;

namespace ArcDrawer.Interfaces;

public interface IGraphicsRenderer
{
    void Render(Graphics graphics, Arc arc, Rectangle bounds);
}
