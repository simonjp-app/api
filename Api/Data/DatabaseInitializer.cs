using System.Reflection;
using Npgsql;

namespace Api.Data;

/// <summary>
/// Creates the PostgreSQL tables on first use. The API does not ship a migration
/// runner, so the schema is kept in Data/schema.sql and applied lazily.
/// </summary>
public sealed class DatabaseInitializer(NpgsqlDataSource dataSource, ILogger<DatabaseInitializer> logger)
{
    private static readonly string SchemaSql = LoadSchema();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private volatile bool _initialized;

    public async Task EnsureInitializedAsync(CancellationToken cancellationToken = default)
    {
        if (_initialized)
        {
            return;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_initialized)
            {
                return;
            }

            await using var command = dataSource.CreateCommand(SchemaSql);
            await command.ExecuteNonQueryAsync(cancellationToken);

            _initialized = true;
            logger.LogInformation("Database schema is ready.");
        }
        finally
        {
            _gate.Release();
        }
    }

    private static string LoadSchema()
    {
        var assembly = typeof(DatabaseInitializer).Assembly;
        const string resourceName = "Api.Data.schema.sql";

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded schema '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
