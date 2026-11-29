using ChessMess.Models;
using Microsoft.Data.Sqlite;

namespace ChessMess.Services;

internal sealed class ParticipantTable
{
    private readonly SqliteSession session;

    public ParticipantTable(SqliteSession session) => this.session = session;

    public void Insert(SqliteTransaction transaction, IReadOnlyList<Participant> participants)
    {
        using var command = session.Prepare("""
            INSERT INTO participant (id, name, club_id, age, number)
            VALUES ($id, $name, $clubId, $age, $number);
            """, transaction);
        var id = command.Parameters.Add("$id", SqliteType.Integer);
        var name = command.Parameters.Add("$name", SqliteType.Text);
        var clubId = command.Parameters.Add("$clubId", SqliteType.Integer);
        var age = command.Parameters.Add("$age", SqliteType.Integer);
        var number = command.Parameters.Add("$number", SqliteType.Integer);
        foreach (var participant in participants)
        {
            id.Value = participant.Id;
            name.Value = participant.Name;
            clubId.Value = participant.ClubId;
            age.Value = participant.Age;
            number.Value = participant.Number;
            command.ExecuteNonQuery();
        }
    }

    public List<Participant> Read()
    {
        var participants = new List<Participant>();
        using var command = session.Prepare("SELECT id, name, club_id, age, number FROM participant ORDER BY id;");
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            participants.Add(new Participant(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetInt32(2),
                reader.GetInt32(3),
                reader.GetInt32(4)));
        }

        return participants;
    }
}
