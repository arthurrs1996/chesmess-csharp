using System.Collections.ObjectModel;
using Avalonia.Controls;
using ChessMess.Models;
using ChessMess.Services;
using ChessMess.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ChessMess.ViewModels;

public partial class ParticipantViewModel : ObservableObject
{
    private readonly TournamentService service;
    private readonly Action refreshStandings;
    private readonly Action<string> setStatus;
    private Window? owner;

    public ObservableCollection<ParticipantRow> Participants { get; } = [];

    [ObservableProperty] private ParticipantRow? selected;

    public ParticipantViewModel(TournamentService service, Action refreshStandings, Action<string> setStatus)
    {
        this.service = service;
        this.refreshStandings = refreshStandings;
        this.setStatus = setStatus;
        Reload();
    }

    public void Attach(Window window) => owner = window;

    [RelayCommand]
    private async Task Add()
    {
        if (service.Clubs.Count == 0)
        {
            await MessageWindow.ShowError(Owner, "Voeg eerst een club toe voordat je deelnemers registreert.");
            return;
        }

        if (await ParticipantEditWindow.Show(Owner, service, null, setStatus))
        {
            Reload();
            refreshStandings();
        }
    }

    [RelayCommand]
    private async Task Edit()
    {
        if (Selected == null)
        {
            await MessageWindow.ShowError(Owner, "Selecteer eerst een deelnemer.");
            return;
        }

        var participant = service.Participants.First(item => item.Id == Selected.Id);
        if (await ParticipantEditWindow.Show(Owner, service, participant, setStatus))
        {
            Reload();
            refreshStandings();
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (Selected == null)
        {
            await MessageWindow.ShowError(Owner, "Selecteer eerst een deelnemer.");
            return;
        }

        int id = Selected.Id;
        if (await MessageWindow.Confirm(Owner, "Verwijder deze deelnemer en uitslagen?", "Deelnemer verwijderen"))
            await Try(() => service.RemoveParticipant(id));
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
        Participants.Clear();
        foreach (var participant in service.Participants)
        {
            Participants.Add(new ParticipantRow
            {
                Id = participant.Id,
                Name = participant.Name,
                Age = participant.Age,
                Category = participant.Category.ToString(),
                Club = service.Clubs.FirstOrDefault(club => club.Id == participant.ClubId)?.Name ?? "-",
                Number = participant.Number,
                Games = service.GetPlayedGameCount(participant.Id),
                Score = TournamentService.FormatScore(service.GetTotalScore(participant.Id)),
                Solkoff = TournamentService.FormatScore(service.GetSolkoffPoints(participant.Id)),
                SonnebornBerger = TournamentService.FormatScore(service.GetSonnebornBergerPoints(participant.Id))
            });
        }
    }

    private Window Owner => owner ?? throw new InvalidOperationException("Het deelnemersvenster is nog niet gekoppeld.");
}

public partial class ParticipantEditViewModel : ObservableObject
{
    private readonly TournamentService service;
    private readonly Participant? participant;
    private readonly Action<string> setStatus;
    private Window? owner;

    public IReadOnlyList<Club> Clubs { get; }

    [ObservableProperty] private string name = "";
    [ObservableProperty] private Club? selectedClub;
    [ObservableProperty] private decimal age = 10;
    [ObservableProperty] private string category = "";
    [ObservableProperty] private decimal number = 1;

    public string Title => participant == null ? "Deelnemer toevoegen" : "Deelnemer wijzigen";

    public ParticipantEditViewModel(TournamentService service, Participant? participant, Action<string> setStatus)
    {
        this.service = service;
        this.participant = participant;
        this.setStatus = setStatus;
        Clubs = service.Clubs.ToList();
        Name = participant?.Name ?? "";
        Age = participant?.Age ?? 10;
        Number = participant?.Number ?? 1;
        SelectedClub = participant == null
            ? Clubs.FirstOrDefault()
            : Clubs.FirstOrDefault(item => item.Id == participant.ClubId) ?? Clubs.FirstOrDefault();
        Category = CategoryExtensions.FromAge((int)Age).ToString();
    }

    public void Attach(Window window) => owner = window;

    partial void OnAgeChanged(decimal value) => Category = CategoryExtensions.FromAge((int)value).ToString();

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            var selected = SelectedClub ?? throw new ArgumentException("Selecteer een club.");
            if (participant == null)
                service.AddParticipant(Name, selected.Id, (int)Age, (int)Number);
            else
                service.UpdateParticipant(participant.Id, Name, selected.Id, (int)Age, (int)Number);
            setStatus("Deelnemer bijgewerkt.");
            Owner.Close(true);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            await MessageWindow.ShowError(Owner, "Controleer de gegevens: " + ex.Message);
        }
    }

    [RelayCommand]
    private void Cancel() => Owner.Close(false);

    private Window Owner => owner ?? throw new InvalidOperationException("Het bewerkvenster is nog niet gekoppeld.");
}
