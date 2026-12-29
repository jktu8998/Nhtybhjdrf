
namespace Core.Game;

using Core.Models;


public sealed class GameState
{
    private readonly SessionSettings _settings;
    private readonly Dictionary<GridPosition, int> _visitCounts;

    public GameState(SessionSettings settings, GridPosition start)
    {
        _settings = settings;
        Position = start;
        // Стартовая клетка уже посещена один раз — кораблик на ней стоит.
        _visitCounts = new Dictionary<GridPosition, int> { [start] = 1 };
    }

    public GridPosition Position { get; private set; }
    public int Moves { get; private set; }
    public int Errors { get; private set; }
    public int Misses { get; private set; }

    public IReadOnlyDictionary<GridPosition, int> VisitCounts => _visitCounts;

    public bool IsVisited(GridPosition position) => _visitCounts.ContainsKey(position);

    public int VisitsOf(GridPosition position) => _visitCounts.GetValueOrDefault(position);

    public bool TryApplyMove(Direction direction)
    {
        var target = Position.Move(direction);

        if (!MoveValidator.IsValid(target, _settings, _visitCounts))
        {
            Errors++;
            return false;
        }

        Position = target;
        // Increment вместо Add: второе посещение легально, третье отклонит валидатор.
        _visitCounts[target] = VisitsOf(target) + 1;
        Moves++;
        return true;
    }

    public void RecordMiss() => Misses++;

    public void ResetHistory()
    {
        _visitCounts.Clear();
        _visitCounts[Position] = 1;
    }

    // Тупик теперь = все соседи в пределах поля исчерпали лимит посещений.
    // Вызывать ДО выбора направления, как и раньше.
    public bool ResetHistoryIfDeadlocked()
    {
        if (!_settings.ForbidRevisits)
            return false;

        foreach (var direction in Enum.GetValues<Direction>())
        {
            var neighbor = Position.Move(direction);
            if (MoveValidator.IsValid(neighbor, _settings, _visitCounts))
                return false;
        }

        ResetHistory();
        return true;
    }
}