namespace ChildrenPath.Platform.Incidents.Domain.Model.Entities;

public class IncidentActivity
{
    public int Id { get; set; }
    public string Time { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}