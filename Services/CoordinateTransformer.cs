using ArcDrawer.Interfaces;
using ArcDrawer.Models;

namespace ArcDrawer.Services;

public class CoordinateTransformer : ICoordinateTransformer
{
    public Point2D WorldToScreen(Point2D worldPoint, Rectangle screenBounds, double scale, Point2D offset)
    {
        double screenX = screenBounds.Width / 2.0 + (worldPoint.X - offset.X) * scale;
        double screenY = screenBounds.Height / 2.0 - (worldPoint.Y - offset.Y) * scale;
        return new Point2D(screenX, screenY);
    }

    public Point2D ScreenToWorld(Point screenPoint, Rectangle screenBounds, double scale, Point2D offset)
    {
        double worldX = (screenPoint.X - screenBounds.Width / 2.0) / scale + offset.X;
        double worldY = offset.Y - (screenPoint.Y - screenBounds.Height / 2.0) / scale;
        return new Point2D(worldX, worldY);
    }

    public double CalculateAutoScale(Point2D[] points, Rectangle screenBounds, double padding)
    {
        if (points.Length == 0) return 1.0;

        double minX = points.Min(p => p.X);
        double maxX = points.Max(p => p.X);
        double minY = points.Min(p => p.Y);
        double maxY = points.Max(p => p.Y);

        double worldWidth = maxX - minX;
        double worldHeight = maxY - minY;

        if (worldWidth < 1e-10) worldWidth = 1;
        if (worldHeight < 1e-10) worldHeight = 1;

        double availableWidth = screenBounds.Width * (1 - 2 * padding);
        double availableHeight = screenBounds.Height * (1 - 2 * padding);

        double scaleX = availableWidth / worldWidth;
        double scaleY = availableHeight / worldHeight;

        return Math.Min(scaleX, scaleY);
    }

    public Point2D CalculateCenterOffset(Point2D[] points)
    {
        if (points.Length == 0) return new Point2D(0, 0);

        double avgX = points.Average(p => p.X);
        double avgY = points.Average(p => p.Y);

        return new Point2D(avgX, avgY);
    }
}
