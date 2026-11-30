using ChildrenPath.Platform.Incidents.Application.QueryServices;
using ChildrenPath.Platform.Incidents.Domain.Model.Aggregate;
using ChildrenPath.Platform.Incidents.Domain.Model.Queries;
using Microsoft.AspNetCore.Mvc;

namespace ChildrenPath.Platform.Incidents.Interfaces.Rest;

[ApiController]
[Route("api/v1")]
public class IncidentsController(IIncidentQueryService queryService) : ControllerBase
{
    [HttpGet("incidentsDashboard")]
    public async Task<IActionResult> GetDashboard(CancellationToken ct)
    {
        var snapshot = await queryService.Handle(new GetIncidentsDashboardQuery(), ct);

        return Ok(new
        {
            incidents = snapshot.Incidents.Select(MapIncident),
            reviews = snapshot.Reviews,
            activities = snapshot.Activities
        });
    }

    private static object MapIncident(Incident i) => new
    {
        id = $"inc-{i.Id:D3}",
        code = i.Code,
        title = i.Title,
        description = i.Description,
        type = i.Type.ToString().ToLower() switch { "routedeviation" => "route_deviation", var t => t },
        severity = i.Severity.ToString().ToLower(),
        status = i.Status.ToString().ToLower() switch { "inreview" => "in_review", var s => s },
        routeName = i.RouteName,
        vehiclePlate = i.VehiclePlate,
        driverName = i.DriverName,
        schoolName = i.SchoolName,
        district = i.District,
        reportedBy = i.ReportedBy,
        reportedAt = i.ReportedAt.ToString("yyyy-MM-ddTHH:mm:ss"),
        studentName = i.StudentName,
        evidenceCount = i.EvidenceCount,
        followUpRequired = i.FollowUpRequired,
        resolution = i.Resolution,
        responseTimeMinutes = i.ResponseTimeMinutes
    };
}