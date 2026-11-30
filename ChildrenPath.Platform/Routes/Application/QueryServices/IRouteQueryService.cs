using ChildrenPath.Platform.Routes.Domain.Model.Aggregate;
using ChildrenPath.Platform.Routes.Domain.Model.Entities;
using ChildrenPath.Platform.Routes.Domain.Model.Queries;

namespace ChildrenPath.Platform.Routes.Application.QueryServices;

public interface IRouteQueryService
{
    Task<IEnumerable<SchoolRoute>> Handle(GetAllRoutesQuery query, CancellationToken ct);
    Task<SchoolRoute?> Handle(GetRouteByIdQuery query, CancellationToken ct);
    Task<object> Handle(GetRouteSummaryQuery query, CancellationToken ct);
    Task<IEnumerable<RouteReview>> Handle(GetRouteReviewsQuery query, CancellationToken ct);
    Task<IEnumerable<RouteActivity>> Handle(GetRouteActivitiesQuery query, CancellationToken ct);
}