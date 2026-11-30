using ChildrenPath.Platform.Routes.Application.CommandServices;
using ChildrenPath.Platform.Routes.Application.QueryServices;
using ChildrenPath.Platform.Routes.Domain.Model.Commands;
using ChildrenPath.Platform.Routes.Domain.Model.Queries;
using ChildrenPath.Platform.Routes.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Shared.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace ChildrenPath.Platform.Routes.Interfaces.Rest;

[ApiController]
[Route("api/v1")]
public class RoutesController(
    IRouteQueryService queryService,
    IRouteCommandService commandService) : ControllerBase
{
    [HttpGet("schoolRoutes")]
    public async Task<IActionResult> GetSchoolRoutes(CancellationToken ct)
    {
        var routes = await queryService.Handle(new GetAllRoutesQuery(), ct);
        return Ok(routes.Select(MapToResource));
    }

    [HttpGet("routeSummary")]
    public async Task<IActionResult> GetSummary(CancellationToken ct)
        => Ok(await queryService.Handle(new GetRouteSummaryQuery(), ct));

    [HttpGet("routeReviews")]
    public async Task<IActionResult> GetReviews(CancellationToken ct)
        => Ok(await queryService.Handle(new GetRouteReviewsQuery(), ct));

    [HttpGet("routeActivities")]
    public async Task<IActionResult> GetActivities(CancellationToken ct)
        => Ok(await queryService.Handle(new GetRouteActivitiesQuery(), ct));

    [HttpPost("schoolRoutes")]
    public async Task<IActionResult> CreateRoute([FromBody] CreateRouteCommand command, CancellationToken ct)
    {
        var result = await commandService.Handle(command, ct);
        return ResultActionResultAssembler.ToActionResult(this, result, route => Ok(MapToResource(route)));
    }

    [HttpPut("schoolRoutes/{id:int}")]
    public async Task<IActionResult> UpdateRoute(int id, [FromBody] UpdateRouteCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest("ID mismatch");
        
        var result = await commandService.Handle(command, ct);
        return ResultActionResultAssembler.ToActionResult(this, result, route => Ok(MapToResource(route)));
    }

    [HttpDelete("schoolRoutes/{id:int}")]
    public async Task<IActionResult> DeleteRoute(int id, CancellationToken ct)
    {
        var result = await commandService.Handle(new DeleteRouteCommand(id), ct);
        return ResultActionResultAssembler.ToActionResult(this, result, _ => NoContent());
    }

    // Mapper (se mantiene igual para el frontend)
    private static object MapToResource(ChildrenPath.Platform.Routes.Domain.Model.Aggregate.SchoolRoute r) => new
    {
        id = r.Id, code = r.Code, name = r.Name, district = r.District, school = r.School,
        scheduleLabel = r.ScheduleLabel, startTime = r.StartTime, endTime = r.EndTime,
        assignedDriver = r.AssignedDriver, assignedVehicle = r.AssignedVehicle,
        assignedStudents = r.AssignedStudents, vehicleCapacity = r.VehicleCapacity,
        stops = r.Stops, coveragePercentage = r.CoveragePercentage, optimizationScore = r.OptimizationScore,
        estimatedDuration = r.EstimatedDuration, status = r.Status.ToString().ToLower(),
        nextServiceAt = r.NextServiceAt, lastOptimizedAt = r.LastOptimizedAt,
        needsOptimization = r.NeedsOptimization, color = r.Color,
        coordinates = r.Coordinates.Select(c => new { lat = c.Lat, lng = c.Lng }),
        checkpoints = r.Checkpoints.Select(c => new { name = c.Name, lat = c.Lat, lng = c.Lng, type = c.Type }),
        schoolCoordinates = new { lat = r.SchoolCoordinates.Lat, lng = r.SchoolCoordinates.Lng }
    };
}