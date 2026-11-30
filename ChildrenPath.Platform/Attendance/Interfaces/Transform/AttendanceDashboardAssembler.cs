using ChildrenPath.Platform.Attendance.Domain.Model.ReadModels;
using ChildrenPath.Platform.Attendance.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Attendance.Interfaces.Resources;
using AttendanceEntity = ChildrenPath.Platform.Attendance.Domain.Model.Aggregate.Attendance;

namespace ChildrenPath.Platform.Attendance.Interfaces.Transform;

public static class AttendanceDashboardAssembler
{
    public static AttendanceDashboardResource ToDashboardResource(AttendanceDashboardSnapshot snapshot)
    {
        var records = snapshot.Records.Select(ToDashboardRecordResource).ToList();

        var summary = new AttendanceDashboardSummaryResource(
            TotalAssigned: snapshot.Summary.TotalAssigned,
            OnBoard: snapshot.Summary.OnBoard,
            Arrived: snapshot.Summary.Arrived,
            Waiting: snapshot.Summary.Waiting,
            Absent: snapshot.Summary.Absent,
            PendingConfirmation: snapshot.Summary.PendingConfirmation,
            AttendanceReliability: snapshot.Summary.AttendanceReliability
        );

        var activities = snapshot.Activities.Select(a => new AttendanceDashboardActivityResource(
            Id: $"AA-{a.AttendanceId:D3}",
            Time: a.Timestamp.ToString("HH:mm"),
            Title: a.Title,
            Description: a.Description,
            Status: a.Status
        )).ToList();

        return new AttendanceDashboardResource(summary, records, activities);
    }

    public static AttendanceDashboardRecordResource ToDashboardRecordResource(AttendanceEntity entity)
    {
        return new AttendanceDashboardRecordResource(
            Id: $"ATT-{entity.Id:D3}",
            StudentCode: entity.StudentCode,
            StudentName: entity.StudentName,
            Grade: entity.Grade,
            RouteName: entity.RouteName,
            VehiclePlate: entity.VehiclePlate,
            DriverName: entity.DriverName,
            PickupPoint: entity.PickupPoint,
            School: entity.School,
            EstimatedArrival: entity.EstimatedArrival,
            CheckInTime: entity.BoardingRecord?.BoardedAt.ToString("HH:mm"),
            DropOffTime: entity.DroppedOffAt?.ToString("HH:mm"),
            Status: MapFrontendStatus(entity.Status),
            Reliability: entity.Reliability,
            LastEvent: MapActivityTitle(entity.Status),
            Notes: entity.Notes,
            GuardianName: entity.GuardianName);
    }

    private static string MapFrontendStatus(AttendanceStatus status) => status switch
    {
        AttendanceStatus.Waiting => "waiting",
        AttendanceStatus.Boarded or AttendanceStatus.Late => "on_board",
        AttendanceStatus.DroppedOff => "arrived",
        AttendanceStatus.Absent => "absent",
        AttendanceStatus.PendingConfirmation => "pending_confirmation",
        _ => "waiting"
    };

    private static string MapActivityTitle(AttendanceStatus status) => status switch
    {
        AttendanceStatus.Waiting => "Student marked as waiting",
        AttendanceStatus.Boarded => "Boarding confirmed",
        AttendanceStatus.DroppedOff => "Drop-off confirmed",
        AttendanceStatus.Absent => "Absence registered",
        AttendanceStatus.Late => "Late boarding recorded",
        AttendanceStatus.PendingConfirmation => "Attendance review requested",
        _ => "Attendance updated"
    };
}