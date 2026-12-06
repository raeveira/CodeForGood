using System.Reflection;
using System.Security.Cryptography;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Data;

internal sealed record DatabaseSettings(string Schema, bool Seed);

public static class DatabaseMigrator
{
    public static async Task MigrateAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        DatabaseSettings settings = services.GetRequiredService<DatabaseSettings>();
        NpgsqlDataSource dataSource = services.GetRequiredService<NpgsqlDataSource>();
        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (NpgsqlCommand command = new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtext(@key))", connection, transaction))
        {
            command.Parameters.AddWithValue("key", $"CodeForGood:migrations:{settings.Schema}");
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        if (settings.Schema == "development")
        {
            await using NpgsqlCommand command = new NpgsqlCommand("CREATE SCHEMA IF NOT EXISTS development", connection, transaction);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        await using (NpgsqlCommand command = new NpgsqlCommand("SELECT set_config('search_path', @schema, true)", connection, transaction))
        {
            command.Parameters.AddWithValue("schema", settings.Schema);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        await using (NpgsqlCommand command = new NpgsqlCommand(
            "CREATE TABLE IF NOT EXISTS schema_migrations (name text PRIMARY KEY, checksum text NOT NULL)", connection, transaction))
        {
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        Dictionary<string, string> applied = new Dictionary<string, string>(StringComparer.Ordinal);
        await using (NpgsqlCommand command = new NpgsqlCommand("SELECT name, checksum FROM schema_migrations", connection, transaction))
        await using (NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                applied.Add(reader.GetString(0), reader.GetString(1));
        }

        Assembly assembly = typeof(DatabaseMigrator).Assembly;
        const string prefix = "Infrastructure.Migrations.";
        string[] migrations = assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith(prefix, StringComparison.Ordinal)
                && name.EndsWith(".sql", StringComparison.Ordinal)
                && char.IsDigit(name[prefix.Length]))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
        if (migrations.Length == 0)
            throw new InvalidOperationException("No SQL migrations were found.");

        HashSet<string> knownNames = migrations.Select(name => name[prefix.Length..]).ToHashSet(StringComparer.Ordinal);
        if (applied.Keys.Any(name => !knownNames.Contains(name)))
            throw new InvalidOperationException("The database contains migrations not present in this application version.");
        bool missingMigration = false;
        foreach (string resource in migrations)
        {
            if (!applied.ContainsKey(resource[prefix.Length..]))
                missingMigration = true;
            else if (missingMigration)
                throw new InvalidOperationException("The database migration history has a gap.");
        }

        bool firstCreation = applied.Count == 0;
        foreach (string resource in migrations)
        {
            string name = resource[prefix.Length..];
            await using Stream stream = assembly.GetManifestResourceStream(resource)
                ?? throw new InvalidOperationException($"Migration resource {resource} not found.");
            using StreamReader reader = new StreamReader(stream);
            string sql = await reader.ReadToEndAsync(cancellationToken);
            string checksum = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(sql)));
            if (applied.TryGetValue(name, out string? previousChecksum))
            {
                if (previousChecksum != checksum)
                    throw new InvalidOperationException($"Previously applied migration {name} has changed.");
                continue;
            }

            await using (NpgsqlCommand command = new NpgsqlCommand(sql, connection, transaction))
                await command.ExecuteNonQueryAsync(cancellationToken);
            await using (NpgsqlCommand command = new NpgsqlCommand(
                "INSERT INTO schema_migrations (name, checksum) VALUES (@name, @checksum)", connection, transaction))
            {
                command.Parameters.AddWithValue("name", name);
                command.Parameters.AddWithValue("checksum", checksum);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
        }

        if (firstCreation && settings.Seed)
        {
            await using Stream stream = assembly.GetManifestResourceStream(prefix + "seed_data.sql")
                ?? throw new InvalidOperationException("Development seed resource not found.");
            using StreamReader reader = new StreamReader(stream);
            await using NpgsqlCommand command = new NpgsqlCommand(await reader.ReadToEndAsync(cancellationToken), connection, transaction);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }
}
