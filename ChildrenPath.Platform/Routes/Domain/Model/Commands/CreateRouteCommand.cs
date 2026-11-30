using ChildrenPath.Platform.Routes.Domain.Model.ValueObjects;

namespace ChildrenPath.Platform.Routes.Domain.Model.Commands;

public record CreateRouteCommand(
    string Code, string Name, string District, string School,
    string ScheduleLabel, string StartTime, string EndTime,
    string AssignedDriver, string AssignedVehicle, int AssignedStudents, int VehicleCapacity,
    int Stops, int CoveragePercentage, int OptimizationScore, string EstimatedDuration,
    RouteStatus Status, string NextServiceAt, string LastOptimizedAt, bool NeedsOptimization, string Color,
    List<RouteCoordinate> Coordinates, List<RouteCheckpoint> Checkpoints, RouteCoordinate SchoolCoordinates
);