using Core.Models;

namespace Core.Game;

public static class MoveValidator
{
    // IReadOnlySet, а не HashSet: валидатору нужен только Contains,
    // и он не должен иметь возможности мутировать историю GameState.
    public static bool IsValid(
        GridPosition target,
        SessionSettings settings,
        IReadOnlyDictionary<GridPosition, int> visitCounts)
    {
        if (!target.IsWithin(settings.GridSize))
            return false;

        if (!settings.ForbidRevisits)
            return true;

        return visitCounts.GetValueOrDefault(target) < settings.MaxVisitsPerCell;
    }
}