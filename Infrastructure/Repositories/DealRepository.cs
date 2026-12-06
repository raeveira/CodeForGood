using Application;
using Application.Deals;
using Npgsql;

namespace Infrastructure.Repositories;

internal sealed class DealRepository(NpgsqlDataSource dataSource) : IDealRepository
{
    private static Deal Read(NpgsqlDataReader reader) => Deal.CreateFromDb(
        reader.GetGuid(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
        reader.GetFieldValue<DateOnly>(4), (EDealStatus)(reader.GetInt32(5) - 1), reader.GetDateTime(6));

    public IReadOnlyList<Deal> GetAll()
    {
        using NpgsqlCommand command = dataSource.CreateCommand("SELECT id, title, customer, description, estimated_deadline, status, created_at FROM deals");
        using NpgsqlDataReader reader = command.ExecuteReader();
        List<Deal> result = new List<Deal>();
        while (reader.Read()) result.Add(Read(reader));
        return result;
    }

    public Deal? GetById(Guid id)
    {
        using NpgsqlCommand command = dataSource.CreateCommand("SELECT id, title, customer, description, estimated_deadline, status, created_at FROM deals WHERE id = @id");
        command.Parameters.AddWithValue("id", id);
        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    public void Add(Deal deal) => Write(deal, false);
    public void Update(Deal deal) => Write(deal, true);

    private void Write(Deal deal, bool update)
    {
        ArgumentNullException.ThrowIfNull(deal);
        string sql = update
            ? "UPDATE deals SET title=@title, customer=@customer, description=@description, estimated_deadline=@deadline, status=@status WHERE id=@id"
            : "INSERT INTO deals (id, title, customer, description, estimated_deadline, status, created_at) VALUES (@id, @title, @customer, @description, @deadline, @status, @created)";
        using NpgsqlCommand command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("id", deal.Id);
        command.Parameters.AddWithValue("title", deal.Title);
        command.Parameters.AddWithValue("customer", deal.Customer);
        command.Parameters.AddWithValue("description", deal.Description);
        command.Parameters.AddWithValue("deadline", deal.EstimatedDeadline);
        command.Parameters.AddWithValue("status", (int)deal.Status + 1);
        if (!update) command.Parameters.AddWithValue("created", deal.CreatedAt);
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException($"Deal with ID {deal.Id} not found.");
    }

    public void Remove(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);
        using NpgsqlCommand command = dataSource.CreateCommand("DELETE FROM deals WHERE id=@id");
        command.Parameters.AddWithValue("id", deal.Id);
        command.ExecuteNonQuery();
    }
}
