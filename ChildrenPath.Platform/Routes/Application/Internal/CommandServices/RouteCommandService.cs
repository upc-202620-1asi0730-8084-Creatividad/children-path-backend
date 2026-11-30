using ChildrenPath.Platform.Routes.Application.CommandServices;
using ChildrenPath.Platform.Routes.Domain.Model.Aggregate;
using ChildrenPath.Platform.Routes.Domain.Model.Commands;
using ChildrenPath.Platform.Routes.Domain.Repositories;
using ChildrenPath.Platform.Shared.Domain;
using ChildrenPath.Platform.Shared.Domain.Model;
using ChildrenPath.Platform.Shared.Domain.Repositories;

namespace ChildrenPath.Platform.Routes.Application.Internal.CommandServices;

public class RouteCommandService(IRouteRepository routeRepository, IUnitOfWork unitOfWork) : IRouteCommandService
{
    public async Task<Result<SchoolRoute>> Handle(CreateRouteCommand command, CancellationToken ct)
    {
        var route = new SchoolRoute(
            command.Code, command.Name, command.District, command.School,
            command.ScheduleLabel, command.StartTime, command.EndTime,
            command.AssignedDriver, command.AssignedVehicle, command.AssignedStudents, command.VehicleCapacity,
            command.Stops, command.CoveragePercentage, command.OptimizationScore, command.EstimatedDuration,
            command.Status, command.NextServiceAt, command.LastOptimizedAt, command.NeedsOptimization, command.Color
        );

        route.Coordinates.AddRange(command.Coordinates);
        route.Checkpoints.AddRange(command.Checkpoints);
        route.SchoolCoordinates.Lat = command.SchoolCoordinates.Lat;
        route.SchoolCoordinates.Lng = command.SchoolCoordinates.Lng;
        
        await routeRepository.AddAsync(route, ct);
        await unitOfWork.CompleteAsync(ct);

        return Result<SchoolRoute>.Success(route);
    }

    public async Task<Result<SchoolRoute>> Handle(UpdateRouteCommand command, CancellationToken ct)
    {
        var route = await routeRepository.FindByIdAsync(command.Id, ct);
        if (route == null) return Result<SchoolRoute>.Failure(Error.NotFound("Route.NotFound", "Route not found"));        
        routeRepository.Update(route);
        await unitOfWork.CompleteAsync(ct);

        return Result<SchoolRoute>.Success(route);
    }

    public async Task<Result<bool>> Handle(DeleteRouteCommand command, CancellationToken ct)
    {
        var route = await routeRepository.FindByIdAsync(command.Id, ct);
        if (route == null) return Result<bool>.Failure(Error.NotFound("Route.NotFound", "Route not found"));

        routeRepository.Remove(route);
        await unitOfWork.CompleteAsync(ct);

        return Result<bool>.Success(true);
    }
}