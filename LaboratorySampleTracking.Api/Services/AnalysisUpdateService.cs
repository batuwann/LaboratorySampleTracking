
using LaboratorySampleTracking.Api.DTOs;
using LaboratorySampleTracking.Api.Models;
using LaboratorySampleTracking.Api.Repositories;
using LaboratorySampleTracking.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace LaboratorySampleTracking.Api.Services;

public class AnalysisUpdateService : IAnalysisUpdateService
{
    private readonly IGenericRepository<AnalysisRequest> _requestRepository;
    private readonly IGenericRepository<AnalysisUpdate> _updateRepository;
    private readonly IHubContext<AnalysisHub> _hubContext;

    public AnalysisUpdateService(
        IGenericRepository<AnalysisRequest> requestRepository,
        IGenericRepository<AnalysisUpdate> updateRepository,
        IHubContext<AnalysisHub> hubContext)
    {
        _requestRepository = requestRepository;
        _updateRepository = updateRepository;
        _hubContext = hubContext;
    }

    public async Task<AnalysisUpdateDto> CreateAsync(
        int requestId,
        CreateAnalysisUpdateDto dto,
        int expertId)
    {
        var request = await _requestRepository.GetByIdAsync(requestId);

        if (request is null)
        {
            throw new KeyNotFoundException("Analysis request not found.");
        }

        if (request.Status != "InProgress")
        {
            throw new InvalidOperationException(
                "Updates can only be added to requests in progress.");
        }

        var update = new AnalysisUpdate
        {
            AnalysisRequestId = requestId,
            StageName = dto.StageName,
            MeasurementParameter = dto.MeasurementParameter,
            MeasurementValue = dto.MeasurementValue,
            MeasurementUnit = dto.MeasurementUnit,
            Note = dto.Note,
            ExpertId = expertId,
            CreatedAt = DateTime.UtcNow
        };

        await _updateRepository.AddAsync(update);
        await _updateRepository.SaveChangesAsync();

        var result = new AnalysisUpdateDto
        {
            Id = update.Id,
            StageName = update.StageName,
            MeasurementParameter = update.MeasurementParameter,
            MeasurementValue = update.MeasurementValue,
            MeasurementUnit = update.MeasurementUnit,
            Note = update.Note,
            CreatedAt = update.CreatedAt
        };

        await _hubContext.Clients
            .Group($"request-{requestId}")
            .SendAsync("AnalysisUpdated", result);

        await _hubContext.Clients.All
            .SendAsync("RequestsChanged");

        return result;
    }
}
