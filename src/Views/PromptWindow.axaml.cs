using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace ChessMess.Views;

public partial class PromptWindow : Window
{
    public PromptWindow() => InitializeComponent();

    public PromptWindow(string message, string initial) : this()
    {
        Title = message;
        Input.Text = initial;
        KeyDown += OnKeyDown;
    }

    public static async Task<string?> Ask(Window owner, string message, string initial = "")
    {
        var window = new PromptWindow(message, initial);
        bool accepted = await window.ShowDialog<bool>(owner);
        return accepted ? window.Input.Text ?? "" : null;
    }

    private void OnOk(object? sender, RoutedEventArgs e) => Close(true);

    private void OnCancel(object? sender, RoutedEventArgs e) => Close(false);

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Close(true);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Close(false);
            e.Handled = true;
        }
    }
}
