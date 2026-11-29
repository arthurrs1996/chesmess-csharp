using ChessMess.Models;
using Microsoft.Data.Sqlite;

namespace ChessMess.Services;

internal sealed class RoundResultTable
{
    private readonly SqliteSession session;

    public RoundResultTable(SqliteSession session) => this.session = session;

    public void Insert(SqliteTransaction transaction, IReadOnlyList<RoundResult> results)
    {
        using var command = session.Prepare("""
            INSERT INTO round_result (round, participant_id, score)
            VALUES ($round, $participantId, $score);
            """, transaction);
        var round = command.Parameters.Add("$round", SqliteType.Integer);
        var participantId = command.Parameters.Add("$participantId", SqliteType.Integer);
        var score = command.Parameters.Add("$score", SqliteType.Real);
        foreach (var result in results)
        {
            round.Value = result.Round;
            participantId.Value = result.ParticipantId;
            score.Value = result.Score;
            command.ExecuteNonQuery();
        }
    }

    public List<RoundResult> Read()
    {
        var results = new List<RoundResult>();
        using var command = session.Prepare("SELECT round, participant_id, score FROM round_result ORDER BY round, participant_id;");
        using var reader = command.ExecuteReader();
        while (reader.Read())
            results.Add(new RoundResult(reader.GetInt32(0), reader.GetInt32(1), reader.GetDouble(2)));
        return results;
    }
}
