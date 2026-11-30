using ChildrenPath.Platform.Routes.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Shared.Domain.Model.Aggregates;

namespace ChildrenPath.Platform.Routes.Domain.Model.Aggregate;

public partial class SchoolRoute : AggregateRoot
{
    public int Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string District { get; private set; } = string.Empty;
    public string School { get; private set; } = string.Empty;
    
    public string ScheduleLabel { get; private set; } = string.Empty;
    public string StartTime { get; private set; } = string.Empty;
    public string EndTime { get; private set; } = string.Empty;
    
    public string AssignedDriver { get; private set; } = string.Empty;
    public string AssignedVehicle { get; private set; } = string.Empty;
    public int AssignedStudents { get; private set; }
    public int VehicleCapacity { get; private set; }
    
    public int Stops { get; private set; }
    public int CoveragePercentage { get; private set; }
    public int OptimizationScore { get; private set; }
    public string EstimatedDuration { get; private set; } = string.Empty;
    
    public RouteStatus Status { get; private set; } = RouteStatus.Scheduled;
    public string NextServiceAt { get; private set; } = string.Empty;
    public string LastOptimizedAt { get; private set; } = string.Empty;
    public bool NeedsOptimization { get; private set; }
    public string Color { get; private set; } = "#1b83c9";

    // Navegación (Owned Entities)
    public List<RouteCheckpoint> Checkpoints { get; private set; } = new();
    public List<RouteCoordinate> Coordinates { get; private set; } = new();
    public RouteCoordinate SchoolCoordinates { get; private set; } = new();

    public SchoolRoute() { }

    public SchoolRoute(
        string code, string name, string district, string school,
        string scheduleLabel, string startTime, string endTime,
        string assignedDriver, string assignedVehicle, int assignedStudents, int vehicleCapacity,
        int stops, int coveragePercentage, int optimizationScore, string estimatedDuration,
        RouteStatus status, string nextServiceAt, string lastOptimizedAt, bool needsOptimization, string color)
    {
        Code = code.Trim();
        Name = name.Trim();
        District = district.Trim();
        School = school.Trim();
        ScheduleLabel = scheduleLabel.Trim();
        StartTime = startTime.Trim();
        EndTime = endTime.Trim();
        AssignedDriver = assignedDriver.Trim();
        AssignedVehicle = assignedVehicle.Trim();
        AssignedStudents = assignedStudents;
        VehicleCapacity = vehicleCapacity;
        Stops = stops;
        CoveragePercentage = coveragePercentage;
        OptimizationScore = optimizationScore;
        EstimatedDuration = estimatedDuration.Trim();
        Status = status;
        NextServiceAt = nextServiceAt;
        LastOptimizedAt = lastOptimizedAt;
        NeedsOptimization = needsOptimization;
        Color = color;
    }
}