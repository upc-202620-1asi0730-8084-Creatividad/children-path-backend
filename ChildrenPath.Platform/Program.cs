using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using ChildrenPath.Platform.Shared.Infrastructure;
using ChildrenPath.Platform.Shared.Domain.Repositories;
using ChildrenPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using ChildrenPath.Platform.Dashboard.Domain.Repositories;
using ChildrenPath.Platform.Dashboard.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using ChildrenPath.Platform.Fleet.Domain.Repositories;
using ChildrenPath.Platform.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Fleet.Application.CommandServices;
using ChildrenPath.Platform.Fleet.Application.QueryServices;
using ChildrenPath.Platform.Fleet.Application.Internal.CommandServices;
using ChildrenPath.Platform.Fleet.Application.Internal.QueryServices;

using ChildrenPath.Platform.Companies.Domain.Repositories;
using ChildrenPath.Platform.Companies.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Companies.Application.CommandServices;
using ChildrenPath.Platform.Companies.Application.QueryServices;
using ChildrenPath.Platform.Companies.Application.Internal.CommandServices;
using ChildrenPath.Platform.Companies.Application.Internal.QueryServices;

using ChildrenPath.Platform.Students.Domain.Repositories;
using ChildrenPath.Platform.Students.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Students.Application.CommandServices;
using ChildrenPath.Platform.Students.Application.QueryServices;
using ChildrenPath.Platform.Students.Application.Internal.CommandServices;
using ChildrenPath.Platform.Students.Application.Internal.QueryServices;

using ChildrenPath.Platform.Alerts.Domain.Repositories;
using ChildrenPath.Platform.Alerts.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Alerts.Application.CommandServices;
using ChildrenPath.Platform.Alerts.Application.QueryServices;
using ChildrenPath.Platform.Alerts.Application.Internal.CommandServices;
using ChildrenPath.Platform.Alerts.Application.Internal.QueryServices;

using ChildrenPath.Platform.Trips.Domain.Repositories;
using ChildrenPath.Platform.Trips.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Trips.Application.CommandServices;
using ChildrenPath.Platform.Trips.Application.QueryServices;
using ChildrenPath.Platform.Trips.Application.Internal.CommandServices;
using ChildrenPath.Platform.Trips.Application.Internal.QueryServices;

using ChildrenPath.Platform.Analytics.Domain.Repositories;
using ChildrenPath.Platform.Analytics.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Analytics.Application.CommandServices;
using ChildrenPath.Platform.Analytics.Application.QueryServices;
using ChildrenPath.Platform.Analytics.Application.Internal.CommandServices;
using ChildrenPath.Platform.Analytics.Application.Internal.QueryServices;
using ChildrenPath.Platform.Analytics.Application.QueryServices;
using ChildrenPath.Platform.Analytics.Application.Internal.QueryServices;

using ChildrenPath.Platform.Attendance.Domain.Repositories;
using ChildrenPath.Platform.Attendance.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Attendance.Application.CommandServices;
using ChildrenPath.Platform.Attendance.Application.QueryServices;
using ChildrenPath.Platform.Attendance.Application.Internal.CommandServices;
using ChildrenPath.Platform.Attendance.Application.Internal.QueryServices;

using ChildrenPath.Platform.Iam.Application.CommandServices;
using ChildrenPath.Platform.Iam.Application.Internal.CommandServices;
using ChildrenPath.Platform.Iam.Application.Internal.OutboundServices;
using ChildrenPath.Platform.Iam.Application.Internal.QueryServices;
using ChildrenPath.Platform.Iam.Application.QueryServices;
using ChildrenPath.Platform.Iam.Domain.Repositories;
using ChildrenPath.Platform.Iam.Infrastructure.Hashing.BCrypt.Services;
using ChildrenPath.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Iam.Infrastructure.Tokens.Jwt.Services;

