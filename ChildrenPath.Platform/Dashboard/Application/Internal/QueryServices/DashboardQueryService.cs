using ChildrenPath.Platform.Dashboard.Application.QueryServices;
using ChildrenPath.Platform.Dashboard.Domain.Model.Errors;
using ChildrenPath.Platform.Dashboard.Domain.Model.Queries;
using ChildrenPath.Platform.Dashboard.Domain.Model.ReadModels;
using ChildrenPath.Platform.Dashboard.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Shared.Domain;

namespace ChildrenPath.Platform.Dashboard.Application.Internal.QueryServices;

public class DashboardQueryService : IDashboardQueryService
{
    public Task<Result<DashboardSnapshot>> Handle(GetDashboardForRoleQuery query, CancellationToken cancellationToken)
    {
        DashboardSnapshot? snapshot = query.Type switch
        {
            DashboardType.Company       => BuildCompanySnapshot(),
            DashboardType.Parent        => BuildParentSnapshot(),
            DashboardType.Driver        => BuildDriverSnapshot(),
            DashboardType.Administrator => BuildAdminSnapshot(),
            _                           => null
        };

        return snapshot is null
            ? Task.FromResult(Result<DashboardSnapshot>.Failure(DashboardErrors.InvalidRole))
            : Task.FromResult(Result<DashboardSnapshot>.Success(snapshot));
    }

    // ==========================================
    // COMPANY / OPERATOR
    // ==========================================
    private static DashboardSnapshot BuildCompanySnapshot() => new(
        Type: DashboardType.Company,
        HeroValue: "96.8%",
        Metrics:
        [
            new("trips",    "route",                "12",  "Active trips",     "Routes currently running", "+3",  "up"),
            new("students", "school",               "184", "Students on board","Confirmed by drivers",     "+24", "up"),
            new("alerts",   "notifications_active", "4",   "Open alerts",      "Require attention",        "-2",  "down"),
            new("fleet",    "directions_bus",       "85%", "Fleet usage",      "Vehicles in operation",    "+5%", "up")
        ],
        Vehicles:
        [
            new("kw-204", "KW-204", "Carlos Pérez", -12.0464, -77.0428, "on-route", "Miraflores School Route", 18, 7,  "2 min ago"),
            new("kw-118", "KW-118", "María Gómez",  -12.0931, -77.0465, "delayed",  "San Isidro Morning Route",21, 12, "1 min ago"),
            new("kw-076", "KW-076", "Luis Torres",  -12.1450, -77.0200, "on-route", "Surco Pickup Route",      15, 5,  "Just now")
        ],
        Alerts:
        [
            new(1, "delay", "high", "Route delay detected", "Vehicle KW-118 is 8 minutes behind schedule.", "Today, 7:45 AM", false, "KW-118"),
            new(2, "speed", "medium", "Speed limit exceeded", "Vehicle KW-204 reached 65 km/h in a school zone.", "Today, 7:50 AM", false, "KW-204")
        ],
        OperationItems:
        [
            new("attendance", "Attendance reliability", "96.8%", "184 students confirmed", 96.8, "fact_check"),
            new("punctuality", "Punctuality rate", "91.5%", "On-time arrivals", 91.5, "schedule"),
            new("maintenance", "Vehicles in maintenance", "2", "Out of service today", 20, "build")
        ],
        Activities:
        [
            new("a1", "7:10 AM", "Morning dispatch completed", "12 routes started with assigned drivers.", "completed"),
            new("a2", "7:35 AM", "Delay detected", "KW-118 reported traffic on Javier Prado.", "attention"),
            new("a3", "7:50 AM", "Speed alert", "KW-204 exceeded speed limit.", "risk")
        ]);

    // ==========================================
    // PARENT
    // ==========================================
    private static DashboardSnapshot BuildParentSnapshot() => new(
        Type: DashboardType.Parent,
        HeroValue: "1", // 1 hijo
        Metrics:
        [
            new("children", "school", "1", "Child on board", "Confirmed by driver", null, null),
            new("eta",      "schedule", "12 min", "ETA to school", "On route", "-2", "down"),
            new("attendance", "fact_check", "98%", "Monthly attendance", "Great job!", "+1%", "up")
        ],
        Vehicles:
        [
            new("kw-118", "KW-118", "María Gómez", -12.0931, -77.0465, "on-route", "San Isidro Morning Route", 21, 12, "1 min ago")
        ],
        Alerts:
        [],
        OperationItems:
        [
            new("authorization", "Pending authorizations", "0", "All documents up to date", 100, "verified")
        ],
        Activities:
        [
            new("a1", "7:15 AM", "Child boarded the bus", "Lucía boarded at Calle Pino 42.", "completed")
        ]);

    // ==========================================
    // DRIVER
    // ==========================================
    private static DashboardSnapshot BuildDriverSnapshot() => new(
        Type: DashboardType.Driver,
        HeroValue: "In Route",
        Metrics:
        [
            new("trips", "route", "1", "Active trip", "Morning route", null, null),
            new("students", "school", "21", "Students on board", "Capacity 25", "+2", "up"),
            new("stops", "pin_drop", "3", "Stops remaining", "Next: Av. Larco", "-1", "down")
        ],
        Vehicles:
        [
            new("kw-118", "KW-118", "María Gómez", -12.0931, -77.0465, "on-route", "San Isidro Morning Route", 21, 12, "1 min ago")
        ],
        Alerts:
        [
            new(1, "delay", "medium", "Traffic ahead", "Heavy traffic on Av. Arequipa. Expect 10 min delay.", "Just now", false, "KW-118")
        ],
        OperationItems:
        [
            new("checklist", "Pre-trip checklist", "Completed", "All safety checks passed", 100, "checklist")
        ],
        Activities:
        [
            new("a1", "7:00 AM", "Trip started", "San Isidro Morning Route is now active.", "completed"),
            new("a2", "7:15 AM", "Stop reached", "Picked up 2 students at Calle Pino 42.", "completed")
        ]);

    // ==========================================
    // ADMIN
    // ==========================================
    private static DashboardSnapshot BuildAdminSnapshot() => BuildCompanySnapshot() with { Type = DashboardType.Administrator };
}