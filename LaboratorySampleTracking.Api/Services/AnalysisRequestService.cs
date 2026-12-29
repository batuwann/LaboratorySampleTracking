
using LaboratorySampleTracking.Api.Models;
using LaboratorySampleTracking.Api.Repositories;
using LaboratorySampleTracking.Api.DTOs;
using Microsoft.AspNetCore.SignalR;
using LaboratorySampleTracking.Api.Hubs;

namespace LaboratorySampleTracking.Api.Services;

public class AnalysisRequestService : IAnalysisRequestService
{
    private readonly IGenericRepository<AnalysisRequest> _repository;
    private readonly IHubContext<AnalysisHub> _hubContext;

    public AnalysisRequestService(
        IGenericRepository<AnalysisRequest> repository,
        IHubContext<AnalysisHub> hubContext)
    {
        _repository = repository;
        _hubContext = hubContext;
    }

    public async Task<PagedResult<AnalysisRequest>> GetAllAsync(
        int pageNumber,
        int pageSize,
        int? userId)
    {
        var requests = await _repository.GetAllAsync();

        if (userId.HasValue)
        {
            requests = requests
                .Where(request => request.UserId == userId.Value)
                .ToList();
        }

        var totalCount = requests.Count;

        var items = requests
            .OrderByDescending(request => request.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<AnalysisRequest>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }

    public async Task<AnalysisRequest?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<AnalysisRequest> CreateAsync(AnalysisRequest request)
    {
        request.Status = "Pending";
        request.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(request);
        await _repository.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync("RequestsChanged");

        return request;
    }

    public async Task UpdateAsync(AnalysisRequest request)
    {
        _repository.Update(request);
        await _repository.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync("RequestsChanged");
    }

    public async Task ChangeStatusAsync(int id, string newStatus)
    {
        var request = await _repository.GetByIdAsync(id);

        if (request is null)
        {
            throw new KeyNotFoundException("Analysis request not found.");
        }

        bool isValidTransition =
            (request.Status == "Pending" &&
                (newStatus == "Accepted" || newStatus == "Rejected")) ||
            (request.Status == "Accepted" && newStatus == "InProgress") ||
            (request.Status == "InProgress" && newStatus == "Completed");

        if (!isValidTransition)
        {
            throw new InvalidOperationException(
                "This status transition is not allowed.");
        }

        request.Status = newStatus;

        await _repository.SaveChangesAsync();

        await _hubContext.Clients
            .Group($"request-{id}")
            .SendAsync("StatusChanged", newStatus);

        await _hubContext.Clients.All.SendAsync("RequestsChanged");
    }

    public async Task DeleteAsync(int id)
    {
        var request = await _repository.GetByIdAsync(id);

        if (request is null)
        {
            throw new KeyNotFoundException("Analysis request not found.");
        }

        _repository.Delete(request);
        await _repository.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync("RequestsChanged");
    }

    public async Task<AnalysisRequest?> GetByIdWithUpdatesAsync(int id)
    {
        return await _repository.GetByIdWithUpdatesAsync(id);
    }
}
