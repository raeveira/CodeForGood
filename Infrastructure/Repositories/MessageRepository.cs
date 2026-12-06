using Application;
using Application.Messages;
using Npgsql;
using NpgsqlTypes;

namespace Infrastructure.Repositories;

internal sealed class MessageRepository(NpgsqlDataSource dataSource) : IMessageRepository
{
    private const string Columns = "id, requirement_id, author, text, send_at, requested_deadline, deadline_adapted";

    private static Message Read(NpgsqlDataReader reader) => Message.CreateFromDb(
        reader.GetGuid(0), reader.GetGuid(1), reader.GetString(2), reader.GetString(3), reader.GetDateTime(4),
        reader.IsDBNull(5) ? null : reader.GetFieldValue<DateOnly>(5), reader.GetBoolean(6));

    public IReadOnlyList<Message> GetAll()
    {
        using NpgsqlCommand command = dataSource.CreateCommand($"SELECT {Columns} FROM messages");
        using NpgsqlDataReader reader = command.ExecuteReader();
        List<Message> messages = new List<Message>();
        while (reader.Read()) messages.Add(Read(reader));
        return messages;
    }

    public IReadOnlyList<Message> GetPageByRequirementId(Guid requirementId, DateTime? beforeSentAt, Guid? beforeMessageId, int limit)
    {
        if (beforeSentAt.HasValue != beforeMessageId.HasValue)
            throw new ArgumentException("Both message cursor values must be provided together.");
        string cursor = beforeSentAt.HasValue ? "AND (send_at, id) < (@sent, @id)" : "";
        using NpgsqlCommand command = dataSource.CreateCommand(
            $"SELECT {Columns} FROM messages WHERE requirement_id=@requirement {cursor} ORDER BY send_at DESC, id DESC LIMIT @limit");
        command.Parameters.AddWithValue("requirement", requirementId);
        command.Parameters.AddWithValue("limit", limit);
        if (beforeSentAt.HasValue)
        {
            command.Parameters.AddWithValue("sent", beforeSentAt.Value);
            command.Parameters.AddWithValue("id", beforeMessageId!.Value);
        }
        using NpgsqlDataReader reader = command.ExecuteReader();
        List<Message> messages = new List<Message>();
        while (reader.Read()) messages.Add(Read(reader));
        return messages;
    }

    public Guid? GetLatestIncomingMessageId(Guid requirementId, string currentAuthor)
    {
        using NpgsqlCommand command = dataSource.CreateCommand(
            "SELECT id FROM messages WHERE requirement_id=@requirement AND lower(author) <> lower(@author) ORDER BY send_at DESC, id DESC LIMIT 1");
        command.Parameters.AddWithValue("requirement", requirementId);
        command.Parameters.AddWithValue("author", currentAuthor);
        return command.ExecuteScalar() is Guid id ? id : null;
    }

    public bool HasPendingDeadlineRequest(Guid requirementId)
    {
        using NpgsqlCommand command = dataSource.CreateCommand(
            "SELECT EXISTS (SELECT 1 FROM messages WHERE requirement_id=@requirement AND requested_deadline IS NOT NULL AND NOT deadline_adapted)");
        command.Parameters.AddWithValue("requirement", requirementId);
        return (bool)command.ExecuteScalar()!;
    }

    public Message? GetById(Guid messageId)
    {
        using NpgsqlCommand command = dataSource.CreateCommand($"SELECT {Columns} FROM messages WHERE id=@id");
        command.Parameters.AddWithValue("id", messageId);
        using NpgsqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    public void Add(Message message) => Write(message, false);
    public void Update(Message message) => Write(message, true);

    private void Write(Message message, bool update)
    {
        ArgumentNullException.ThrowIfNull(message);
        string sql = update
            ? "UPDATE messages SET text=@text, requested_deadline=@deadline, deadline_adapted=@adapted WHERE id=@id"
            : "INSERT INTO messages (id, requirement_id, author, text, send_at, requested_deadline, deadline_adapted) VALUES (@id, @requirement, @author, @text, @sent, @deadline, @adapted)";
        using NpgsqlCommand command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("id", message.Id);
        command.Parameters.AddWithValue("text", message.Text);
        command.Parameters.AddWithValue("deadline", NpgsqlDbType.Date, (object?)message.RequestedDeadline ?? DBNull.Value);
        command.Parameters.AddWithValue("adapted", message.DeadlineAdapted);
        if (!update)
        {
            command.Parameters.AddWithValue("requirement", message.RequirementId);
            command.Parameters.AddWithValue("author", message.Author);
            command.Parameters.AddWithValue("sent", message.SentAt);
        }
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException($"Message with ID {message.Id} not found.");
    }

    public void Remove(Message message)
    {
        ArgumentNullException.ThrowIfNull(message);
        using NpgsqlCommand command = dataSource.CreateCommand("DELETE FROM messages WHERE id=@id");
        command.Parameters.AddWithValue("id", message.Id);
        command.ExecuteNonQuery();
    }
}
