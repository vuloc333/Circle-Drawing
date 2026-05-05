namespace ArcDrawer.Models;

public readonly record struct Arc(
    Point2D Center,
    double Radius,
    double StartAngle,
    double SweepAngle,
    Point2D StartPoint,
    Point2D EndPoint,
    Point2D ThirdPoint
);
