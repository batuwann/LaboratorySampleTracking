namespace LaboratorySampleTracking.Api.DTOs;

public class AnalysisRequestDto
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string SampleName { get; set; } = string.Empty;
    public string SampleType { get; set; } = string.Empty;
    public string SampleDescription { get; set; } = string.Empty;
    public DateTime SamplingDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ResultSummary { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<AnalysisUpdateDto> Updates { get; set; } = new List<AnalysisUpdateDto>();
}