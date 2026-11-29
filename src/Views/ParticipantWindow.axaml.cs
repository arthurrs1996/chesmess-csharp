using Avalonia.Controls;
using ChessMess.Models;
using ChessMess.Services;
using ChessMess.ViewModels;

namespace ChessMess.Views;

public partial class ParticipantWindow : Window
{
    public ParticipantWindow() => InitializeComponent();

    public static async Task Show(Window owner, TournamentService service, Action refreshStandings, Action<string> setStatus)
    {
        var model = new ParticipantViewModel(service, refreshStandings, setStatus);
        var window = new ParticipantWindow { DataContext = model };
        model.Attach(window);
        await window.ShowDialog(owner);
    }
}
