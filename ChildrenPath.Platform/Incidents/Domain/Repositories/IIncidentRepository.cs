using ChildrenPath.Platform.Incidents.Domain.Model.Aggregate;
using ChildrenPath.Platform.Incidents.Domain.Model.Entities;
using ChildrenPath.Platform.Shared.Domain.Repositories; // <-- Para IBaseRepository

namespace ChildrenPath.Platform.Incidents.Domain.Repositories;

public interface IIncidentRepository : IBaseRepository<Incident>
{
    Task<IEnumerable<IncidentReview>> ListReviewsAsync(CancellationToken ct);
    Task<IEnumerable<IncidentActivity>> ListActivitiesAsync(CancellationToken ct);
}