using ChildrenPath.Platform.Tracking.Application.CommandServices;
using ChildrenPath.Platform.Tracking.Application.Internal.CommandServices;
using ChildrenPath.Platform.Tracking.Application.Internal.QueryServices;
using ChildrenPath.Platform.Tracking.Application.QueryServices;
using ChildrenPath.Platform.Tracking.Domain.Repositories;
using ChildrenPath.Platform.Tracking.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using ChildrenPath.Platform.Profiles.Application.CommandServices;
using ChildrenPath.Platform.Profiles.Application.Internal.CommandServices;
using ChildrenPath.Platform.Profiles.Application.QueryServices;
using ChildrenPath.Platform.Profiles.Application.Internal.QueryServices;
using ChildrenPath.Platform.Profiles.Domain.Repositories;
using ChildrenPath.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using ChildrenPath.Platform.Assignments.Domain.Repositories;
using ChildrenPath.Platform.Assignments.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Assignments.Application.CommandServices;
using ChildrenPath.Platform.Assignments.Application.QueryServices;
using ChildrenPath.Platform.Assignments.Application.Internal.CommandServices;
using ChildrenPath.Platform.Assignments.Application.Internal.QueryServices;
using ChildrenPath.Platform.Dashboard.Application.Internal.QueryServices;
using ChildrenPath.Platform.Dashboard.Application.QueryServices;
using ChildrenPath.Platform.Drivers.Domain.Repositories;
using ChildrenPath.Platform.Drivers.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Drivers.Application.CommandServices;
using ChildrenPath.Platform.Drivers.Application.QueryServices;
using ChildrenPath.Platform.Drivers.Application.Internal.CommandServices;
using ChildrenPath.Platform.Drivers.Application.Internal.QueryServices;
using ChildrenPath.Platform.Iam.Domain.Model.Aggregates;
using ChildrenPath.Platform.Incidents.Application.Internal.QueryServices;
using ChildrenPath.Platform.Incidents.Application.QueryServices;
using ChildrenPath.Platform.Incidents.Domain.Repositories;
using ChildrenPath.Platform.Incidents.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Routes.Application.CommandServices;
using ChildrenPath.Platform.Routes.Application.Internal.CommandServices;
using ChildrenPath.Platform.Routes.Application.Internal.QueryServices;
using ChildrenPath.Platform.Routes.Application.QueryServices;
using ChildrenPath.Platform.Routes.Domain.Repositories;
using ChildrenPath.Platform.Routes.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Subscriptions.Domain.Repositories;
using ChildrenPath.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChildrenPath.Platform.Subscriptions.Application.CommandServices;
using ChildrenPath.Platform.Subscriptions.Application.QueryServices;
using ChildrenPath.Platform.Subscriptions.Application.Internal.CommandServices;
using ChildrenPath.Platform.Subscriptions.Application.Internal.QueryServices;



var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CONFIGURACIÓN DE SERVICIOS (DI)
// ==========================================

builder.Services.AddControllers();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Children Path API";
        document.Info.Version = "v1";
        document.Info.Description = "RESTful API for Children Path School Transport Platform";
        return Task.CompletedTask;
    });
});

// Configurar CORS para permitir peticiones del Frontend (Vue)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "http://localhost:3000",
                "https://children-path-4d5c3.web.app",
                "https://children-path-4d5c3.firebaseapp.com"
            )
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ==========================================
// CONFIGURACIÓN DE BASE DE DATOS
// ==========================================

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró la cadena de conexión DefaultConnection."
    );
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString)
);; 

// --- INYECCIÓN DE DEPENDENCIAS (BOUNDED CONTEXTS) ---

// Repositorios y UoW
builder.Services.AddScoped<IUserRepository, UserRepository>();
// builder.Services.AddScoped<IUnitOfWork, UnitOfWork>(); // Ya lo tienes registrado del Shared

// Servicios
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();

// Infraestructura IAM
builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Shared Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Fleet Bounded Context
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IFleetRepository, FleetRepository>();
builder.Services.AddScoped<IMaintenanceAlertRepository, MaintenanceAlertRepository>();
builder.Services.AddScoped<IMaintenanceRecordRepository, MaintenanceRecordRepository>();
builder.Services.AddScoped<IVehicleDocumentRepository, VehicleDocumentRepository>();
builder.Services.AddScoped<IVehicleCommandService, VehicleCommandService>();
builder.Services.AddScoped<IVehicleQueryService, VehicleQueryService>();
builder.Services.AddScoped<IFleetCommandService, FleetCommandService>();
builder.Services.AddScoped<IFleetQueryService, FleetQueryService>();

// Companies Bounded Context
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<ISchoolContractRepository, SchoolContractRepository>();
builder.Services.AddScoped<ICompanyMemberRepository, CompanyMemberRepository>();
builder.Services.AddScoped<IComplianceItemRepository, ComplianceItemRepository>();
builder.Services.AddScoped<ICompanyActivityRepository, CompanyActivityRepository>();
builder.Services.AddScoped<ICompanyCommandService, CompanyCommandService>();
builder.Services.AddScoped<ICompanyQueryService, CompanyQueryService>();

