using System.Text;
using Microsoft.Data.Sqlite;

namespace ChessMess.Services;

internal sealed class SqliteSession : IDisposable
{
    private const string Header = "SQLite format 3\0";
    private readonly SqliteConnection connection;

    private SqliteSession(SqliteConnection connection) => this.connection = connection;

    public static bool IsDatabase(string path)
    {
        if (!File.Exists(path))
            return false;

        var header = new byte[Header.Length];
        using var stream = File.OpenRead(path);
        return stream.Read(header, 0, header.Length) == header.Length
            && Encoding.ASCII.GetString(header) == Header;
    }

    public static SqliteSession Open(string path, bool readOnly)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = readOnly ? SqliteOpenMode.ReadOnly : SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        };
        var connection = new SqliteConnection(builder.ConnectionString);
        connection.Open();
        return new SqliteSession(connection);
    }

    public SqliteTransaction BeginTransaction() => connection.BeginTransaction();

    public SqliteCommand Prepare(string sql, SqliteTransaction? transaction = null)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        return command;
    }

    public void Execute(string sql, SqliteTransaction? transaction = null)
    {
        using var command = Prepare(sql, transaction);
        command.ExecuteNonQuery();
    }

    public object? ExecuteScalar(string sql)
    {
        using var command = Prepare(sql);
        return command.ExecuteScalar();
    }

    public void Dispose() => connection.Dispose();
}
