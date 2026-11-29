using ChessMess.Models;
using Microsoft.Data.Sqlite;

namespace ChessMess.Services;

internal sealed class GameTable
{
    private readonly SqliteSession session;

    public GameTable(SqliteSession session) => this.session = session;

    public void Insert(SqliteTransaction transaction, IReadOnlyList<RoundGame> games)
    {
        using var command = session.Prepare("""
            INSERT INTO game (round, table_number, participant_one_id, participant_two_id, score_one, score_two)
            VALUES ($round, $table, $one, $two, $scoreOne, $scoreTwo);
            """, transaction);
        var round = command.Parameters.Add("$round", SqliteType.Integer);
        var table = command.Parameters.Add("$table", SqliteType.Integer);
        var one = command.Parameters.Add("$one", SqliteType.Integer);
        var two = command.Parameters.Add("$two", SqliteType.Integer);
        var scoreOne = command.Parameters.Add("$scoreOne", SqliteType.Real);
        var scoreTwo = command.Parameters.Add("$scoreTwo", SqliteType.Real);
        foreach (var game in games)
        {
            round.Value = game.Round;
            table.Value = game.TableNumber;
            one.Value = game.ParticipantOneId;
            two.Value = game.ParticipantTwoId;
            scoreOne.Value = Score(game.ScoreOne);
            scoreTwo.Value = Score(game.ScoreTwo);
            command.ExecuteNonQuery();
        }
    }

    public List<RoundGame> Read()
    {
        var games = new List<RoundGame>();
        using var command = session.Prepare("""
            SELECT round, table_number, participant_one_id, participant_two_id, score_one, score_two
            FROM game
            ORDER BY round, table_number, participant_one_id, participant_two_id;
            """);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            games.Add(new RoundGame(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetInt32(2),
                reader.GetInt32(3),
                Score(reader, 4),
                Score(reader, 5)));
        }

        return games;
    }

    private static object Score(double? score) => score.HasValue ? score.Value : DBNull.Value;

    private static double? Score(SqliteDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetDouble(ordinal);
}
