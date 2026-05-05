using ArcDrawer.Models;

namespace ArcDrawer.Interfaces;

public interface ICoordinateTransformer
{
    Point2D WorldToScreen(Point2D worldPoint, Rectangle screenBounds, double scale, Point2D offset);
    Point2D ScreenToWorld(Point screenPoint, Rectangle screenBounds, double scale, Point2D offset);
    double CalculateAutoScale(Point2D[] points, Rectangle screenBounds, double padding);
    Point2D CalculateCenterOffset(Point2D[] points);
}
