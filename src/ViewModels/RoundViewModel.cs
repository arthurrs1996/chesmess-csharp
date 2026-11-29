using System.Collections.ObjectModel;
using Avalonia.Controls;
using ChessMess.Services;
using ChessMess.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ChessMess.ViewModels;

public partial class RoundViewModel : ObservableObject
{
    private readonly TournamentService service;
    private readonly int round;
    private readonly bool readOnly;
    private readonly Action refreshStandings;
    private readonly Action<string> setStatus;
    private Window? owner;

    public ObservableCollection<GameRow> Games { get; } = [];
    public string[] Scores { get; } = ["1 - 0", "0,5 - 0,5", "0 - 1"];
    public string Title => $"Ronde {round}";
    public string SaveText => readOnly ? "Uitslag wijzigen" : "Uitslag opslaan";

    [ObservableProperty] private GameRow? selectedGame;
    [ObservableProperty] private int scoreIndex = 1;
    [ObservableProperty] private bool saveEnabled = true;
    [ObservableProperty] private string totals = "";

    public RoundViewModel(TournamentService service, int round, bool readOnly, Action refreshStandings, Action<string> setStatus)
    {
        this.service = service;
        this.round = round;
        this.readOnly = readOnly;
        this.refreshStandings = refreshStandings;
        this.setStatus = setStatus;
        LoadGames();
        if (Games.Count > 0)
            SelectedGame = Games[0];
    }

    public void Attach(Window window) => owner = window;

    partial void OnSelectedGameChanged(GameRow? value) => ApplySelection();

    [RelayCommand]
    private async Task SaveScore()
    {
        if (SelectedGame is not { } game)
        {
            await MessageWindow.ShowError(Owner, "Selecteer eerst een partij.");
            return;
        }

        if (game.ParticipantOneId <= 0 || game.ParticipantTwoId <= 0)
        {
            await MessageWindow.ShowError(Owner, "Bye-partijen worden automatisch verwerkt.");
            return;
        }

        double scoreOne = ScoreIndex switch { 0 => 1, 1 => .5, _ => 0 };
        try
        {
            if (readOnly)
                service.EditGameScore(round, game.Table, game.ParticipantOneId, game.ParticipantTwoId, scoreOne, 1 - scoreOne);
            else
                service.RecordGameScore(round, game.Table, game.ParticipantOneId, game.ParticipantTwoId, scoreOne, 1 - scoreOne);

            int index = Games.IndexOf(game);
            LoadGames();
            if (index >= 0 && index < Games.Count)
                SelectedGame = Games[index];
            refreshStandings();
            ApplySelection();
            setStatus($"Uitslag opgeslagen voor ronde {round}.");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            await MessageWindow.ShowError(Owner, ex.Message);
        }
    }

    [RelayCommand]
    private void Close() => Owner.Close();

    private void LoadGames()
    {
        var games = service.GetRoundGames(round);
        Games.Clear();
        foreach (var row in GameRows.From(service, games))
            Games.Add(row);
        Totals = GameRows.Totals(service, round, games);
    }

    private void ApplySelection()
    {
        if (SelectedGame is not { } game)
            return;

        bool real = game.ParticipantOneId > 0 && game.ParticipantTwoId > 0;
        SaveEnabled = readOnly ? game.IsComplete && real : !game.IsComplete && real;
        ScoreIndex = !game.ScoreOneValue.HasValue ? 1 : game.ScoreOneValue.Value == 1 ? 0 : game.ScoreOneValue.Value == 0 ? 2 : 1;
    }

    private Window Owner => owner ?? throw new InvalidOperationException("Het rondevenster is nog niet gekoppeld.");
}

public partial class RoundBrowserViewModel : ObservableObject
{
    private readonly TournamentService service;
    private readonly Func<int, Task> editRound;

    public ObservableCollection<int> Rounds { get; } = [];
    public ObservableCollection<GameRow> Games { get; } = [];

    [ObservableProperty] private int selectedRound;

    public RoundBrowserViewModel(TournamentService service, Func<int, Task> editRound)
    {
        this.service = service;
        this.editRound = editRound;
        int last = service.LastGeneratedRound;
        for (int round = 1; round <= last; round++)
            Rounds.Add(round);
        SelectedRound = last;
    }

    partial void OnSelectedRoundChanged(int value) => ShowSelected();

    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedRound <= 0)
            return;
        await editRound(SelectedRound);
        ShowSelected();
    }

    private void ShowSelected()
    {
        Games.Clear();
        if (SelectedRound <= 0)
            return;
        foreach (var row in GameRows.From(service, service.GetRoundGames(SelectedRound)))
            Games.Add(row);
    }
}

public sealed class ClubStandingsViewModel
{
    public ObservableCollection<ClubStandingRow> Standings { get; } = [];

    public ClubStandingsViewModel(TournamentService service)
    {
        int rank = 1;
        foreach (var standing in service.CurrentClubStandings())
        {
            Standings.Add(new ClubStandingRow
            {
                Rank = rank++,
                Name = standing.Name,
                Participants = standing.ParticipantCount,
                Score = TournamentService.FormatScore(standing.TotalScore)
            });
        }
    }
}
