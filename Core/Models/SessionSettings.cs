namespace Core.Models;

public sealed record SessionSettings
{
    public int GridSize { get; init; } = 3;
    public int TotalSeconds { get; init; } = 240;
    public int CheckpointIntervalSeconds { get; init; } = 30;
    public int StartBpm { get; init; } = 40;
    public int EndBpm { get; init; } = 140;
    public bool ForbidRevisits { get; init; } = false;
    public bool IsPassiveMode { get; init; } = true;
    
    // Лимит посещений одной клетки за отрезок (работает только при ForbidRevisits = true).
    // 1 = строгий запрет повторов из исходного ТЗ, 2 = каждая клетка до двух раз.
    public int MaxVisitsPerCell { get; init; } = 2;
}