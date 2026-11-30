using ChildrenPath.Platform.Incidents.Application.QueryServices;
using ChildrenPath.Platform.Incidents.Application.ReadModels;
using ChildrenPath.Platform.Incidents.Domain.Model.Queries;
using ChildrenPath.Platform.Incidents.Domain.Repositories;

namespace ChildrenPath.Platform.Incidents.Application.Internal.QueryServices;

public class IncidentQueryService(IIncidentRepository incidentRepository) : IIncidentQueryService
{
    public async Task<IncidentDashboardSnapshot> Handle(GetIncidentsDashboardQuery query, CancellationToken ct)
    {
        var incidents = await incidentRepository.ListAsync(ct);
        var reviews = await incidentRepository.ListReviewsAsync(ct);
        var activities = await incidentRepository.ListActivitiesAsync(ct);

        return new IncidentDashboardSnapshot(incidents, reviews, activities);
    }
}