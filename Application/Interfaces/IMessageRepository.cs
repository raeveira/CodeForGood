using Application.Messages;

namespace Application;

public interface IMessageRepository
{
    IReadOnlyList<Message> GetAll();
    IReadOnlyList<Message> GetPageByRequirementId(Guid requirementId, DateTime? beforeSentAt, Guid? beforeMessageId, int limit);
    Guid? GetLatestIncomingMessageId(Guid requirementId, string currentAuthor);
    bool HasPendingDeadlineRequest(Guid requirementId);
    Message? GetById(Guid messageId);
    void Add(Message message);
    void Update(Message message);
    void Remove(Message message);
}
