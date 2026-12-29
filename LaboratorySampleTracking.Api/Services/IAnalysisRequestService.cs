using LaboratorySampleTracking.Api.Models;
using LaboratorySampleTracking.Api.DTOs;

namespace LaboratorySampleTracking.Api.Services;

public interface IAnalysisRequestService
{
    Task<PagedResult<AnalysisRequest>> GetAllAsync(int pageNumber, int pageSize, int? userId);
    Task<AnalysisRequest?> GetByIdAsync(int id);
    Task<AnalysisRequest?> GetByIdWithUpdatesAsync(int id);
    Task<AnalysisRequest> CreateAsync(AnalysisRequest request);
    Task UpdateAsync(AnalysisRequest request);
    Task DeleteAsync(int id);
    Task ChangeStatusAsync(int id, string newStatus);
}