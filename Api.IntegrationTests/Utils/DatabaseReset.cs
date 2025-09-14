using Npgsql;
using Respawn;
using Respawn.Graph;

namespace Api.IntegrationTests.Utils;

public sealed class DatabaseReset : IAsyncDisposable
{
    private readonly string _connectionString;
    private Respawner? _respawner;

    public DatabaseReset(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task InitializeAsync()
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        _respawner = await Respawner.CreateAsync(conn, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = new[] { "public", "identity" },
            TablesToIgnore = new Table[] { "__EFMigrationsHistory" },
            WithReseed = true
        });
    }

    public async Task ResetAsync()
    {
        if (_respawner is null)
            throw new InvalidOperationException("Respawner not initialized");

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await _respawner.ResetAsync(conn);
    }

    public async ValueTask DisposeAsync()
    {
        if (_respawner is not null)
            _respawner = null;

        await Task.CompletedTask;
    }
}
