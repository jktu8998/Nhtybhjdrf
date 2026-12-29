namespace Core.Route;

using Core.Game;
using Core.Models;


public sealed class PassiveRouteGenerator : IRouteGenerator
{
    private readonly Random _random;
    private Direction? _lastDirection;

  
    public PassiveRouteGenerator(Random? random = null)
    {
        _random = random ?? Random.Shared;
    }

    public RouteStep Next(GameState state, SessionSettings settings)
    {
        // Страховка от тупика ДО выбора направления — после неё Next всегда
        // имеет хотя бы один валидный ход (поле ≥ 3×3, у любой клетки ≥ 2 соседей).
        state.ResetHistoryIfDeadlocked();

        var candidates = new List<(Direction Direction, int Visits)>(4);
        foreach (var direction in Enum.GetValues<Direction>())
        {
            var target = state.Position.Move(direction);
            if (MoveValidator.IsValid(target, settings, state.VisitCounts))
                candidates.Add((direction, state.VisitsOf(target)));
        }

        // Сюда попадаем только при сломанном инварианте (например, MaxVisitsPerCell = 0
        // из невалидных настроек) — падаем громко, а не возвращаем случайный ход.
        if (candidates.Count == 0)
            throw new InvalidOperationException(
                "Нет валидных ходов после сброса истории — нарушен инвариант GameState.");

        // Запрет повторов включён: выбираем случайно среди наименее посещённых.
        // Нетронутые клетки всегда выигрывают у посещённых один раз, поэтому
        // маршрут сначала покрывает всё поле, затем проходит его второй раз
        // в другом случайном порядке — длинные траектории, тупики редки.
        // Запрет выключен: равномерный случайный выбор среди соседей в поле .
        if (settings.ForbidRevisits)
        {
            int minVisits = candidates.Min(c => c.Visits);
            candidates.RemoveAll(c => c.Visits > minVisits);
        }

        var chosen = candidates[_random.Next(candidates.Count)].Direction;

        bool isRepeat = _lastDirection == chosen;
        _lastDirection = chosen;
        return new RouteStep(chosen, isRepeat);
    }

    public void ResetRepeat() => _lastDirection = null;
}