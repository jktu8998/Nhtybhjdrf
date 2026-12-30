using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Game;
using Core.Models;

namespace AvaloniaUI.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly GameState _state;

    public int GridSize { get; }

    [ObservableProperty] private GridPosition _position;
    [ObservableProperty] private string _lastArrow = "";
    [ObservableProperty] private int _moves;
    [ObservableProperty] private int _errors;
    [ObservableProperty] private bool _lastMoveRejected;

    // Отклонённый ход (выход за границу) подсвечиваем красным —
    // визуальный аналог будущего звука ошибки.
    public IBrush ArrowBrush => LastMoveRejected ? Brushes.IndianRed : Brushes.White;

    public MainWindowViewModel()
    {
        var settings = new SessionSettings { GridSize = 3, ForbidRevisits = false };
        GridSize = settings.GridSize;
        _state = new GameState(settings, new GridPosition(1, 1)); // центр 3×3
        _position = _state.Position;
    }

    partial void OnLastMoveRejectedChanged(bool value) =>
        OnPropertyChanged(nameof(ArrowBrush));

    // Единственная точка входа для движения: позже её же будет вызывать
    // GameSession по тику метронома  или по вводу пользователя.
    public void Move(Direction direction)
    {
        bool accepted = _state.TryApplyMove(direction);

        Position = _state.Position;
        Moves = _state.Moves;
        Errors = _state.Errors;
        LastArrow = direction switch
        {
            Direction.Up => "↑",
            Direction.Down => "↓",
            Direction.Left => "←",
            Direction.Right => "→",
            _ => ""
        };
        LastMoveRejected = !accepted;
    }
}
