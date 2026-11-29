using Npgsql;
using NpgsqlTypes;

namespace Api.Data;

public sealed class Database(NpgsqlDataSource dataSource, DatabaseInitializer initializer)
{
    public async Task<List<T>> QueryAsync<T>(
        string sql,
        Func<NpgsqlDataReader, T> map,
        Action<NpgsqlParameterCollection>? bind = null,
        CancellationToken cancellationToken = default)
    {
        await initializer.EnsureInitializedAsync(cancellationToken);

        await using var command = dataSource.CreateCommand(sql);
        bind?.Invoke(command.Parameters);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var items = new List<T>();

        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(map(reader));
        }

        return items;
    }

    public async Task<T?> ScalarAsync<T>(
        string sql,
        Action<NpgsqlParameterCollection>? bind = null,
        CancellationToken cancellationToken = default)
    {
        await initializer.EnsureInitializedAsync(cancellationToken);

        await using var command = dataSource.CreateCommand(sql);
        bind?.Invoke(command.Parameters);

        var value = await command.ExecuteScalarAsync(cancellationToken);

        if (value is null or DBNull)
        {
            return default;
        }

        return (T)value;
    }

    public async Task<int> ExecuteAsync(
        string sql,
        Action<NpgsqlParameterCollection>? bind = null,
        CancellationToken cancellationToken = default)
    {
        await initializer.EnsureInitializedAsync(cancellationToken);

        await using var command = dataSource.CreateCommand(sql);
        bind?.Invoke(command.Parameters);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        string table,
        string column,
        Guid uuid,
        CancellationToken cancellationToken = default)
    {
        var count = await ScalarAsync<long>(
            $"SELECT count(*) FROM {table} WHERE {column} = @uuid",
            parameters => parameters.AddWithValue("uuid", uuid),
            cancellationToken);

        return count > 0;
    }

    public static NpgsqlParameter Param(string name, object? value, NpgsqlDbType type)
    {
        return new NpgsqlParameter(name, type)
        {
            Value = value ?? DBNull.Value
        };
    }
}
