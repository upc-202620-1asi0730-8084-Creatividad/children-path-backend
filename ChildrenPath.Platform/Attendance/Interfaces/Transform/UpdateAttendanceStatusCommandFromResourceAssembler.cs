using ChildrenPath.Platform.Attendance.Domain.Model.Commands;
using ChildrenPath.Platform.Attendance.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Attendance.Interfaces.Resources;

namespace ChildrenPath.Platform.Attendance.Interfaces.Transform;

public static class UpdateAttendanceStatusCommandFromResourceAssembler
{
    public static UpdateAttendanceStatusCommand ToCommandFromResource(int id, UpdateAttendanceStatusResource resource)
    {
        var status = ParseFrontendStatus(resource.Status);
        return new UpdateAttendanceStatusCommand(id, status);
    }

    private static AttendanceStatus ParseFrontendStatus(string status) => status.ToLower() switch
    {
        "waiting" => AttendanceStatus.Waiting,
        "on_board" => AttendanceStatus.Boarded,
        "arrived" => AttendanceStatus.DroppedOff,
        "absent" => AttendanceStatus.Absent,
        "pending_confirmation" => AttendanceStatus.PendingConfirmation,
        _ => AttendanceStatus.Waiting
    };
}