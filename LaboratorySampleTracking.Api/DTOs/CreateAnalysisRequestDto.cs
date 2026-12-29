namespace LaboratorySampleTracking.Api.DTOs;

public class CreateAnalysisRequestDto
{
    public string CompanyName { get; set; } = string.Empty;
    public string SampleName { get; set; } = string.Empty;
    public string SampleType { get; set; } = string.Empty;
    public string SampleDescription { get; set; } = string.Empty;
    public DateTime SamplingDate { get; set; }
}