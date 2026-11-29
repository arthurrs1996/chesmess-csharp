using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace ChessMess.Views;

public partial class MessageWindow : Window
{
    private readonly bool yesNo;

    public MessageWindow() => InitializeComponent();

    public MessageWindow(string title, string message, bool yesNo) : this()
    {
        this.yesNo = yesNo;
        Title = title;
        Body.Text = message;
        YesButton.IsVisible = yesNo;
        NoButton.IsVisible = yesNo;
        OkButton.IsVisible = !yesNo;
        KeyDown += OnKeyDown;
    }

    public static Task ShowError(Window owner, string message) =>
        Show(owner, "Gegevens controleren", message);

    public static async Task Show(Window owner, string title, string message)
    {
        var window = new MessageWindow(title, message, yesNo: false);
        await window.ShowDialog(owner);
    }

    public static async Task<bool> Confirm(Window owner, string message, string title)
    {
        var window = new MessageWindow(title, message, yesNo: true);
        return await window.ShowDialog<bool>(owner);
    }

    private void OnYes(object? sender, RoutedEventArgs e) => Close(true);

    private void OnNo(object? sender, RoutedEventArgs e) => Close(false);

    private void OnOk(object? sender, RoutedEventArgs e) => Close();

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Close(yesNo ? true : null);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Close(yesNo ? false : null);
            e.Handled = true;
        }
    }
}
