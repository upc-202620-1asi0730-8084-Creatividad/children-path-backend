using ChildrenPath.Platform.Incidents.Domain.Model.Aggregate;
using ChildrenPath.Platform.Incidents.Domain.Model.Entities;
using ChildrenPath.Platform.Incidents.Domain.Repositories;
using ChildrenPath.Platform.Shared.Infrastructure;
using ChildrenPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ChildrenPath.Platform.Incidents.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class IncidentRepository : BaseRepository<Incident>, IIncidentRepository
{
    private readonly AppDbContext _context;
    public IncidentRepository(AppDbContext context) : base(context) => _context = context;

    // Si te da error 'IncidentReviews', asegúrate de agregar los DbSets en AppDbContext (Paso 3)
    public async Task<IEnumerable<IncidentReview>> ListReviewsAsync(CancellationToken ct)
        => await _context.IncidentReviews.ToListAsync(ct);

    public async Task<IEnumerable<IncidentActivity>> ListActivitiesAsync(CancellationToken ct)
        => await _context.IncidentActivities.ToListAsync(ct);
}