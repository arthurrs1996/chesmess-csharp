using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ChessMess.Services;
using ChessMess.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ChessMess.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly TournamentService service = new();
    private Window? owner;
    private string? currentPath;

    public ObservableCollection<StandingRow> Standings { get; } = [];

    [ObservableProperty] private string status = "";
    [ObservableProperty] private string roundStatus = "";
    [ObservableProperty] private string nextRoundText = "Start ronde 1";
    [ObservableProperty] private bool nextRoundEnabled;

    public void Attach(Window window) => owner = window;

    public async Task Start()
    {
        string? loadedFrom = await TryLoadDefault();
        Refresh();
        if (loadedFrom is not null)
            Status = "Gegevens geladen uit " + loadedFrom;
    }

    [RelayCommand]
    private async Task ManageClubs() => await ClubWindow.Show(Owner, service, Refresh);

    [RelayCommand]
    private async Task ManageParticipants() =>
        await ParticipantWindow.Show(Owner, service, Refresh, message => Status = message);

    [RelayCommand]
    private async Task Save()
    {
        var pick = await TournamentFiles.PickSavePath(Owner, currentPath);
        if (pick is FilePick.Cancelled)
            return;
        if (pick is not FilePick.Local local)
        {
            await MessageWindow.ShowError(Owner, "Opslaan mislukt: het gekozen bestand heeft geen lokaal pad.");
            return;
        }

        try
        {
            service.SaveToFile(local.Path);
            currentPath = local.Path;
            Status = "Opgeslagen in " + local.Path;
        }
        catch (Exception ex)
        {
            await MessageWindow.ShowError(Owner, "Opslaan mislukt: " + ex.Message);
        }
    }

    [RelayCommand]
    private async Task Load()
    {
        if (HasTournamentData() && !await MessageWindow.Confirm(Owner, "Het huidige toernooi wordt vervangen. Doorgaan?", "Toernooi laden"))
            return;

        var pick = await TournamentFiles.PickOpenPath(Owner, currentPath);
        if (pick is FilePick.Cancelled)
            return;
        if (pick is not FilePick.Local local)
        {
            await MessageWindow.ShowError(Owner, "Laden mislukt: het gekozen bestand heeft geen lokaal pad.");
            return;
        }

        try
        {
            service.LoadFromFile(local.Path);
            if (Path.GetExtension(local.Path).Equals(".db", StringComparison.OrdinalIgnoreCase))
                currentPath = local.Path;
            Refresh();
            Status = "Gegevens geladen uit " + local.Path;
        }
        catch (Exception ex)
        {
            await MessageWindow.ShowError(Owner, "Laden mislukt: " + ex.Message);
        }
    }

    [RelayCommand]
    private async Task EnterResults()
    {
        if (service.LastGeneratedRound == 0)
        {
            await MessageWindow.ShowError(Owner, "Start eerst ronde 1 met de knop Volgende ronde.");
            return;
        }

        await ShowRound(service.LastGeneratedRound, false);
    }

    [RelayCommand]
    private async Task AdvanceRound()
    {
        int last = service.LastGeneratedRound;
        if (last > 0 && !service.IsRoundComplete(last))
        {
            await ShowRound(last, false);
            return;
        }

        if (last == 4)
            return;

        try
        {
            service.GenerateRound(last + 1);
            Refresh();
            Status = $"Ronde {last + 1} gestart.";
            await ShowRound(last + 1, false);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            await MessageWindow.ShowError(Owner, ex.Message);
        }
    }

    [RelayCommand]
    private void RefreshStandings() => Refresh();

    [RelayCommand]
    private async Task ShowClubStandings() => await ClubStandingsWindow.Show(Owner, service);

    [RelayCommand]
    private async Task ViewRounds() =>
        await RoundBrowserWindow.Show(Owner, service, round => ShowRound(round, true));

    [RelayCommand]
    private async Task ShowHelp() => await MessageWindow.Show(Owner, "Help - Chess Mess PRO", HelpText.Body);

    [RelayCommand]
    private void Exit() => Owner.Close();

    private Task ShowRound(int round, bool readOnly) =>
        RoundWindow.Show(Owner, service, round, readOnly, Refresh, message => Status = message);

    private void Refresh()
    {
        Standings.Clear();
        var clubs = service.Clubs.ToDictionary(club => club.Id, club => club.Name);
        int rank = 1;
        foreach (var participant in service.CurrentStandings())
        {
            Standings.Add(new StandingRow
            {
                Rank = rank++,
                Name = participant.Name,
                Club = clubs.GetValueOrDefault(participant.ClubId, "-"),
                Category = participant.Category.ToString(),
                Number = participant.Number,
                Games = service.GetPlayedGameCount(participant.Id),
                Score = TournamentService.FormatScore(participant.TotalScore),
                Solkoff = TournamentService.FormatScore(service.GetSolkoffPoints(participant.Id)),
                SonnebornBerger = TournamentService.FormatScore(service.GetSonnebornBergerPoints(participant.Id))
            });
        }

        UpdateRoundStatus();
        Status = service.ClubCount == 0
            ? "Voeg eerst een club toe."
            : service.ParticipantCount == 0
                ? "Voeg deelnemers toe."
                : "Stand bijgewerkt.";
    }

    private void UpdateRoundStatus()
    {
        int last = service.LastGeneratedRound;
        if (last == 0)
        {
            RoundStatus = "Nog geen ronde gespeeld";
            NextRoundText = "Start ronde 1";
            NextRoundEnabled = service.ParticipantCount > 0;
            return;
        }

        if (service.IsRoundComplete(last))
        {
            RoundStatus = last == 4 ? "Toernooi afgerond · ronde 4 van 4" : $"Ronde {last} van 4 afgerond";
            NextRoundText = last == 4 ? "Toernooi afgerond" : $"Start ronde {last + 1}";
            NextRoundEnabled = last < 4;
            return;
        }

        RoundStatus = $"Ronde {last} van 4 · {service.GetCompletedGameCount(last)} / {service.GetRoundGames(last).Count} partijen";
        NextRoundText = $"Ga verder met ronde {last}";
        NextRoundEnabled = true;
    }

    private async Task<string?> TryLoadDefault()
    {
        string database = TournamentService.DefaultDatabasePath;
        if (File.Exists(database))
            return await LoadPath(database, remember: true);

        foreach (var name in new[] { "chessmess-data.json", "chessmess-data.txt" })
        {
            string legacy = Path.Combine(AppContext.BaseDirectory, name);
            if (!File.Exists(legacy) || await LoadPath(legacy, remember: false) is null)
                continue;

            try
            {
                service.SaveToFile(database);
                currentPath = database;
                return database;
            }
            catch (Exception ex)
            {
                await MessageWindow.ShowError(Owner, "Opslaan mislukt: " + ex.Message);
                return legacy;
            }
        }

        return null;
    }

    private async Task<string?> LoadPath(string path, bool remember)
    {
        try
        {
            service.LoadFromFile(path);
            if (remember)
                currentPath = path;
            return path;
        }
        catch (Exception ex)
        {
            await MessageWindow.ShowError(Owner, "Laden mislukt: " + ex.Message);
            return null;
        }
    }

    private bool HasTournamentData() =>
        service.ClubCount > 0 || service.ParticipantCount > 0 || service.LastGeneratedRound > 0;

    private Window Owner => owner ?? throw new InvalidOperationException("Het hoofdvenster is nog niet gekoppeld.");
}

