using ChildrenPath.Platform.Routes.Application.QueryServices;
using ChildrenPath.Platform.Routes.Domain.Model.Aggregate;
using ChildrenPath.Platform.Routes.Domain.Model.Entities;
using ChildrenPath.Platform.Routes.Domain.Model.Queries;
using ChildrenPath.Platform.Routes.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Routes.Domain.Repositories;

namespace ChildrenPath.Platform.Routes.Application.Internal.QueryServices;

public class RouteQueryService(IRouteRepository routeRepository) : IRouteQueryService
{
    public async Task<IEnumerable<SchoolRoute>> Handle(GetAllRoutesQuery query, CancellationToken ct)
        => await routeRepository.ListAsync(ct);

    public async Task<SchoolRoute?> Handle(GetRouteByIdQuery query, CancellationToken ct)
        => await routeRepository.FindByIdAsync(query.Id, ct);

    public async Task<object> Handle(GetRouteSummaryQuery query, CancellationToken ct)
    {
        var routes = (await routeRepository.ListAsync(ct)).ToList();
        var total = routes.Count;

        return new
        {
            totalRoutes = total,
            activeRoutes = routes.Count(r => r.Status == RouteStatus.Active),
            scheduledStops = routes.Sum(r => r.Stops),
            districtsCovered = routes.Select(r => r.District).Distinct().Count(),
            routeCoverage = total > 0 ? (int)routes.Average(r => r.CoveragePercentage) : 0,
            optimizationScore = total > 0 ? (int)routes.Average(r => r.OptimizationScore) : 0
        };
    }

    public async Task<IEnumerable<RouteReview>> Handle(GetRouteReviewsQuery query, CancellationToken ct)
        => await routeRepository.ListReviewsAsync(ct);

    public async Task<IEnumerable<RouteActivity>> Handle(GetRouteActivitiesQuery query, CancellationToken ct)
        => await routeRepository.ListActivitiesAsync(ct);
}