using Avalonia.Controls;
using ChessMess.Services;
using ChessMess.ViewModels;

namespace ChessMess.Views;

public partial class RoundBrowserWindow : Window
{
    public RoundBrowserWindow() => InitializeComponent();

    public static async Task Show(Window owner, TournamentService service, Func<int, Task> editRound)
    {
        if (service.LastGeneratedRound == 0)
        {
            await MessageWindow.ShowError(owner, "Er zijn nog geen rondes gegenereerd.");
            return;
        }

        var window = new RoundBrowserWindow { DataContext = new RoundBrowserViewModel(service, editRound) };
        await window.ShowDialog(owner);
    }
}
