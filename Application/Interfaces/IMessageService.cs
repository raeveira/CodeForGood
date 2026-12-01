namespace Application.Messages;

public interface IMessageService
{
    MessagePageResponseDto GetPageForRequirement(Guid requirementId, int pageSize, DateTime? beforeSentAt = null, Guid? beforeMessageId = null);
    Guid? GetLatestIncomingMessageId(Guid requirementId, string currentAuthor);
    bool HasPendingDeadlineRequest(Guid requirementId);
    MessageResponseDto? GetMessageById(Guid messageId);
    MessageResponseDto SendMessage(Guid requirementId, string author, string text);
    void UpdateMessage(Guid messageId, string newText, string author);
    string DeleteMessage(Guid messageId, string author);
    MessageResponseDto SendDeadlineRequest(Guid requirementId, string author, DateOnly deadline);
    void AdaptDeadlineRequest(Guid messageId);
}
