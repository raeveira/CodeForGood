namespace Application.Messages;

internal sealed class MessageService(IMessageRepository messageRepository) : IMessageService
{
    public MessagePageResponseDto GetPageForRequirement(Guid requirementId, int pageSize, DateTime? beforeSentAt = null, Guid? beforeMessageId = null)
    {
        if (pageSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than zero.");
        if (beforeSentAt.HasValue != beforeMessageId.HasValue)
            throw new ArgumentException("Both message cursor values must be provided together.");

        IReadOnlyList<Message> messages = messageRepository.GetPageByRequirementId(
            requirementId,
            beforeSentAt,
            beforeMessageId,
            pageSize + 1);
        return new MessagePageResponseDto(
            messages.Take(pageSize).Select(ConvertToDto).ToList(),
            messages.Count > pageSize);
    }

    public Guid? GetLatestIncomingMessageId(Guid requirementId, string currentAuthor) =>
        messageRepository.GetLatestIncomingMessageId(requirementId, currentAuthor);

    public bool HasPendingDeadlineRequest(Guid requirementId) =>
        messageRepository.HasPendingDeadlineRequest(requirementId);

    public MessageResponseDto? GetMessageById(Guid messageId)
    {
        Message? message = messageRepository.GetById(messageId);
        return message is null ? null : ConvertToDto(message);
    }

    public MessageResponseDto SendMessage(Guid requirementId, string author, string text)
    {
        Message newMessage = Message.Create(requirementId, author, text);
        messageRepository.Add(newMessage);
        return ConvertToDto(newMessage);
    }

    public MessageResponseDto SendDeadlineRequest(Guid requirementId, string author, DateOnly deadline)
    {
        Message message = Message.CreateDeadlineRequest(requirementId, author, deadline);
        messageRepository.Add(message);
        return ConvertToDto(message);
    }

    public void AdaptDeadlineRequest(Guid messageId)
    {
        Message message = messageRepository.GetById(messageId)
            ?? throw new InvalidOperationException($"Message with ID {messageId} not found.");
        message.AdaptDeadline();
        messageRepository.Update(message);
    }

    public void UpdateMessage(Guid messageId, string newText, string author)
    {
        Message? message = messageRepository.GetById(messageId);
        if (message is null)
            throw new InvalidOperationException($"Message with ID {messageId} not found.");

        if (message.Author != author)
            throw new InvalidOperationException($"Author with name {author} is not allowed to update this message.");

        message.UpdateText(newText);
        messageRepository.Update(message);
    }

    public string DeleteMessage(Guid messageId, string author)
    {
        Message? message = messageRepository.GetById(messageId);
        if (message is null)
            throw new InvalidOperationException($"Message with ID {messageId} not found.");

        if (!message.Author.Equals(author, StringComparison.CurrentCultureIgnoreCase))
            throw new InvalidOperationException($"You are not allowed to delete this message.");

        messageRepository.Remove(message);

        return "Message deleted successfully.";
    }

    private static MessageResponseDto ConvertToDto(Message message)
    {
        return new MessageResponseDto(
            message.Id,
            message.RequirementId,
            message.Author,
            message.Text,
            message.SentAt,
            message.RequestedDeadline,
            message.DeadlineAdapted
        );
    }
}
