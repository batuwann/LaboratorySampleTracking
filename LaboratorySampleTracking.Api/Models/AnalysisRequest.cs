namespace LaboratorySampleTracking.Api.Models;

public class AnalysisRequest
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string SampleName { get; set; } = string.Empty;
    public string SampleType { get; set; } = string.Empty;
    public string SampleDescription { get; set; } = string.Empty;
    public DateTime SamplingDate { get; set; }
    public string Status { get; set; } = "Pending";
    public string ResultSummary { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;

    public ICollection<AnalysisUpdate> Updates { get; set; } = new List<AnalysisUpdate>();
}