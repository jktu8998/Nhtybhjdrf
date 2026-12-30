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
    [ObservableProperty] private bool _isFieldVisible = true;

    // Отклонённый ход (выход за границу) подсвечиваем красным —
    // визуальный аналог будущего звука ошибки.
    public IBrush ArrowBrush => LastMoveRejected ? Brushes.IndianRed : Brushes.White;

    public string FieldButtonText => IsFieldVisible ? " вкл" : " выкл";

    // Инверсия для XAML: крупная стрелка видна только когда поле скрыто.
    public bool IsFieldHidden => !IsFieldVisible;

    public MainWindowViewModel()
    {
        var settings = new SessionSettings { GridSize = 3, ForbidRevisits = false };
        GridSize = settings.GridSize;
        _state = new GameState(settings, new GridPosition(1, 1)); // центр 3×3
        _position = _state.Position;
    }

    partial void OnLastMoveRejectedChanged(bool value) =>
        OnPropertyChanged(nameof(ArrowBrush));

    partial void OnIsFieldVisibleChanged(bool value)
    {
        OnPropertyChanged(nameof(FieldButtonText));
        OnPropertyChanged(nameof(IsFieldHidden));
    }

    // Единственная точка входа для движения: позже её же будет вызывать
    // GameSession по тику метронома (пассив) или по вводу пользователя (актив).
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