namespace LaboratorySampleTracking.Api.Models;

public class AnalysisUpdate
{
    public int Id { get; set; }
    public int AnalysisRequestId { get; set; }
    public string StageName { get; set; } = string.Empty;
    public string MeasurementParameter { get; set; } = string.Empty;
    public string MeasurementValue { get; set; } = string.Empty;
    public string MeasurementUnit { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int ExpertId { get; set; }

    public AnalysisRequest AnalysisRequest { get; set; } = null!;
}