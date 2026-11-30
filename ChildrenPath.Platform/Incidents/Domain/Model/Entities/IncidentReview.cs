namespace ChildrenPath.Platform.Incidents.Domain.Model.Entities;

public class IncidentReview
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string IncidentCode { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
}