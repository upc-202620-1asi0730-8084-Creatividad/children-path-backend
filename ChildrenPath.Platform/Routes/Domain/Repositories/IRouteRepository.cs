using ChildrenPath.Platform.Routes.Domain.Model.Aggregate;
using ChildrenPath.Platform.Routes.Domain.Model.Entities;
using ChildrenPath.Platform.Shared.Domain.Repositories;

namespace ChildrenPath.Platform.Routes.Domain.Repositories;

public interface IRouteRepository : IBaseRepository<SchoolRoute>
{
    // Métodos específicos para el dashboard
    Task<IEnumerable<RouteReview>> ListReviewsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<RouteActivity>> ListActivitiesAsync(CancellationToken cancellationToken = default);
}