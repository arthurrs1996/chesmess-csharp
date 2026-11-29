using Avalonia.Controls;
using ChessMess.Services;
using ChessMess.ViewModels;

namespace ChessMess.Views;

public partial class RoundWindow : Window
{
    public RoundWindow() => InitializeComponent();

    public static async Task Show(Window owner, TournamentService service, int round, bool readOnly, Action refreshStandings, Action<string> setStatus)
    {
        if (service.GetRoundGames(round).Count == 0)
        {
            await MessageWindow.ShowError(owner, "Er zijn nog geen rondes gegenereerd.");
            return;
        }

        var model = new RoundViewModel(service, round, readOnly, refreshStandings, setStatus);
        var window = new RoundWindow { DataContext = model };
        model.Attach(window);
        await window.ShowDialog(owner);
    }
}
