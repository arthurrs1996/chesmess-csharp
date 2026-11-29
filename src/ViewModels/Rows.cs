using ChessMess.Models;
using ChessMess.Services;

namespace ChessMess.ViewModels;

public sealed class StandingRow
{
    public int Rank { get; init; }
    public string Name { get; init; } = "";
    public string Club { get; init; } = "";
    public string Category { get; init; } = "";
    public int Number { get; init; }
    public int Games { get; init; }
    public string Score { get; init; } = "";
    public string Solkoff { get; init; } = "";
    public string SonnebornBerger { get; init; } = "";
}

public sealed class ClubRow
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public int Count { get; init; }
}

public sealed class ParticipantRow
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public int Age { get; init; }
    public string Category { get; init; } = "";
    public string Club { get; init; } = "";
    public int Number { get; init; }
    public int Games { get; init; }
    public string Score { get; init; } = "";
    public string Solkoff { get; init; } = "";
    public string SonnebornBerger { get; init; } = "";
}

public sealed class GameRow
{
    public int Table { get; init; }
    public string PlayerOne { get; init; } = "";
    public string ScoreOne { get; init; } = "";
    public string ScoreTwo { get; init; } = "";
    public string PlayerTwo { get; init; } = "";
    public int ParticipantOneId { get; init; }
    public int ParticipantTwoId { get; init; }
    public bool IsComplete { get; init; }
    public double? ScoreOneValue { get; init; }
}

public sealed class ClubStandingRow
{
    public int Rank { get; init; }
    public string Name { get; init; } = "";
    public int Participants { get; init; }
    public string Score { get; init; } = "";
}

internal static class GameRows
{
    public static List<GameRow> From(TournamentService service, IEnumerable<RoundGame> games)
    {
        var names = service.Participants.ToDictionary(participant => participant.Id, participant => participant.Name);
        return games.Select(game => new GameRow
        {
            Table = game.TableNumber,
            PlayerOne = NameOf(game.ParticipantOneId, names),
            ScoreOne = ScoreText(game.ScoreOne),
            ScoreTwo = ScoreText(game.ScoreTwo),
            PlayerTwo = NameOf(game.ParticipantTwoId, names),
            ParticipantOneId = game.ParticipantOneId,
            ParticipantTwoId = game.ParticipantTwoId,
            IsComplete = game.IsComplete,
            ScoreOneValue = game.ScoreOne
        }).ToList();
    }

    public static string Totals(TournamentService service, int round, IEnumerable<RoundGame> games) =>
        string.Join("   |   ", games.Select(game => game.TableNumber).Distinct().Select(table =>
            $"Tafel {table}: {TournamentService.FormatScore(service.GetTableScoreTotal(round, table))} / 6"));

    public static string NameOf(int id, IReadOnlyDictionary<int, string> names) =>
        id <= 0 ? "Bye (1 punt)" : names.GetValueOrDefault(id, "Onbekend");

    private static string ScoreText(double? score) =>
        score.HasValue ? TournamentService.FormatScore(score.Value) : "";
}
