using Application.Messages;

namespace CodeForGood.Tests;

public class MessageServiceTests
{
    [Fact]
    public void GetPageForRequirement_ReturnsPageAndIndicatesMoreMessages()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid requirementId = Guid.NewGuid();
        Message older = Message.CreateFromDb(Guid.NewGuid(), requirementId, "Sales", "Older", new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc), null, false);
        Message newer = Message.CreateFromDb(Guid.NewGuid(), requirementId, "Developer", "Newer", new DateTime(2030, 1, 2, 0, 0, 0, DateTimeKind.Utc), null, false);
        test.Messages.Add(older);
        test.Messages.Add(newer);

        // Act
        MessagePageResponseDto result = test.MessageService.GetPageForRequirement(requirementId, 1);

        // Assert
        Assert.True(result.HasMore);
        Assert.Equal(2, test.Messages.LastPageLimit);
        Assert.Equal(newer.Id, Assert.Single(result.Messages).Id);
    }

    [Fact]
    public void GetPageForRequirement_WithCursor_ReturnsOlderMessages()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid requirementId = Guid.NewGuid();
        DateTime sentAt = new(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        Message older = Message.CreateFromDb(Guid.Parse("00000000-0000-0000-0000-000000000001"), requirementId, "Sales", "Older", sentAt, null, false);
        Message newer = Message.CreateFromDb(Guid.Parse("00000000-0000-0000-0000-000000000002"), requirementId, "Developer", "Newer", sentAt, null, false);
        test.Messages.Add(older);
        test.Messages.Add(newer);

        // Act
        MessagePageResponseDto result = test.MessageService.GetPageForRequirement(requirementId, 2, sentAt, newer.Id);

        // Assert
        Assert.False(result.HasMore);
        Assert.Equal(older.Id, Assert.Single(result.Messages).Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetPageForRequirement_InvalidPageSize_Throws(int pageSize)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();

        // Act
        Action act = () => test.MessageService.GetPageForRequirement(Guid.NewGuid(), pageSize);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GetPageForRequirement_PartialCursor_Throws(bool hasTime)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        DateTime? time = hasTime ? DateTime.UtcNow : null;
        Guid? id = hasTime ? null : Guid.NewGuid();

        // Act
        Action act = () => test.MessageService.GetPageForRequirement(Guid.NewGuid(), 1, time, id);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void GetLatestIncomingMessageId_ReturnsOtherAuthorsLatestMessage()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid requirementId = Guid.NewGuid();
        Message message = Message.Create(requirementId, "Developer", "Hello");
        test.Messages.Add(message);

        // Act
        Guid? result = test.MessageService.GetLatestIncomingMessageId(requirementId, "Sales");

        // Assert
        Assert.Equal(message.Id, result);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HasPendingDeadlineRequest_ReturnsRepositoryResult(bool pending)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid requirementId = Guid.NewGuid();
        if (pending) test.Messages.Add(Message.CreateDeadlineRequest(requirementId, "Developer", new DateOnly(2030, 1, 1)));

        // Act
        bool result = test.MessageService.HasPendingDeadlineRequest(requirementId);

        // Assert
        Assert.Equal(pending, result);
    }

    [Fact]
    public void GetMessageById_WhenFound_ReturnsMessage()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Message message = Message.Create(Guid.NewGuid(), "Sales", "Hello");
        test.Messages.Add(message);

        // Act
        MessageResponseDto? result = test.MessageService.GetMessageById(message.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(message.Id, result.Id);
        Assert.Equal(message.RequirementId, result.RequirementId);
        Assert.Equal(message.Author, result.Author);
        Assert.Equal(message.Text, result.Text);
        Assert.Equal(message.SentAt, result.SentAt);
    }

    [Fact]
    public void GetMessageById_WhenMissing_ReturnsNull()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();

        // Act
        MessageResponseDto? result = test.MessageService.GetMessageById(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void SendMessage_SavesMessageAndReturnsDetails()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid requirementId = Guid.NewGuid();

        // Act
        MessageResponseDto result = test.MessageService.SendMessage(requirementId, " Sales ", " Hello ");

        // Assert
        Message saved = Assert.Single(test.Messages.Items);
        Assert.Equal(saved.Id, result.Id);
        Assert.Equal(requirementId, result.RequirementId);
        Assert.Equal("Sales", result.Author);
        Assert.Equal("Hello", result.Text);
        Assert.Equal(saved.SentAt, result.SentAt);
        Assert.Null(result.RequestedDeadline);
        Assert.False(result.DeadlineAdapted);
    }

    [Fact]
    public void SendDeadlineRequest_SavesRequestedDeadline()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid requirementId = Guid.NewGuid();
        DateOnly deadline = new(2030, 1, 1);

        // Act
        MessageResponseDto result = test.MessageService.SendDeadlineRequest(requirementId, "Developer", deadline);

        // Assert
        Assert.Equal(result.Id, Assert.Single(test.Messages.Items).Id);
        Assert.Equal(deadline, result.RequestedDeadline);
        Assert.False(result.DeadlineAdapted);
    }

    [Fact]
    public void AdaptDeadlineRequest_SavesAdaptedRequest()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Message message = Message.CreateDeadlineRequest(Guid.NewGuid(), "Developer", new DateOnly(2030, 1, 1));
        test.Messages.Add(message);

        // Act
        test.MessageService.AdaptDeadlineRequest(message.Id);

        // Assert
        Assert.True(message.DeadlineAdapted);
        Assert.Same(message, test.Messages.Updated);
    }

    [Fact]
    public void AdaptDeadlineRequest_WhenNotPending_ThrowsWithoutSaving()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Message message = Message.Create(Guid.NewGuid(), "Developer", "Hello");
        test.Messages.Add(message);

        // Act
        Action act = () => test.MessageService.AdaptDeadlineRequest(message.Id);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Null(test.Messages.Updated);
    }

    [Fact]
    public void UpdateMessage_ByAuthor_SavesText()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Message message = Message.Create(Guid.NewGuid(), "Sales", "Hello");
        test.Messages.Add(message);

        // Act
        test.MessageService.UpdateMessage(message.Id, " Updated ", "Sales");

        // Assert
        Assert.Same(message, test.Messages.Updated);
        Assert.Equal("Updated", message.Text);
    }

    [Fact]
    public void DeleteMessage_ByAuthorIgnoringCase_RemovesMessage()
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Message message = Message.Create(Guid.NewGuid(), "Sales", "Hello");
        test.Messages.Add(message);

        // Act
        string result = test.MessageService.DeleteMessage(message.Id, "sales");

        // Assert
        Assert.Equal("Message deleted successfully.", result);
        Assert.Empty(test.Messages.Items);
    }

    [Theory]
    [InlineData("update")]
    [InlineData("delete")]
    public void ChangeMessage_ByOtherAuthor_ThrowsWithoutSaving(string operation)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Message message = Message.Create(Guid.NewGuid(), "Sales", "Hello");
        test.Messages.Add(message);
        Action change = operation == "update"
            ? () => test.MessageService.UpdateMessage(message.Id, "Changed", "Developer")
            : () => test.MessageService.DeleteMessage(message.Id, "Developer");

        // Act
        Action act = () => change();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Null(test.Messages.Updated);
        Assert.Same(message, Assert.Single(test.Messages.Items));
        Assert.Equal("Hello", message.Text);
    }

    [Theory]
    [InlineData("adapt")]
    [InlineData("update")]
    [InlineData("delete")]
    public void ChangeMessage_WhenMissing_Throws(string operation)
    {
        // Arrange
        using ServiceTestRepositories test = new ServiceTestRepositories();
        Guid id = Guid.NewGuid();
        Action change = operation switch
        {
            "adapt" => () => test.MessageService.AdaptDeadlineRequest(id),
            "update" => () => test.MessageService.UpdateMessage(id, "Text", "Sales"),
            _ => () => test.MessageService.DeleteMessage(id, "Sales")
        };

        // Act
        Action act = () => change();

        // Assert
        Assert.Contains(id.ToString(), Assert.Throws<InvalidOperationException>(act).Message);
    }
}
