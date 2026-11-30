using ChildrenPath.Platform.Incidents.Domain.Model.Aggregate;
using ChildrenPath.Platform.Incidents.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChildrenPath.Platform.Incidents.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyIncidentsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Incident>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Code).HasMaxLength(20);
            entity.Property(i => i.Type).HasConversion<string>();
            entity.Property(i => i.Severity).HasConversion<string>();
            entity.Property(i => i.Status).HasConversion<string>();
        });

        builder.Entity<IncidentReview>().HasKey(r => r.Id);
        builder.Entity<IncidentActivity>().HasKey(a => a.Id);
    }
}