using LaboratorySampleTracking.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LaboratorySampleTracking.Api.Hubs;

[Authorize]
public class AnalysisHub : Hub
{
    private readonly AppDbContext _context;

    public AnalysisHub(AppDbContext context)
    {
        _context = context;
    }

    public async Task JoinRequestGroup(int requestId)
    {
        var request = await _context.AnalysisRequests
            .FirstOrDefaultAsync(request => request.Id == requestId);

        if (request is null)
        {
            throw new HubException("Analysis request not found.");
        }

        int userId = int.Parse(
            Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!);

        bool isLabExpert = Context.User!.IsInRole("LabExpert");

        if (!isLabExpert && request.UserId != userId)
        {
            throw new HubException("You cannot access this analysis request.");
        }

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"request-{requestId}");
    }
}