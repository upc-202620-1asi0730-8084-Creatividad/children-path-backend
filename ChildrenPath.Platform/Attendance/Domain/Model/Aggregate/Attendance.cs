using ChildrenPath.Platform.Attendance.Domain.Model.ValueObjects;

namespace ChildrenPath.Platform.Attendance.Domain.Model.Aggregate;

/// <summary>
///     Represents the Attendance aggregate root within the Attendance Bounded Context.
/// </summary>
public partial class Attendance
{
    /// <summary>
    ///     Default constructor used by Entity Framework Core persistence.
    /// </summary>
    public Attendance() { }

    /// <summary>
    ///     Short constructor used by the Create command.
    /// </summary>
    public Attendance(int studentId, int tripId) : this()
    {
        StudentId = studentId;
        TripId = tripId;
        Timestamp = DateTime.UtcNow;
        Status = AttendanceStatus.Waiting;
        Reliability = 50;
        Notes = "Awaiting status update.";
        
        StudentCode = "ST-PENDING";
        StudentName = "Pending Student";
        Grade = "N/A";
        GuardianName = "N/A";
        RouteName = "N/A";
        VehiclePlate = "N/A";
        DriverName = "N/A";
        PickupPoint = "N/A";
        School = "N/A";
        EstimatedArrival = "00:00";
    }

    /// <summary>
    ///     Full constructor used by the Seed and integrations.
    /// </summary>
    public Attendance(
        int studentId, int tripId,
        string studentCode, string studentName, string grade, string guardianName,
        string routeName, string vehiclePlate, string driverName,
        string pickupPoint, string school, string estimatedArrival) : this()
    {
        StudentId = studentId;
        TripId = tripId;
        StudentCode = studentCode.Trim();
        StudentName = studentName.Trim();
        Grade = grade.Trim();
        GuardianName = guardianName.Trim();
        RouteName = routeName.Trim();
        VehiclePlate = vehiclePlate.Trim();
        DriverName = driverName.Trim();
        PickupPoint = pickupPoint.Trim();
        School = school.Trim();
        EstimatedArrival = estimatedArrival.Trim();
        
        Timestamp = DateTime.UtcNow;
        Status = AttendanceStatus.Waiting;
        Reliability = 50;
        Notes = "Awaiting status update.";
    }

    // --- Properties ---
    public int Id { get; set; }
    public int StudentId { get; private set; }
    public int TripId { get; private set; }
    public DateTime Timestamp { get; private set; } = DateTime.UtcNow;
    public DateTime? DroppedOffAt { get; private set; }
    public AttendanceStatus Status { get; private set; } = AttendanceStatus.Waiting;
    
    // Denormalized fields
    public string StudentCode { get; private set; } = string.Empty;
    public string StudentName { get; private set; } = string.Empty;
    public string Grade { get; private set; } = string.Empty;
    public string GuardianName { get; private set; } = string.Empty;
    public string RouteName { get; private set; } = string.Empty;
    public string VehiclePlate { get; private set; } = string.Empty;
    public string DriverName { get; private set; } = string.Empty;
    public string PickupPoint { get; private set; } = string.Empty;
    public string School { get; private set; } = string.Empty;
    public string EstimatedArrival { get; private set; } = string.Empty;
    public int Reliability { get; private set; }
    public string Notes { get; private set; } = string.Empty;
}