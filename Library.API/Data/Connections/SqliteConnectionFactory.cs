using System.Data;
using Microsoft.Data.Sqlite;

namespace Library.API.Data.Connections;

public class SqliteConnectionFactory
(string connectionString)
    : IDbConnectionFactory
{
    
    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default)
    {
        var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(ct);
        return connection;
    }
}