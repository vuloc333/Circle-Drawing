using ArcDrawer.Models;

namespace ArcDrawer.Interfaces;

public interface IArcCalculator
{
    Arc CalculateArc(Point2D start, Point2D end, Point2D third);
}
