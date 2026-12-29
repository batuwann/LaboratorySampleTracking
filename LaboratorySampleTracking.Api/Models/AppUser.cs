namespace LaboratorySampleTracking.Api.Models;

public class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Company";

    public ICollection<AnalysisRequest> AnalysisRequests { get; set; } = new List<AnalysisRequest>();
}