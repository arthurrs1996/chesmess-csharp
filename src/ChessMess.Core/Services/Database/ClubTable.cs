using ChessMess.Models;
using Microsoft.Data.Sqlite;

namespace ChessMess.Services;

internal sealed class ClubTable
{
    private readonly SqliteSession session;

    public ClubTable(SqliteSession session) => this.session = session;

    public void Insert(SqliteTransaction transaction, IReadOnlyList<Club> clubs)
    {
        using var command = session.Prepare("INSERT INTO club (id, name) VALUES ($id, $name);", transaction);
        var id = command.Parameters.Add("$id", SqliteType.Integer);
        var name = command.Parameters.Add("$name", SqliteType.Text);
        foreach (var club in clubs)
        {
            id.Value = club.Id;
            name.Value = club.Name;
            command.ExecuteNonQuery();
        }
    }

    public List<Club> Read()
    {
        var clubs = new List<Club>();
        using var command = session.Prepare("SELECT id, name FROM club ORDER BY id;");
        using var reader = command.ExecuteReader();
        while (reader.Read())
            clubs.Add(new Club(reader.GetInt32(0), reader.GetString(1)));
        return clubs;
    }
}
