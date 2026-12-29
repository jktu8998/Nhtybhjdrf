namespace Core.Models;

/// <summary>
/// Координата клетки на сетке. Row растёт вниз, Col — вправо (как в матрице).
/// </summary>
public readonly record struct GridPosition(int Row, int Col)
{
    public GridPosition Move(Direction direction) => direction switch
    {
        Direction.Up    => this with { Row = Row - 1 },
        Direction.Down  => this with { Row = Row + 1 },
        Direction.Left  => this with { Col = Col - 1 },
        Direction.Right => this with { Col = Col + 1 },
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public bool IsWithin(int size) =>
        Row >= 0 && Row < size && Col >= 0 && Col < size;
}