namespace Application.Deals;

public enum EDealStatus
{
    TalkingStage,
    DiscussionStage,
    OpenForDevelopment,
    InDevelopment,
    AwaitingApproval,
    Completed,
    Archived
}

public static class DealStatusExtensions
{
    public static string ToLabel(this EDealStatus status) => status switch
    {
        EDealStatus.TalkingStage => "Talking Stage",
        EDealStatus.DiscussionStage => "Discussion Stage",
        EDealStatus.OpenForDevelopment => "Open for Development",
        EDealStatus.InDevelopment => "In Development",
        EDealStatus.AwaitingApproval => "Awaiting Approval",
        EDealStatus.Completed => "Completed",
        EDealStatus.Archived => "Archived",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };
}
