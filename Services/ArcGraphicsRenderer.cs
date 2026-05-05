using ArcDrawer.Interfaces;
using ArcDrawer.Models;
using System.Drawing.Drawing2D;

namespace ArcDrawer.Services;

public class ArcGraphicsRenderer : IGraphicsRenderer
{
    private readonly ICoordinateTransformer _transformer;

    public ArcGraphicsRenderer(ICoordinateTransformer transformer)
    {
        _transformer = transformer ?? throw new ArgumentNullException(nameof(transformer));
    }

    public void Render(Graphics graphics, Arc arc, Rectangle bounds)
    {
        graphics.Clear(Color.White);

        const double padding = 0.1;
        double availableWidth = bounds.Width * (1 - 2 * padding);
        double availableHeight = bounds.Height * (1 - 2 * padding);

        double scaleX = availableWidth / (2 * arc.Radius);
        double scaleY = availableHeight / (2 * arc.Radius);
        double scale = Math.Min(scaleX, scaleY);

        Point2D offset = arc.Center;

        RenderCoordinateSystem(graphics, bounds);

        var screenCenter = _transformer.WorldToScreen(arc.Center, bounds, scale, offset);
        float screenRadius = (float)(arc.Radius * scale);

        var rect = new RectangleF(
            (float)(screenCenter.X - screenRadius),
            (float)(screenCenter.Y - screenRadius),
            screenRadius * 2,
            screenRadius * 2);

        using var arcPen = new Pen(Color.Red, 3);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        float winFormsStartAngle = -(float)arc.StartAngle;
        float winFormsSweepAngle = -(float)arc.SweepAngle;
        graphics.DrawArc(arcPen, rect, winFormsStartAngle, winFormsSweepAngle);

        RenderPoint(graphics, arc.StartPoint, bounds, "Start", scale, offset, Color.Green);
        RenderPoint(graphics, arc.EndPoint, bounds, "End", scale, offset, Color.Blue);
        RenderPoint(graphics, arc.ThirdPoint, bounds, "Third", scale, offset, Color.Orange);
        RenderPoint(graphics, arc.Center, bounds, "Center", scale, offset, Color.Purple);

        DrawInfoPanel(graphics, arc);
    }

    private void RenderPoint(Graphics graphics, Point2D point, Rectangle bounds, string label, double scale, Point2D offset, Color color)
    {
        var screenPoint = _transformer.WorldToScreen(point, bounds, scale, offset);
        float x = (float)screenPoint.X;
        float y = (float)screenPoint.Y;

        const int radius = 5;
        graphics.FillEllipse(new SolidBrush(color), x - radius, y - radius, radius * 2, radius * 2);
        graphics.DrawEllipse(new Pen(Color.Black, 1), x - radius, y - radius, radius * 2, radius * 2);

        using var font = new Font("Arial", 9);
        using var brush = new SolidBrush(Color.Black);
        graphics.DrawString($"{label}: {point}", font, brush, x + 8, y - 8);
    }

    private void RenderCoordinateSystem(Graphics graphics, Rectangle bounds)
    {
        using var gridPen = new Pen(Color.LightGray, 1);
        using var axisPen = new Pen(Color.Black, 1);

        int centerX = bounds.Width / 2;
        int centerY = bounds.Height / 2;

        graphics.DrawLine(axisPen, centerX, 0, centerX, bounds.Height);
        graphics.DrawLine(axisPen, 0, centerY, bounds.Width, centerY);

        for (int i = centerX % 50; i < bounds.Width; i += 50)
        {
            graphics.DrawLine(gridPen, i, 0, i, bounds.Height);
        }
        for (int i = centerY % 50; i < bounds.Height; i += 50)
        {
            graphics.DrawLine(gridPen, 0, i, bounds.Width, i);
        }

        using var font = new Font("Arial", 8);
        using var brush = new SolidBrush(Color.Gray);
        graphics.DrawString("X", font, brush, bounds.Width - 15, centerY + 5);
        graphics.DrawString("Y", font, brush, centerX + 5, 5);
    }

    private static void DrawInfoPanel(Graphics graphics, Arc arc)
    {
        using var font = new Font("Arial", 10, FontStyle.Bold);
        using var brush = new SolidBrush(Color.Black);
        using var bgBrush = new SolidBrush(Color.FromArgb(240, 240, 240));

        string[] lines = {
            "ARC INFORMATION",
            $"Center: {arc.Center}",
            $"Radius: {arc.Radius:F3}",
            $"Start Angle: {arc.StartAngle:F1}°",
            $"Sweep Angle: {arc.SweepAngle:F1}°",
        };

        float lineHeight = font.GetHeight(graphics) + 2;
        float panelHeight = lines.Length * lineHeight + 10;
        float panelWidth = 250;

        graphics.FillRectangle(bgBrush, 5, 5, panelWidth, panelHeight);
        graphics.DrawRectangle(new Pen(Color.Gray), 5, 5, panelWidth, panelHeight);

        float y = 10;
        for (int i = 0; i < lines.Length; i++)
        {
            using var lineFont = i == 0 ? new Font("Arial", 10, FontStyle.Bold) : new Font("Arial", 9);
            graphics.DrawString(lines[i], lineFont, brush, 10, y);
            y += lineHeight;
        }
    }
}
