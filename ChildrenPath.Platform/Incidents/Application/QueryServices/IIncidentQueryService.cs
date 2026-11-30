using ChildrenPath.Platform.Incidents.Application.ReadModels;
using ChildrenPath.Platform.Incidents.Domain.Model.Queries;

namespace ChildrenPath.Platform.Incidents.Application.QueryServices;

public interface IIncidentQueryService
{
    Task<IncidentDashboardSnapshot> Handle(GetIncidentsDashboardQuery query, CancellationToken ct);
}