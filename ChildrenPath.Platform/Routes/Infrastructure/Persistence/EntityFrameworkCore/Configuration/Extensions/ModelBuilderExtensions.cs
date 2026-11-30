using ChildrenPath.Platform.Routes.Domain.Model.Aggregate;
using ChildrenPath.Platform.Routes.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChildrenPath.Platform.Routes.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyRoutesConfiguration(this ModelBuilder builder)
    {
        // --- SchoolRoute ---
        builder.Entity<SchoolRoute>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Code).IsRequired().HasMaxLength(20);
            entity.Property(r => r.Name).IsRequired().HasMaxLength(120);
            entity.Property(r => r.Status).HasConversion<string>().HasMaxLength(30);

            // Coordenadas: Clave compuesta sin autoincremento
            entity.OwnsMany(r => r.Coordinates, cb =>
            {
                cb.ToTable("RouteCoordinates");
                cb.WithOwner().HasForeignKey("SchoolRouteId");
                cb.HasKey("SchoolRouteId", "Lat", "Lng"); 
            });

            // Checkpoints: Clave compuesta sin autoincremento
            entity.OwnsMany(r => r.Checkpoints, cb =>
            {
                cb.ToTable("RouteCheckpoints");
                cb.WithOwner().HasForeignKey("SchoolRouteId");
                cb.HasKey("SchoolRouteId", "Name");
            });

            // Coordenada del colegio
            entity.OwnsOne(r => r.SchoolCoordinates, cb =>
            {
                cb.ToTable("RouteSchoolCoordinates");
                cb.WithOwner().HasForeignKey("SchoolRouteId");
            });
        });

        // --- Reviews & Activities ---
        builder.Entity<RouteReview>().HasKey(r => r.Id);
        builder.Entity<RouteActivity>().HasKey(a => a.Id);
    }
}