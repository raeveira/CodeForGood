namespace Application.Messages;

public sealed record MessagePageResponseDto(
    IReadOnlyList<MessageResponseDto> Messages,
    bool HasMore
);