// Students Bounded Context
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentActivityRepository, StudentActivityRepository>();
builder.Services.AddScoped<IStudentCommandService, StudentCommandService>();
builder.Services.AddScoped<IStudentQueryService, StudentQueryService>();

// Drivers Bounded Context
builder.Services.AddScoped<IDriverRepository, DriverRepository>();
builder.Services.AddScoped<IDriverActivityRepository, DriverActivityRepository>();
builder.Services.AddScoped<IDriverCommandService, DriverCommandService>();
builder.Services.AddScoped<IDriverQueryService, DriverQueryService>();

// Repositorios
builder.Services.AddScoped<IAlertRepository, AlertRepository>();
// builder.Services.AddScoped<INotificationTemplateRepository, NotificationTemplateRepository>();

// Servicios de Aplicación (Commands & Queries)
builder.Services.AddScoped<IAlertCommandService, AlertCommandService>();
builder.Services.AddScoped<IAlertQueryService, AlertQueryService>();
builder.Services.AddScoped<IAlertDashboardQueryService, AlertDashboardQueryService>();   // ← NUEVO

// Trips Bounded Context
builder.Services.AddScoped<ITripRepository, TripRepository>();

builder.Services.AddScoped<ITripCommandService, TripCommandService>();
builder.Services.AddScoped<ITripQueryService, TripQueryService>();

// Analytics Bounded Context
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IReportCommandService, ReportCommandService>();
builder.Services.AddScoped<IReportQueryService, ReportQueryService>();
builder.Services.AddScoped<IAnalyticsDashboardQueryService, AnalyticsDashboardQueryService>(); // ← NUEVO

// Attendance Bounded Context
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IAttendanceQueryService, AttendanceQueryService>();
builder.Services.AddScoped<IAttendanceCommandService, AttendanceCommandService>();
builder.Services.AddScoped<IAttendanceDashboardQueryService, AttendanceDashboardQueryService>();
// Tracking Bounded Context
builder.Services.AddScoped<ITrackingSessionRepository, TrackingSessionRepository>();
builder.Services.AddScoped<ITrackingCommandService, TrackingCommandService>();
builder.Services.AddScoped<ITrackingQueryService, TrackingQueryService>();
builder.Services.AddScoped<ITrackingDashboardQueryService, TrackingDashboardQueryService>();

// Profiles Bounded Context
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();   // ← AGREGAR
builder.Services.AddScoped<IProfileCommandService, ProfileCommandService>();
builder.Services.AddScoped<IProfileQueryService, ProfileQueryService>();

// Assignments Bounded Context
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
builder.Services.AddScoped<IAssignmentCommandService, AssignmentCommandService>();
builder.Services.AddScoped<IAssignmentQueryService, AssignmentQueryService>();
builder.Services.AddScoped<IAssignmentDashboardQueryService, AssignmentDashboardQueryService>();


// Subscriptions Bounded Context
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IPlanCommandService, PlanCommandService>();
builder.Services.AddScoped<IPlanQueryService, PlanQueryService>();
builder.Services.AddScoped<ISubscriptionCommandService, SubscriptionCommandService>();
builder.Services.AddScoped<ISubscriptionQueryService, SubscriptionQueryService>();

builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardQueryService, DashboardQueryService>();

builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IRouteQueryService, RouteQueryService>();
builder.Services.AddScoped<IRouteCommandService, RouteCommandService>();

// Incidents
builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
builder.Services.AddScoped<IIncidentQueryService, IncidentQueryService>();

// ==========================================
// 2. CONSTRUCCIÓN DE LA APP
// ==========================================
var app = builder.Build();

// ==========================================
// 3. MIGRACIONES Y SEED (SIEMPRE)
// ==========================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync(); 
        await SeedData.InitializeAsync(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al migrar o sembrar la base de datos.");
    }
}

// ==========================================
// 4. PIPELINE DE HTTP (MIDDLEWARES)
// ==========================================

// Habilitamos Scalar/OpenAPI en TODOS los entornos (Desarrollo y Producción)
// Al no usar .RequireAuthorization(), evitamos el error 500.
app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.WithTitle("Children Path API Reference")
        .WithTheme(ScalarTheme.Moon);
});

app.UseCors("AllowVueApp");
app.UseAuthorization();
app.MapControllers();

app.Run();