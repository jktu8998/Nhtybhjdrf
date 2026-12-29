namespace Core.Models;

/// <param name="Expected">Реальная клетка, где находится кораблик.</param>
/// <param name="Actual">Клетка, которую выбрал пользователь на чекпоинте.</param>
public sealed record CheckpointResult(GridPosition Expected, GridPosition Actual)
{
    public bool IsCorrect => Expected == Actual;
}