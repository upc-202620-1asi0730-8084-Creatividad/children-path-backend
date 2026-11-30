using ChildrenPath.Platform.Routes.Domain.Model.ValueObjects;

namespace ChildrenPath.Platform.Routes.Domain.Model.Commands;

public record UpdateRouteCommand(
    int Id, string Name, string District, string School,
    string AssignedDriver, string AssignedVehicle, int AssignedStudents, 
    int VehicleCapacity, int Stops, RouteStatus Status
);