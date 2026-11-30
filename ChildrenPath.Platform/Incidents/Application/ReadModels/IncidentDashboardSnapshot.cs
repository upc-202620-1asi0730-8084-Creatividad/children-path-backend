using ChildrenPath.Platform.Incidents.Domain.Model.Aggregate;
using ChildrenPath.Platform.Incidents.Domain.Model.Entities;

namespace ChildrenPath.Platform.Incidents.Application.ReadModels;

public record IncidentDashboardSnapshot(
    IEnumerable<Incident> Incidents,
    IEnumerable<IncidentReview> Reviews,
    IEnumerable<IncidentActivity> Activities
);