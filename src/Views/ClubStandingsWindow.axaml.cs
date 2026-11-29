using Avalonia.Controls;
using ChessMess.Services;
using ChessMess.ViewModels;

namespace ChessMess.Views;

public partial class ClubStandingsWindow : Window
{
    public ClubStandingsWindow() => InitializeComponent();

    public static async Task Show(Window owner, TournamentService service)
    {
        var window = new ClubStandingsWindow { DataContext = new ClubStandingsViewModel(service) };
        await window.ShowDialog(owner);
    }
}
