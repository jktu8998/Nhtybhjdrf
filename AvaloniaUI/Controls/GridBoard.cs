using System;

namespace AvaloniaUI.Controls;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Core.Models;


public class GridBoard : Control
{
    public static readonly StyledProperty<int> GridSizeProperty =
        AvaloniaProperty.Register<GridBoard, int>(nameof(GridSize), 3);

    public static readonly StyledProperty<GridPosition> PositionProperty =
        AvaloniaProperty.Register<GridBoard, GridPosition>(nameof(Position));

    private static readonly IBrush BoatBrush = new SolidColorBrush(Color.Parse("#FFFFFF"));
    private static readonly Pen LinePen = new(new SolidColorBrush(Color.Parse("#3A3A3A")), 1);

    static GridBoard()
    {
        // Без AffectsRender смена позиции не вызывала бы перерисовку —
        // контрол не знает, что свойства влияют на визуал.
        AffectsRender<GridBoard>(GridSizeProperty, PositionProperty);
    }

    public int GridSize
    {
        get => GetValue(GridSizeProperty);
        set => SetValue(GridSizeProperty, value);
    }

    public GridPosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        int size = GridSize;
        if (size <= 0) return;

        // Квадратное поле, вписанное в доступную область и центрированное.
        double side = Math.Min(Bounds.Width, Bounds.Height);
        double cell = side / size;
        double ox = (Bounds.Width - side) / 2;
        double oy = (Bounds.Height - side) / 2;

        for (int i = 0; i <= size; i++)
        {
            double x = ox + i * cell;
            double y = oy + i * cell;
            context.DrawLine(LinePen, new Point(x, oy), new Point(x, oy + side));
            context.DrawLine(LinePen, new Point(ox, y), new Point(ox + side, y));
        }

        double cx = ox + (Position.Col + 0.5) * cell;
        double cy = oy + (Position.Row + 0.5) * cell;
        DrawBoat(context, cx, cy, cell);
    }

    // Силуэт кораблика: трапеция-корпус + треугольный парус.
    // Все координаты — доли клетки, поэтому масштаб меняется вместе с сеткой.
    private static void DrawBoat(DrawingContext context, double cx, double cy, double s)
    {
        var hull = new StreamGeometry();
        using (var g = hull.Open())
        {
            g.BeginFigure(new Point(cx - 0.32 * s, cy + 0.08 * s), true);
            g.LineTo(new Point(cx + 0.32 * s, cy + 0.08 * s));
            g.LineTo(new Point(cx + 0.18 * s, cy + 0.30 * s));
            g.LineTo(new Point(cx - 0.18 * s, cy + 0.30 * s));
            g.EndFigure(true);
        }
        context.DrawGeometry(BoatBrush, null, hull);

        var sail = new StreamGeometry();
        using (var g = sail.Open())
        {
            g.BeginFigure(new Point(cx, cy - 0.34 * s), true);
            g.LineTo(new Point(cx, cy + 0.02 * s));
            g.LineTo(new Point(cx + 0.26 * s, cy + 0.02 * s));
            g.EndFigure(true);
        }
        context.DrawGeometry(BoatBrush, null, sail);
    }
}