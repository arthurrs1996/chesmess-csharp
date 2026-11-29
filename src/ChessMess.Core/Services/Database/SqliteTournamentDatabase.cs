using ChessMess.Models;

namespace ChessMess.Services;

internal readonly record struct TournamentSnapshot(
    List<Club> Clubs,
    List<Participant> Participants,
    List<RoundResult> Results,
    List<RoundGame> Games);

internal static class SqliteTournamentDatabase
{
    public static bool IsDatabase(string path) => SqliteSession.IsDatabase(path);

    public static void Write(string path, TournamentState state)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string tempPath = path + ".writing";
        DeleteIfExists(tempPath);
        try
        {
            using (var session = SqliteSession.Open(tempPath, readOnly: false))
            {
                session.Execute("PRAGMA journal_mode = DELETE;");
                session.Execute("PRAGMA foreign_keys = ON;");
                using var transaction = session.BeginTransaction();
                TournamentSchema.Apply(session, transaction);
                new ClubTable(session).Insert(transaction, state.Clubs);
                new ParticipantTable(session).Insert(transaction, state.Participants);
                new GameTable(session).Insert(transaction, state.RoundGames);
                new RoundResultTable(session).Insert(transaction, state.RoundResults);
                TournamentSchema.Stamp(session, transaction);
                transaction.Commit();
            }

            File.Move(tempPath, path, overwrite: true);
        }
        finally
        {
            DeleteIfExists(tempPath);
            DeleteIfExists(tempPath + "-journal");
        }
    }

    public static TournamentSnapshot Read(string path)
    {
        using var session = SqliteSession.Open(path, readOnly: true);
        TournamentSchema.RequireCurrent(session);
        return new TournamentSnapshot(
            new ClubTable(session).Read(),
            new ParticipantTable(session).Read(),
            new RoundResultTable(session).Read(),
            new GameTable(session).Read());
    }

    private static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
            File.Delete(path);
    }
}
