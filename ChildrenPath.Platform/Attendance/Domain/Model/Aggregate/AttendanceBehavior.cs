using ChildrenPath.Platform.Attendance.Domain.Model.Entities;
using ChildrenPath.Platform.Attendance.Domain.Model.ValueObjects;

namespace ChildrenPath.Platform.Attendance.Domain.Model.Aggregate;

public partial class Attendance
{
    public BoardingRecord? BoardingRecord { get; private set; }
    public AbsenceRecord? AbsenceRecord { get; private set; }

    public void MarkWaiting()
    {
        Status = AttendanceStatus.Waiting;
        DroppedOffAt = null;
        Reliability = 50;
        Notes = $"Student is waiting at {PickupPoint}.";
        Timestamp = DateTime.UtcNow;
    }

    public void MarkBoarding(string location)
    {
        Status = AttendanceStatus.Boarded;
        DroppedOffAt = null;
        Reliability = Math.Max(Reliability, 85);
        Notes = $"{StudentName} boarded vehicle {VehiclePlate}.";
        
        if (BoardingRecord is null)
            BoardingRecord = new BoardingRecord(location);
        else
            BoardingRecord.Record(location);

        Timestamp = DateTime.UtcNow;
    }

    public void MarkDropOff()
    {
        Status = AttendanceStatus.DroppedOff;
        DroppedOffAt = DateTime.UtcNow;
        Reliability = 100;
        Notes = $"{StudentName} arrived at {School}.";
        Timestamp = DateTime.UtcNow;
    }

    public void MarkAbsent(string reason, bool justified)
    {
        Status = AttendanceStatus.Absent;
        DroppedOffAt = null;
        Reliability = 0;
        Notes = reason;
        
        if (AbsenceRecord is null)
            AbsenceRecord = new AbsenceRecord(reason, justified);
        else
            AbsenceRecord.Register(reason, justified);

        Timestamp = DateTime.UtcNow;
    }

    public void MarkPendingConfirmation()
    {
        Status = AttendanceStatus.PendingConfirmation;
        Notes = $"{StudentName} needs attendance confirmation before route closure.";
        Timestamp = DateTime.UtcNow;
    }
    public void MarkLate()
    {
        Status = AttendanceStatus.Late;
        DroppedOffAt = null;
        Reliability = 70;
        Notes = $"{StudentName} boarded late.";
        Timestamp = DateTime.UtcNow;
    }
}