internal abstract record FilePick
{
    private FilePick() { }
    public sealed record Cancelled : FilePick;
    public sealed record Unavailable : FilePick;
    public sealed record Local(string Path) : FilePick;
}

internal static class TournamentFiles
{
    public static async Task<FilePick> PickSavePath(Window window, string? currentPath)
    {
        var storage = window.StorageProvider;
        var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Toernooi opslaan",
            SuggestedStartLocation = await StartFolder(storage, currentPath),
            SuggestedFileName = currentPath is null ? TournamentService.DatabaseFileName : Path.GetFileName(currentPath),
            DefaultExtension = "db",
            FileTypeChoices =
            [
                new FilePickerFileType("Chess Mess database") { Patterns = ["*.db"] },
                new FilePickerFileType("Alle bestanden") { Patterns = ["*"] }
            ]
        });
        return FromFile(file);
    }

    public static async Task<FilePick> PickOpenPath(Window window, string? currentPath)
    {
        var storage = window.StorageProvider;
        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Toernooi laden",
            AllowMultiple = false,
            SuggestedStartLocation = await StartFolder(storage, currentPath),
            SuggestedFileName = TournamentService.DatabaseFileName,
            FileTypeFilter =
            [
                new FilePickerFileType("Chess Mess bestanden") { Patterns = ["*.db", "*.json", "*.txt"] },
                new FilePickerFileType("Alle bestanden") { Patterns = ["*"] }
            ]
        });
        return files.Count == 0 ? new FilePick.Cancelled() : FromFile(files[0]);
    }

    private static async Task<IStorageFolder?> StartFolder(IStorageProvider storage, string? currentPath)
    {
        string? directory = currentPath is null ? AppContext.BaseDirectory : Path.GetDirectoryName(currentPath);
        return string.IsNullOrEmpty(directory) ? null : await storage.TryGetFolderFromPathAsync(directory);
    }

    private static FilePick FromFile(IStorageFile? file)
    {
        if (file is null)
            return new FilePick.Cancelled();
        string? path = file.TryGetLocalPath();
        return path is null ? new FilePick.Unavailable() : new FilePick.Local(path);
    }
}
