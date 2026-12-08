using Application;
using Application.Modules;
using Npgsql;

namespace Infrastructure.Repositories;

internal sealed class ModuleRepository(NpgsqlDataSource dataSource) : IModuleRepository
{
    private static Module Read(NpgsqlDataReader reader) =>
        Module.CreateFromDb(reader.GetGuid(0), reader.GetString(1), (EIntegrationComplexity)reader.GetInt32(2));

    public IReadOnlyList<Module> GetAll()
    {
        using NpgsqlCommand command = dataSource.CreateCommand("SELECT id, name, complexity FROM modules");
        using NpgsqlDataReader reader = command.ExecuteReader();
        List<Module> modules = new List<Module>();
        while (reader.Read()) modules.Add(Read(reader));
        return modules.OrderBy(module => module.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public Module? GetById(Guid id)
    {
        using NpgsqlCommand command = dataSource.CreateCommand("SELECT id, name, complexity FROM modules WHERE id=@id");
        command.Parameters.AddWithValue("id", id);
        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    public void Add(Module module) => Write(module, false);
    public bool Update(Module module) => Write(module, true);

    private bool Write(Module module, bool update)
    {
        ArgumentNullException.ThrowIfNull(module);
        using NpgsqlCommand command = dataSource.CreateCommand(update
            ? "UPDATE modules SET name=@name, complexity=@complexity WHERE id=@id"
            : "INSERT INTO modules (id, name, complexity) VALUES (@id, @name, @complexity)");
        command.Parameters.AddWithValue("id", module.Id);
        command.Parameters.AddWithValue("name", module.Name);
        command.Parameters.AddWithValue("complexity", (int)module.Complexity);
        try
        {
            return command.ExecuteNonQuery() == 1;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation && ex.ConstraintName == "modules_name_key")
        {
            throw new DuplicateModuleNameException();
        }
    }

    public bool Remove(Guid id)
    {
        using NpgsqlCommand command = dataSource.CreateCommand("DELETE FROM modules WHERE id=@id");
        command.Parameters.AddWithValue("id", id);
        return command.ExecuteNonQuery() == 1;
    }
}
