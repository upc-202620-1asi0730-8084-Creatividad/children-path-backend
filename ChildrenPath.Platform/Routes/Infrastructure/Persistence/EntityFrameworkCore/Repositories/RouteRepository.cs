using ChildrenPath.Platform.Routes.Domain.Model.Aggregate;
using ChildrenPath.Platform.Routes.Domain.Model.Entities;
using ChildrenPath.Platform.Routes.Domain.Repositories;
using ChildrenPath.Platform.Shared.Infrastructure;
using ChildrenPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ChildrenPath.Platform.Routes.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class RouteRepository : BaseRepository<SchoolRoute>, IRouteRepository
{
    private readonly AppDbContext _context;

    public RouteRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RouteReview>> ListReviewsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.RouteReviews.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<RouteActivity>> ListActivitiesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.RouteActivities.ToListAsync(cancellationToken);
    }
}