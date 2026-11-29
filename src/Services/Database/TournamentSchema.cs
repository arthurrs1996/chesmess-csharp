using Microsoft.Data.Sqlite;

namespace ChessMess.Services;

internal static class TournamentSchema
{
    public const int Version = 1;

    private const string Sql = """
        CREATE TABLE club (
            id   INTEGER PRIMARY KEY,
            name TEXT NOT NULL
        );

        CREATE TABLE participant (
            id      INTEGER PRIMARY KEY,
            name    TEXT    NOT NULL,
            club_id INTEGER NOT NULL REFERENCES club(id),
            age     INTEGER NOT NULL CHECK (age BETWEEN 0 AND 18),
            number  INTEGER NOT NULL
        );

        CREATE TABLE game (
            round              INTEGER NOT NULL CHECK (round BETWEEN 1 AND 4),
            table_number       INTEGER NOT NULL,
            participant_one_id INTEGER NOT NULL,
            participant_two_id INTEGER NOT NULL,
            score_one          REAL,
            score_two          REAL,
            PRIMARY KEY (round, table_number, participant_one_id, participant_two_id),
            CHECK (
                (score_one IS NULL AND score_two IS NULL)
                OR (score_one IN (0, 0.5, 1) AND score_two IN (0, 0.5, 1) AND score_one + score_two = 1)
            )
        );

        CREATE TABLE round_result (
            round          INTEGER NOT NULL,
            participant_id INTEGER NOT NULL REFERENCES participant(id),
            score          REAL    NOT NULL,
            PRIMARY KEY (round, participant_id)
        );
        """;

    public static void Apply(SqliteSession session, SqliteTransaction transaction) =>
        session.Execute(Sql, transaction);

    public static void Stamp(SqliteSession session, SqliteTransaction transaction) =>
        session.Execute("PRAGMA user_version = " + Version + ";", transaction);

    public static void RequireCurrent(SqliteSession session)
    {
        int version = Convert.ToInt32(session.ExecuteScalar("PRAGMA user_version;"));
        if (version != Version)
            throw new InvalidOperationException($"This file is not a Chess Mess database (version {version}).");
    }
}
