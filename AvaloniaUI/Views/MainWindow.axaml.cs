using Avalonia.Controls;
using Avalonia.Input;
using AvaloniaUI.ViewModels;
using Core.Models;

namespace AvaloniaUI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // Клавиши ловим на окне, а не на контролах: фокус не нужен,
    // и позже сюда же добавятся NumPad 1–9 для чекпоинтов.
    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm) return;

        Direction? direction = e.Key switch
        {
            Key.Up => Direction.Up,
            Key.Down => Direction.Down,
            Key.Left => Direction.Left,
            Key.Right => Direction.Right,
            _ => null
        };

        if (direction is null) return;

        vm.Move(direction.Value);
        e.Handled = true;
    }
}
