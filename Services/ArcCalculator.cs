using ArcDrawer.Interfaces;
using ArcDrawer.Models;

namespace ArcDrawer.Services;

public class ArcCalculator : IArcCalculator
{
    public Arc CalculateArc(Point2D start, Point2D end, Point2D third)
    {
        var center = CalculateCircleCenter(start, end, third);
        double radius = center.DistanceTo(start);

        double startAngle = Math.Atan2(start.Y - center.Y, start.X - center.X) * 180 / Math.PI;
        double endAngle = Math.Atan2(end.Y - center.Y, end.X - center.X) * 180 / Math.PI;
        double thirdAngle = Math.Atan2(third.Y - center.Y, third.X - center.X) * 180 / Math.PI;

        double sweepAngle = CalculateSweepAngle(startAngle, endAngle, thirdAngle);

        return new Arc(center, radius, startAngle, sweepAngle, start, end, third);
    }

    private static Point2D CalculateCircleCenter(Point2D p1, Point2D p2, Point2D p3)
    {
        double d = 2 * (p1.X * (p2.Y - p3.Y) + p2.X * (p3.Y - p1.Y) + p3.X * (p1.Y - p2.Y));

        if (Math.Abs(d) < 1e-10)
        {
            throw new ArgumentException("Three points are collinear, cannot define a circle");
        }

        double ux = ((p1.X * p1.X + p1.Y * p1.Y) * (p2.Y - p3.Y) +
                     (p2.X * p2.X + p2.Y * p2.Y) * (p3.Y - p1.Y) +
                     (p3.X * p3.X + p3.Y * p3.Y) * (p1.Y - p2.Y)) / d;

        double uy = ((p1.X * p1.X + p1.Y * p1.Y) * (p3.X - p2.X) +
                     (p2.X * p2.X + p2.Y * p2.Y) * (p1.X - p3.X) +
                     (p3.X * p3.X + p3.Y * p3.Y) * (p2.X - p1.X)) / d;

        return new Point2D(ux, uy);
    }

    private static double CalculateSweepAngle(double startAngle, double endAngle, double thirdAngle)
    {
        double NormalizeAngle(double angle)
        {
            while (angle < 0) angle += 360;
            while (angle >= 360) angle -= 360;
            return angle;
        }

        startAngle = NormalizeAngle(startAngle);
        endAngle = NormalizeAngle(endAngle);
        thirdAngle = NormalizeAngle(thirdAngle);

        double sweep = endAngle - startAngle;

        if (sweep < 0) sweep += 360;

        double thirdRelative = thirdAngle - startAngle;
        if (thirdRelative < 0) thirdRelative += 360;

        if (thirdRelative > sweep)
        {
            sweep = sweep - 360;
        }

        return sweep;
    }
}
