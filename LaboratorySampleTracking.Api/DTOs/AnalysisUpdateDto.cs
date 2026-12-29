namespace LaboratorySampleTracking.Api.DTOs;

public class AnalysisUpdateDto
{
    public int Id { get; set; }
    public string StageName { get; set; } = string.Empty;
    public string MeasurementParameter { get; set; } = string.Empty;
    public string MeasurementValue { get; set; } = string.Empty;
    public string MeasurementUnit { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}