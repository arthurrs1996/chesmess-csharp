using Avalonia.Controls;
using ChessMess.Services;
using ChessMess.ViewModels;

namespace ChessMess.Views;

public partial class ClubWindow : Window
{
    public ClubWindow() => InitializeComponent();

    public static async Task Show(Window owner, TournamentService service, Action refreshStandings)
    {
        var model = new ClubViewModel(service, refreshStandings);
        var window = new ClubWindow { DataContext = model };
        model.Attach(window);
        await window.ShowDialog(owner);
    }
}
