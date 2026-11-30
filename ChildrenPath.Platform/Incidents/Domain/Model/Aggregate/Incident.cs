using ChildrenPath.Platform.Incidents.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Shared.Domain.Model.Aggregates;

namespace ChildrenPath.Platform.Incidents.Domain.Model.Aggregate;

public partial class Incident : AggregateRoot
{
    public int Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    
    public IncidentType Type { get; private set; }
    public IncidentSeverity Severity { get; private set; }
    public IncidentStatus Status { get; private set; }
    
    public string RouteName { get; private set; } = string.Empty;
    public string VehiclePlate { get; private set; } = string.Empty;
    public string DriverName { get; private set; } = string.Empty;
    public string SchoolName { get; private set; } = string.Empty;
    public string District { get; private set; } = string.Empty;
    
    public string ReportedBy { get; private set; } = string.Empty;
    public DateTime ReportedAt { get; private set; }
    public string? StudentName { get; private set; }
    public int EvidenceCount { get; private set; }
    public bool FollowUpRequired { get; private set; }
    public string? Resolution { get; private set; }
    public int ResponseTimeMinutes { get; private set; }

    public Incident() { }

    public Incident(string code, string title, string description, IncidentType type, IncidentSeverity severity, 
        IncidentStatus status, string routeName, string vehiclePlate, string driverName, string schoolName, 
        string district, string reportedBy, int responseTimeMinutes, int evidenceCount = 0, string? studentName = null)
    {
        Code = code.Trim();
        Title = title.Trim();
        Description = description.Trim();
        Type = type;
        Severity = severity;
        Status = status;
        RouteName = routeName.Trim();
        VehiclePlate = vehiclePlate.Trim();
        DriverName = driverName.Trim();
        SchoolName = schoolName.Trim();
        District = district.Trim();
        ReportedBy = reportedBy.Trim();
        ReportedAt = DateTime.UtcNow;
        ResponseTimeMinutes = responseTimeMinutes;
        EvidenceCount = evidenceCount;
        StudentName = studentName;
        FollowUpRequired = status != IncidentStatus.Resolved && status != IncidentStatus.Closed;
    }
}