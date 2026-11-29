using System.Collections.ObjectModel;
using Avalonia.Controls;
using ChessMess.Services;
using ChessMess.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ChessMess.ViewModels;

public partial class ClubViewModel : ObservableObject
{
    private readonly TournamentService service;
    private readonly Action refreshStandings;
    private Window? owner;

    public ObservableCollection<ClubRow> Clubs { get; } = [];

    [ObservableProperty] private ClubRow? selected;

    public ClubViewModel(TournamentService service, Action refreshStandings)
    {
        this.service = service;
        this.refreshStandings = refreshStandings;
        Reload();
    }

    public void Attach(Window window) => owner = window;

    [RelayCommand]
    private async Task Add()
    {
        string? name = await PromptWindow.Ask(Owner, "Clubnaam:");
        if (name != null)
            await Try(() => service.AddClub(name));
        Reload();
    }

    [RelayCommand]
    private async Task Rename()
    {
        if (Selected == null)
        {
            await MessageWindow.ShowError(Owner, "Selecteer eerst een club.");
            return;
        }

        int id = Selected.Id;
        string? name = await PromptWindow.Ask(Owner, "Clubnaam:", service.Clubs.First(club => club.Id == id).Name);
        if (name != null)
            await Try(() => service.UpdateClub(id, name));
        Reload();
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (Selected == null)
        {
            await MessageWindow.ShowError(Owner, "Selecteer eerst een club.");
            return;
        }

        int id = Selected.Id;
        if (await MessageWindow.Confirm(Owner, "Weet je zeker dat je deze club wilt verwijderen?", "Club verwijderen"))
            await Try(() => service.RemoveClub(id));
        Reload();
    }

    [RelayCommand]
    private void Close() => Owner.Close();

    private async Task Try(Action action)
    {
        try
        {
            action();
            refreshStandings();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            await MessageWindow.ShowError(Owner, ex.Message);
        }
    }

    private void Reload()
    {
        Clubs.Clear();
        foreach (var club in service.Clubs)
            Clubs.Add(new ClubRow
            {
                Id = club.Id,
                Name = club.Name,
                Count = service.Participants.Count(participant => participant.ClubId == club.Id)
            });
    }

    private Window Owner => owner ?? throw new InvalidOperationException("Het clubvenster is nog niet gekoppeld.");
}
