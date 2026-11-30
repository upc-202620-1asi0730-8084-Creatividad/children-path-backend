using ChildrenPath.Platform.Attendance.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;
using AttendanceEntity = ChildrenPath.Platform.Attendance.Domain.Model.Aggregate.Attendance;

namespace ChildrenPath.Platform.Attendance.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyAttendanceConfiguration(this ModelBuilder builder)
    {
        // --- Attendance ---
        builder.Entity<AttendanceEntity>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();

            entity.Property(a => a.StudentId).IsRequired();
            entity.Property(a => a.TripId).IsRequired();
            entity.Property(a => a.Timestamp).IsRequired();
            
            // ¡OJO AQUÍ! Forzamos que el Enum se guarde como string (VARCHAR) en la BD
            entity.Property(a => a.Status).HasConversion<string>().IsRequired().HasMaxLength(30);

            // Propiedades denormalizadas (Todas como strings)
            entity.Property(a => a.StudentCode).HasMaxLength(30);
            entity.Property(a => a.StudentName).HasMaxLength(120);
            entity.Property(a => a.Grade).HasMaxLength(60);
            entity.Property(a => a.GuardianName).HasMaxLength(120);
            entity.Property(a => a.RouteName).HasMaxLength(120);
            entity.Property(a => a.VehiclePlate).HasMaxLength(30);
            entity.Property(a => a.DriverName).HasMaxLength(120);
            entity.Property(a => a.PickupPoint).HasMaxLength(250);
            entity.Property(a => a.School).HasMaxLength(120);
            entity.Property(a => a.EstimatedArrival).HasMaxLength(20);
            entity.Property(a => a.Reliability).IsRequired();
            entity.Property(a => a.Notes).HasMaxLength(500);

            // Relaciones 1:1
            entity.HasOne(a => a.BoardingRecord)
                  .WithOne()
                  .HasForeignKey<BoardingRecord>(br => br.AttendanceId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.AbsenceRecord)
                  .WithOne()
                  .HasForeignKey<AbsenceRecord>(ar => ar.AttendanceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // --- BoardingRecord ---
        builder.Entity<BoardingRecord>(entity =>
        {
            entity.HasKey(br => br.Id);
            entity.Property(br => br.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(br => br.AttendanceId).IsRequired();
            entity.Property(br => br.Location).IsRequired().HasMaxLength(250);
            entity.Property(br => br.BoardedAt).IsRequired();
        });

        // --- AbsenceRecord ---
        builder.Entity<AbsenceRecord>(entity =>
        {
            entity.HasKey(ar => ar.Id);
            entity.Property(ar => ar.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(ar => ar.AttendanceId).IsRequired();
            entity.Property(ar => ar.Reason).IsRequired().HasMaxLength(500);
            entity.Property(ar => ar.Justified).IsRequired();
        });
    }
}