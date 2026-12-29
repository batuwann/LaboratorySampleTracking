using LaboratorySampleTracking.Api.DTOs;

namespace LaboratorySampleTracking.Api.Services;

public interface IAnalysisUpdateService
{
    Task<AnalysisUpdateDto> CreateAsync(int requestId, CreateAnalysisUpdateDto dto, int expertId);
}