using Application;
using Application.Requirements;
using Npgsql;
using NpgsqlTypes;

namespace Infrastructure.Repositories;

internal sealed class RequirementRepository(NpgsqlDataSource dataSource) : IRequirementRepository
{
    private const string SelectSql = """
        SELECT r.id, r.deal_id, r.title, r.description, r.type, r.priority, r.deadline,
               ARRAY(SELECT mr.module_id FROM modules_requirements mr WHERE mr.requirement_id = r.id ORDER BY mr.module_id)
        FROM requirements r
        """;

    private static Requirement Read(NpgsqlDataReader reader) => Requirement.CreateFromDb(
        reader.GetGuid(0), reader.GetGuid(1), reader.GetString(2), reader.GetString(3),
        (ERequirementType)(reader.GetInt32(4) - 1), (ERequirementPriority)(reader.GetInt32(5) - 1),
        reader.GetFieldValue<Guid[]>(7).ToList(), reader.IsDBNull(6) ? null : reader.GetFieldValue<DateOnly>(6));

    private IReadOnlyList<Requirement> Query(string suffix, Guid? id = null)
    {
        using NpgsqlCommand command = dataSource.CreateCommand(SelectSql + " " + suffix);
        if (id.HasValue) command.Parameters.AddWithValue("id", id.Value);
        using NpgsqlDataReader reader = command.ExecuteReader();
        List<Requirement> result = new List<Requirement>();
        while (reader.Read()) result.Add(Read(reader));
        return result;
    }

    public IReadOnlyList<Requirement> GetAll() => Query("");
    public IReadOnlyList<Requirement> GetByDealId(Guid dealId) => Query("WHERE r.deal_id=@id", dealId);
    public Requirement? GetById(Guid requirementId) => Query("WHERE r.id=@id", requirementId).SingleOrDefault();

    public void Add(Requirement requirement) => Write(requirement, false);
    public void Update(Requirement requirement) => Write(requirement, true);

    private void Write(Requirement requirement, bool update)
    {
        ArgumentNullException.ThrowIfNull(requirement);
        using NpgsqlConnection connection = dataSource.OpenConnection();
        using NpgsqlTransaction transaction = connection.BeginTransaction();
        string sql = update
            ? "UPDATE requirements SET title=@title, description=@description, type=@type, priority=@priority, deadline=@deadline WHERE id=@id"
            : "INSERT INTO requirements (id, deal_id, title, description, type, priority, deadline) VALUES (@id, @deal, @title, @description, @type, @priority, @deadline)";
        using (NpgsqlCommand command = new NpgsqlCommand(sql, connection, transaction))
        {
            command.Parameters.AddWithValue("id", requirement.Id);
            if (!update) command.Parameters.AddWithValue("deal", requirement.DealId);
            command.Parameters.AddWithValue("title", requirement.Title);
            command.Parameters.AddWithValue("description", requirement.Description);
            command.Parameters.AddWithValue("type", (int)requirement.Type + 1);
            command.Parameters.AddWithValue("priority", (int)requirement.Priority + 1);
            command.Parameters.AddWithValue("deadline", NpgsqlDbType.Date, (object?)requirement.Deadline ?? DBNull.Value);
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException($"Requirement with ID {requirement.Id} not found.");
        }

        if (update)
        {
            using NpgsqlCommand command = new NpgsqlCommand("DELETE FROM modules_requirements WHERE requirement_id=@id", connection, transaction);
            command.Parameters.AddWithValue("id", requirement.Id);
            command.ExecuteNonQuery();
        }
        foreach (Guid moduleId in requirement.ModuleIds)
        {
            using NpgsqlCommand command = new NpgsqlCommand(
                "INSERT INTO modules_requirements (module_id, requirement_id) VALUES (@module, @requirement)", connection, transaction);
            command.Parameters.AddWithValue("module", moduleId);
            command.Parameters.AddWithValue("requirement", requirement.Id);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Remove(Requirement requirement)
    {
        ArgumentNullException.ThrowIfNull(requirement);
        using NpgsqlCommand command = dataSource.CreateCommand("DELETE FROM requirements WHERE id=@id");
        command.Parameters.AddWithValue("id", requirement.Id);
        command.ExecuteNonQuery();
    }
}
