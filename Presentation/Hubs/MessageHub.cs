using Application.Requirements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Presentation.Hubs;

[Authorize]
public sealed class MessageHub(IRequirementService requirementService) : Hub
{
    public async Task JoinRequirement(Guid requirementId)
    {
        if (requirementService.GetRequirementById(requirementId) is null)
            throw new HubException("Requirement not found.");

        await Groups.AddToGroupAsync(Context.ConnectionId, GetGroupName(requirementId));
    }

    public static string GetGroupName(Guid requirementId) => $"requirement:{requirementId}";
}
