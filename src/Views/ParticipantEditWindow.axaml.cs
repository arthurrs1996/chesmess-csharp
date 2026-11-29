using Avalonia.Controls;
using Avalonia.Input;
using ChessMess.Models;
using ChessMess.Services;
using ChessMess.ViewModels;

namespace ChessMess.Views;

public partial class ParticipantEditWindow : Window
{
    public ParticipantEditWindow()
    {
        InitializeComponent();
        KeyDown += OnKeyDown;
    }

    public static async Task<bool> Show(Window owner, TournamentService service, Participant? participant, Action<string> setStatus)
    {
        var model = new ParticipantEditViewModel(service, participant, setStatus);
        var window = new ParticipantEditWindow { DataContext = model };
        model.Attach(window);
        return await window.ShowDialog<bool>(owner);
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not ParticipantEditViewModel model)
            return;
        if (e.Key == Key.Enter)
        {
            model.SaveCommand.Execute(null);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            model.CancelCommand.Execute(null);
            e.Handled = true;
        }
    }
}
