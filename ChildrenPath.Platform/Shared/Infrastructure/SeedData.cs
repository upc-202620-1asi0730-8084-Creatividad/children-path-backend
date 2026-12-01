using ChildrenPath.Platform.Alerts.Domain.Model.Aggregate;
using ChildrenPath.Platform.Alerts.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Analytics.Domain.Model.Aggregate;
using ChildrenPath.Platform.Analytics.Domain.Model.Entities;
using ChildrenPath.Platform.Analytics.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Assignments.Domain.Model.Aggregate;
using ChildrenPath.Platform.Assignments.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Companies.Domain.Model.Aggregates;
using ChildrenPath.Platform.Companies.Domain.Model.Entities;
using ChildrenPath.Platform.Dashboard.Application.QueryServices;
using ChildrenPath.Platform.Dashboard.Domain.Model.Errors;
using ChildrenPath.Platform.Dashboard.Domain.Model.Queries;
using ChildrenPath.Platform.Dashboard.Domain.Model.ReadModels;
using ChildrenPath.Platform.Dashboard.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Trips.Domain.Model.Aggregate;
using ChildrenPath.Platform.Trips.Domain.Model.Entities;
using ChildrenPath.Platform.Trips.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Students.Domain.Model.Aggregates;
using ChildrenPath.Platform.Students.Domain.Model.Entities;
using ChildrenPath.Platform.Students.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Subscriptions.Domain.Model.Aggregate;
using ChildrenPath.Platform.Subscriptions.Domain.Model.Entities;
using ChildrenPath.Platform.Subscriptions.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Drivers.Domain.Model.Aggregates;
using ChildrenPath.Platform.Drivers.Domain.Model.Entities;
using ChildrenPath.Platform.Drivers.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Fleet.Domain.Model.Aggregates;
using ChildrenPath.Platform.Fleet.Domain.Model.Entities;
using ChildrenPath.Platform.Incidents.Domain.Model.Aggregate;
using ChildrenPath.Platform.Incidents.Domain.Model.Entities;
using ChildrenPath.Platform.Incidents.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Routes.Domain.Model.Aggregate;
using ChildrenPath.Platform.Routes.Domain.Model.Entities;
using ChildrenPath.Platform.Routes.Domain.Model.ValueObjects;
using ChildrenPath.Platform.Shared.Domain;
using ChildrenPath.Platform.Tracking.Domain.Model.Aggregate;
using ChildrenPath.Platform.Tracking.Domain.Model.Entities;
using ChildrenPath.Platform.Tracking.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;
using AttendanceEntity = ChildrenPath.Platform.Attendance.Domain.Model.Aggregate.Attendance;


namespace ChildrenPath.Platform.Shared.Infrastructure;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await SeedAlertsAsync(db);
        await SeedCompaniesAsync(db);
        await SeedTripsAsync(db);
        await SeedStudentsAsync(db);
        await SeedSubscriptionsAsync(db);
        await SeedDriversAsync(db);
        await SeedFleetAsync(db);
        await SeedTrackingAsync(db);
        await SeedAssignmentsAsync(db);
        await SeedAnalyticsAsync(db);
        await SeedAttendanceAsync(db);
        await SeedRoutesAsync(db);
        await SeedIncidentsAsync(db);

    }

    // ==========================================
    // ALERTS
    // ==========================================
    private static async Task SeedAlertsAsync(AppDbContext db)
    {
        if (await db.Alerts.AnyAsync()) return;  // idempotente

        var now = DateTimeOffset.UtcNow;

        var alerts = new List<Alert>
        {
            // ---------- HOY ----------
            CreateAlert(1001, AlertType.Delay, AlertPriority.High,
                "Bus is running 15 minutes behind schedule on the San Isidro Morning route.",
                now.AddMinutes(-5)),

            CreateAlert(1002, AlertType.Emergency, AlertPriority.Critical,
                "Emergency button pressed by the driver. Immediate attention required.",
                now.AddMinutes(-22)),

            CreateAlert(1003, AlertType.SpeedViolation, AlertPriority.Medium,
                "Vehicle exceeded 60 km/h in a 40 km/h school zone.",
                now.AddHours(-1).AddMinutes(-15)),

            CreateAlert(1001, AlertType.RouteDeviation, AlertPriority.High,
                "Vehicle deviated from the planned route near Miraflores.",
                now.AddHours(-2)),

            CreateAlert(1004, AlertType.Absence, AlertPriority.Low,
                "Student did not board at the assigned pickup point.",
                now.AddHours(-3).AddMinutes(-30)),

            CreateAlert(1005, AlertType.Delay, AlertPriority.Medium,
                "Bus delayed by heavy traffic on Javier Prado.",
                now.AddHours(-5)),

            CreateAlert(1002, AlertType.RouteDeviation, AlertPriority.Medium,
                "Unexpected stop detected outside the scheduled pickup area.",
                now.AddHours(-7)),

            // ---------- AYER ----------
            CreateAlert(1003, AlertType.SpeedViolation, AlertPriority.High,
                "Vehicle reached 75 km/h on an urban road.",
                now.AddDays(-1).AddHours(-2)),

            CreateAlert(1004, AlertType.Absence, AlertPriority.Low,
                "Student was marked absent on the afternoon route.",
                now.AddDays(-1).AddHours(-6)),

            // ---------- HACE 2 DÍAS ----------
            CreateAlert(1005, AlertType.Emergency, AlertPriority.Critical,
                "Minor collision reported near the school entrance.",
                now.AddDays(-2).AddHours(-1)),

            CreateAlert(1001, AlertType.Delay, AlertPriority.Low,
                "Bus arrived 5 minutes late due to a road closure.",
                now.AddDays(-2).AddHours(-3)),

            // ---------- HACE 3 DÍAS ----------
            CreateAlert(1002, AlertType.RouteDeviation, AlertPriority.Medium,
                "Vehicle took an alternative route to avoid a traffic jam.",
                now.AddDays(-3).AddHours(-1))
        };

        db.Alerts.AddRange(alerts);
        await db.SaveChangesAsync();
    }
    // ==========================================
    // HELPER
    // ==========================================
    private static Alert CreateAlert(
        int tripId,
        AlertType type,
        AlertPriority priority,
        string message,
        DateTimeOffset createdAt)
    {
        var alert = new Alert(tripId, type, priority, message)
        {
            CreatedAt = createdAt,
            UpdatedAt = createdAt
        };
        return alert;
    }
    
    private static async Task SeedCompaniesAsync(AppDbContext db)
    {
        if (await db.Companies.AnyAsync()) return; // Idempotente

        // 1. Crear la Compañía
        var company = new Company
        {
            LegalName = "Transportes Escolares del Perú S.A.C.",
            CommercialName = "TransEscolar S.A.C.",
            Ruc = "20601234567",
            Status = "active",
            Plan = "Enterprise Fleet",
            PlanLimitVehicles = 30,
            PlanLimitStudents = 1800,
            AdminName = "Carlos Mendoza",
            AdminEmail = "cmendoza@transescolar.pe",
            Phone = "+51 987 654 321",
            Address = "Av. Javier Prado Este 2450, San Borja, Lima",
            OperatingDistricts = "San Borja, Surco, La Molina, Miraflores, San Isidro",
            Verified = true,
            LicenseExpiration = DateTime.UtcNow.AddYears(2)
        };

        db.Companies.Add(company);
        await db.SaveChangesAsync(); // Guardamos para generar el CompanyId

        var companyId = company.Id;

        // 2. Crear Ítems de Cumplimiento (Compliance Items)
        var complianceItems = new List<ComplianceItem>
        {
            new() { 
                CompanyId = companyId, 
                Title = "SOAT de la flota", 
                Category = "Legal",
                Owner = "Carlos Mendoza",
                DueDate = DateTime.UtcNow.AddDays(15), 
                Status = "pending",
                Severity = "high",
                Description = "Renovación anual del seguro obligatorio para los 30 buses."
            },
            new() { 
                CompanyId = companyId, 
                Title = "Revisión técnica de buses", 
                Category = "Maintenance",
                Owner = "Ana Torres",
                DueDate = DateTime.UtcNow.AddDays(-5), 
                Status = "completed",
                Severity = "medium",
                Description = "Inspección técnica vehicular realizada satisfactoriamente."
            }
        };
        db.ComplianceItems.AddRange(complianceItems);

        // 3. Crear Contratos Escolares (School Contracts) - Usando RenewalDate
        var contracts = new List<SchoolContract>
        {
            new() { 
                CompanyId = companyId, 
                SchoolName = "Lima Norte School", 
                District = "San Isidro",
                RouteCount = 3,
                StudentCount = 120,
                ContactName = "Prof. Ricardo Palma",
                RenewalDate = DateTime.UtcNow.AddMonths(6),
                Status = "active",
                Score = 95,
                Notes = "Contrato anual con opción a renovación."
            },
            new() { 
                CompanyId = companyId, 
                SchoolName = "San Isidro International", 
                District = "Surco",
                RouteCount = 5,
                StudentCount = 250,
                ContactName = "Sra. Julia Torres",
                RenewalDate = DateTime.UtcNow.AddMonths(3),
                Status = "active",
                Score = 88,
                Notes = "Solicitaron agregar una nueva ruta en Miraflores."
            }
        };
        db.SchoolContracts.AddRange(contracts);

        // 4. Crear Miembros (Company Members)
        var members = new List<CompanyMember>
        {
            new() { 
                CompanyId = companyId, 
                Name = "Carlos Mendoza", 
                Email = "cmendoza@transescolar.pe", 
                Role = "Admin", 
                Status = "active",
                Scope = "All Access",
                LastAccess = DateTime.UtcNow.AddHours(-1)
            },
            new() { 
                CompanyId = companyId, 
                Name = "Ana Torres", 
                Email = "atorres@transescolar.pe", 
                Role = "Dispatcher", 
                Status = "active",
                Scope = "Fleet Management",
                LastAccess = DateTime.UtcNow.AddDays(-1)
            }
        };
        db.CompanyMembers.AddRange(members);

        // 5. Crear Actividades Recientes (Company Activities)
        var activities = new List<CompanyActivity>
        {
            new() { 
                CompanyId = companyId, 
                Title = "Nuevo contrato firmado", 
                Description = "San Isidro International", 
                Time = DateTime.UtcNow.AddHours(-2),
                Status = "completed"
            },
            new() { 
                CompanyId = companyId, 
                Title = "Vehículo añadido", 
                Description = "KW-204 agregado a la flota", 
                Time = DateTime.UtcNow.AddDays(-1),
                Status = "completed"
            },
            new() { 
                CompanyId = companyId, 
                Title = "Mantenimiento completado", 
                Description = "Bus principal revisado", 
                Time = DateTime.UtcNow.AddDays(-2),
                Status = "completed"
            }
        };
        db.CompanyActivities.AddRange(activities);

        await db.SaveChangesAsync();
    }
    
        private static async Task SeedStudentsAsync(AppDbContext db)
    {
        if (await db.Students.AnyAsync()) return; // Idempotente

        // 1. Crear Estudiantes con sus Guardianes y Puntos de Recogida
        var student1 = new Student
        {
            Code = "STU-001",
            FirstName = "Lucía",
            LastName = "Vargas",
            Grade = "4th Grade",
            SchoolName = "Lima Norte School",
            BirthDate = new DateTime(2016, 5, 12),
            Status = "active",
            AuthorizationStatus = "approved",
            LastAttendanceStatus = "present",
            AttendanceRate = 98,
            RouteName = "San Isidro Morning Route",
            RouteCode = "TRP-1001",
            AssignedVehicle = "KW-118",
            AssignedDriver = "Elena Castillo",
            EmergencyContact = "+51 900 111 223",
            PickupWindow = "06:45 - 06:55",
            Guardians = new List<Guardian>
            {
                new() { FullName = "Rosa Vargas", Phone = "+51 900 111 222", Email = "rosa.vargas@example.com", Relationship = "Mother" }
            },
            PickupPoint = new PickupPoint { Address = "Calle Pino 42, San Isidro", Latitude = -12.097, Longitude = -77.036 }
        };

        var student2 = new Student
        {
            Code = "STU-002",
            FirstName = "Mateo",
            LastName = "Flores",
            Grade = "5th Grade",
            SchoolName = "San Isidro International",
            BirthDate = new DateTime(2015, 8, 22),
            Status = "active",
            AuthorizationStatus = "pending",
            LastAttendanceStatus = "absent",
            AttendanceRate = 85,
            RouteName = "Miraflores School Route",
            RouteCode = "TRP-1002",
            AssignedVehicle = "KW-204",
            AssignedDriver = "Carlos Ruiz",
            EmergencyContact = "+51 900 222 334",
            PickupWindow = "07:00 - 07:10",
            Guardians = new List<Guardian>
            {
                new() { FullName = "Carlos Flores", Phone = "+51 900 222 333", Email = "carlos.f@example.com", Relationship = "Father" }
            },
            PickupPoint = new PickupPoint { Address = "Av. Larco 123, Miraflores", Latitude = -12.121, Longitude = -77.030 },
            MedicalNotes = new List<MedicalNote>
            {
                new() { Description = "Severe peanut allergy. Requires EpiPen on bus.", Severity = MedicalSeverity.Critical }
            }
        };

        var student3 = new Student
        {
            Code = "STU-003",
            FirstName = "Sofía",
            LastName = "Rojas",
            Grade = "3rd Grade",
            SchoolName = "Lima Norte School",
            BirthDate = new DateTime(2017, 2, 15),
            Status = "active",
            AuthorizationStatus = "approved",
            LastAttendanceStatus = "present",
            AttendanceRate = 100,
            RouteName = "Surco Afternoon Route",
            RouteCode = "TRP-1003",
            AssignedVehicle = "KW-305",
            AssignedDriver = "Ana Torres",
            EmergencyContact = "+51 900 333 445",
            PickupWindow = "15:30 - 15:40",
            Guardians = new List<Guardian>
            {
                new() { FullName = "María Rojas", Phone = "+51 900 333 444", Email = "maria.r@example.com", Relationship = "Mother" }
            },
            PickupPoint = new PickupPoint { Address = "Av. Benavides 456, Surco", Latitude = -12.145, Longitude = -77.020 }
        };

        db.Students.AddRange(student1, student2, student3);
        await db.SaveChangesAsync(); // Guardamos para generar los IDs

        // 2. Crear Actividades de Estudiantes (Para el endpoint de Activities)
        var activities = new List<StudentActivity>
        {
            new() { 
                StudentId = student1.Id, 
                StudentCode = student1.Code, 
                StudentName = $"{student1.FirstName} {student1.LastName}", 
                OccurredAt = DateTime.UtcNow.AddHours(-1), 
                Title = "Boarded the bus", 
                Description = "Student boarded at Calle Pino 42", 
                Status = "completed" 
            },
            new() { 
                StudentId = student2.Id, 
                StudentCode = student2.Code, 
                StudentName = $"{student2.FirstName} {student2.LastName}", 
                OccurredAt = DateTime.UtcNow.AddHours(-2), 
                Title = "Marked absent", 
                Description = "Student did not show up at pickup point", 
                Status = "warning" 
            },
            new() { 
                StudentId = student3.Id, 
                StudentCode = student3.Code, 
                StudentName = $"{student3.FirstName} {student3.LastName}", 
                OccurredAt = DateTime.UtcNow.AddDays(-1), 
                Title = "Medical note updated", 
                Description = "New allergy information added", 
                Status = "completed" 
            }
        };

        db.Set<StudentActivity>().AddRange(activities);
        await db.SaveChangesAsync();
    }

    private static async Task SeedSubscriptionsAsync(AppDbContext db)
    {
        if (await db.Plans.AnyAsync()) return; // Idempotente

        // 1. Crear los Planes
        var basicPlan = new Plan("basic", "Basic Plan", 49.99m, PlanType.Basic, 5, 50, 2, isFeatured: false);
        var premiumPlan = new Plan("premium", "Premium Plan", 99.99m, PlanType.Premium, 15, 200, 5, isFeatured: true);
        var enterprisePlan = new Plan("enterprise", "Enterprise Plan", 249.99m, PlanType.Enterprise, 30, 1000, 15, isFeatured: false);

        db.Plans.AddRange(basicPlan, premiumPlan, enterprisePlan);
        await db.SaveChangesAsync(); // Guardamos para obtener los IDs

        // 2. Crear la Suscripción (asumiendo userId = 1)
        var subscription = new Subscription(
            userId: 1, 
            planId: premiumPlan.Id, 
            startDate: DateTime.UtcNow.AddMonths(-1), 
            endDate: DateTime.UtcNow.AddMonths(1),
            contractOwner: "TransEscolar S.A.C.",
            billingEmail: "billing@transescolar.pe",
            renewalMode: RenewalMode.Automatic,
            vehiclesUsed: 10,
            studentsUsed: 150,
            usersUsed: 3
        );

        // 3. Añadir Facturas (Invoices)
        subscription.AddInvoice(
            invoiceNumber: "INV-2026-001", 
            description: "Premium Plan - Monthly", 
            amount: 99.99m, 
            currency: "USD", 
            status: InvoiceStatus.Paid, 
            paymentMethodSummary: "Visa ••4242"
        );

        subscription.AddInvoice(
            invoiceNumber: "INV-2026-002", 
            description: "Premium Plan - Monthly", 
            amount: 99.99m, 
            currency: "USD", 
            status: InvoiceStatus.Pending, 
            paymentMethodSummary: "Visa ••4242"
        );

        // 4. Añadir Métodos de Pago
        subscription.AddPaymentMethod(
            brand: CardBrand.Visa, 
            last4: "4242", 
            holder: "Carlos Mendoza", 
            expiresOn: "12/28", 
            makePrimary: true
        );

        subscription.AddPaymentMethod(
            brand: CardBrand.Mastercard, 
            last4: "5555", 
            holder: "TransEscolar S.A.C.", 
            expiresOn: "06/27", 
            makePrimary: false
        );

        db.Subscriptions.Add(subscription);
        await db.SaveChangesAsync();
    }
    
        private static async Task SeedDriversAsync(AppDbContext db)
    {
        if (await db.Drivers.AnyAsync()) return; // Idempotente

        // 1. Crear los Conductores
        var driver1 = new Driver
        {
            Code = "DRV-001",
            FullName = "Elena Castillo",
            Phone = "+51 987 654 320",
            Email = "elena.castillo@example.com",
            LicenseNumber = "AIIb-458722",
            LicenseClass = "A-IIb",
            LicenseExpiry = DateTime.UtcNow.AddYears(2), // Vigente
            Status = DriverStatus.Available,
            PhotoInitials = "EC",
            AssignedVehicle = "KW-118",
            AssignedRoute = "San Isidro Morning Route",
            AvailabilityLabel = "Available today",
            TripsToday = 0,
            StudentsAssigned = 12,
            SafetyScore = 96,
            PunctualityScore = 92,
            LastCheckIn = DateTime.UtcNow.AddHours(-1),
            DocumentsValid = true,
            YearsOfExperience = 8,
            Availabilities = new List<DriverAvailability>
            {
                new() { DayOfWeek = "Monday", StartTime = new TimeSpan(6, 0, 0), EndTime = new TimeSpan(14, 0, 0) },
                new() { DayOfWeek = "Tuesday", StartTime = new TimeSpan(6, 0, 0), EndTime = new TimeSpan(14, 0, 0) }
            }
        };

        var driver2 = new Driver
        {
            Code = "DRV-002",
            FullName = "Carlos Ruiz",
            Phone = "+51 987 654 321",
            Email = "carlos.ruiz@example.com",
            LicenseNumber = "AIIb-998811",
            LicenseClass = "A-IIIb",
            LicenseExpiry = DateTime.UtcNow.AddMonths(6), // Vigente
            Status = DriverStatus.OnRoute,
            PhotoInitials = "CR",
            AssignedVehicle = "KW-204",
            AssignedRoute = "Miraflores School Route",
            AvailabilityLabel = "On route to Miraflores",
            TripsToday = 1,
            StudentsAssigned = 18,
            SafetyScore = 88,
            PunctualityScore = 85,
            LastCheckIn = DateTime.UtcNow.AddMinutes(-30),
            DocumentsValid = true,
            YearsOfExperience = 5
        };

        var driver3 = new Driver
        {
            Code = "DRV-003",
            FullName = "Luis Paredes",
            Phone = "+51 987 654 322",
            Email = "luis.paredes@example.com",
            LicenseNumber = "AIIa-112233",
            LicenseClass = "A-IIa",
            LicenseExpiry = DateTime.UtcNow.AddDays(-10), // ¡Vencida! Para que salga en reviews
            Status = DriverStatus.Review,
            PhotoInitials = "LP",
            AssignedVehicle = "KW-401",
            AssignedRoute = "La Molina Morning Route",
            AvailabilityLabel = "Pending document review",
            TripsToday = 0,
            StudentsAssigned = 0,
            SafetyScore = 75,
            PunctualityScore = 80,
            DocumentsValid = false, // Documentos inválidos
            YearsOfExperience = 2
        };

        db.Drivers.AddRange(driver1, driver2, driver3);
        await db.SaveChangesAsync(); // Guardamos para obtener los IDs

        // 2. Crear Actividades/Shifts recientes
        var activities = new List<DriverActivity>
        {
            new() { 
                DriverId = driver1.Id, 
                DriverName = driver1.FullName, 
                OccurredAt = DateTime.UtcNow.AddHours(-1), 
                Title = "Checked in", 
                Description = "Driver checked in for morning shift", 
                Status = "completed" 
            },
            new() { 
                DriverId = driver2.Id, 
                DriverName = driver2.FullName, 
                OccurredAt = DateTime.UtcNow.AddMinutes(-30), 
                Title = "Started trip", 
                Description = "Started Miraflores School Route", 
                Status = "in-progress" 
            },
            new() { 
                DriverId = driver3.Id, 
                DriverName = driver3.FullName, 
                OccurredAt = DateTime.UtcNow.AddDays(-1), 
                Title = "Document expired", 
                Description = "Driver license expired. Cannot assign routes.", 
                Status = "warning" 
            }
        };

        db.Set<DriverActivity>().AddRange(activities);
        await db.SaveChangesAsync();
    }

        private static async Task SeedFleetAsync(AppDbContext db)
    {
        if (await db.Fleets.AnyAsync()) return; // Idempotente

        // 1. Crear la Flota Principal
        var mainFleet = new TransportFleet
        {
            Name = "TransEscolar Main Fleet",
            Description = "Primary fleet for Lima Norte and San Isidro schools",
            CompanyId = 1 // Asumiendo que la compañía creada antes tiene Id = 1
        };

        db.Fleets.Add(mainFleet);
        await db.SaveChangesAsync();

        // 2. Crear Vehículos
        var vehicle1 = new Vehicle
        {
            Plate = "KW-118",
            Code = "VH-001",
            Brand = "Toyota",
            Model = "Hiace",
            Year = 2022,
            Capacity = 18,
            AssignedStudents = 12,
            DriverName = "Elena Castillo",
            RouteName = "San Isidro Morning Route",
            Status = "available",
            EnergyType = "diesel",
            OwnershipType = "company",
            NextMaintenanceDate = DateTime.UtcNow.AddDays(15),
            LastInspectionDate = DateTime.UtcNow.AddMonths(-1),
            MileageKm = 45000,
            AvailabilityScore = 95,
            DocumentsValid = true,
            FleetId = mainFleet.Id
        };

        var vehicle2 = new Vehicle
        {
            Plate = "KW-204",
            Code = "VH-002",
            Brand = "Mercedes-Benz",
            Model = "Sprinter",
            Year = 2021,
            Capacity = 20,
            AssignedStudents = 18,
            DriverName = "Carlos Ruiz",
            RouteName = "Miraflores School Route",
            Status = "on-route",
            EnergyType = "diesel",
            OwnershipType = "company",
            NextMaintenanceDate = DateTime.UtcNow.AddMonths(1),
            LastInspectionDate = DateTime.UtcNow.AddMonths(-2),
            MileageKm = 62000,
            AvailabilityScore = 88,
            DocumentsValid = true,
            FleetId = mainFleet.Id
        };

        var vehicle3 = new Vehicle
        {
            Plate = "KW-305",
            Code = "VH-003",
            Brand = "Hyundai",
            Model = "County",
            Year = 2019,
            Capacity = 25,
            AssignedStudents = 0,
            DriverName = "",
            RouteName = "",
            Status = "maintenance",
            EnergyType = "gasoline",
            OwnershipType = "company",
            NextMaintenanceDate = DateTime.UtcNow.AddDays(-2), // Atrasado
            LastInspectionDate = DateTime.UtcNow.AddMonths(-6),
            MileageKm = 120000,
            AvailabilityScore = 40,
            DocumentsValid = false, // Para que salga en alertas
            FleetId = mainFleet.Id
        };

        db.Vehicles.AddRange(vehicle1, vehicle2, vehicle3);
        await db.SaveChangesAsync();

        // 3. Añadir Documentos a los Vehículos
        db.VehicleDocuments.AddRange(
            new VehicleDocument 
            { 
                VehicleId = vehicle1.Id, 
                DocumentType = "SOAT", 
                DocumentNumber = "SOAT-2026-118", 
                IssueDate = DateTime.UtcNow.AddMonths(-6), 
                ExpiryDate = DateTime.UtcNow.AddMonths(6) 
            },
            new VehicleDocument 
            { 
                VehicleId = vehicle2.Id, 
                DocumentType = "Revisión Técnica", 
                DocumentNumber = "RT-2026-204", 
                IssueDate = DateTime.UtcNow.AddMonths(-3), 
                ExpiryDate = DateTime.UtcNow.AddMonths(9) 
            }
        );

        // 4. Crear Alertas de Mantenimiento
        var alerts = new List<MaintenanceAlert>
        {
            new() { 
                VehicleId = vehicle3.Id,
                VehicleCode = vehicle3.Code,
                Plate = vehicle3.Plate,
                Title = "Brake pads replacement",
                DueDate = "Overdue",
                Priority = "high",
                Description = "Front brake pads are worn out. Vehicle is unsafe to drive.",
                IsResolved = false
            },
            new() { 
                VehicleId = vehicle1.Id,
                VehicleCode = vehicle1.Code,
                Plate = vehicle1.Plate,
                Title = "Oil change service",
                DueDate = "In 5 days",
                Priority = "medium",
                Description = "Routine oil change and filter replacement.",
                IsResolved = false
            }
        };

        db.MaintenanceAlerts.AddRange(alerts);
        await db.SaveChangesAsync();
    }
        

    private static async Task SeedTrackingAsync(AppDbContext db)
    {
        if (await db.TrackingSessions.AnyAsync()) return; // Idempotente

        // 1. Crear Sesión de Tracking para el Viaje 1 (San Isidro)
        // Usamos coordenadas reales de Lima (San Isidro) para que el mapa del frontend pinte bien
        var session1 = new TrackingSession(
            tripId: 1, 
            vehicleId: 1, 
            initialLat: -12.0970, 
            initialLng: -77.0360, 
            speed: 45.5
        );
        
        // Simulamos el movimiento del vehículo añadiendo ubicaciones
        session1.AddLocation(-12.0950, -77.0340, 50.0);
        session1.AddLocation(-12.0900, -77.0300, 48.2);

        // Añadimos Estimaciones de llegada (ETAs)
        session1.AddETA(DateTime.UtcNow.AddMinutes(15), 15, 2);
        session1.AddETA(DateTime.UtcNow.AddMinutes(30), 30, 3);

        // 2. Crear Sesión de Tracking para el Viaje 2 (Miraflores)
        var session2 = new TrackingSession(
            tripId: 2, 
            vehicleId: 2, 
            initialLat: -12.1210, 
            initialLng: -77.0300, 
            speed: 30.0
        );

        session2.AddLocation(-12.1250, -77.0280, 28.5);
        session2.AddETA(DateTime.UtcNow.AddMinutes(10), 10, 2);

        // 3. Crear Sesión de Tracking para el Viaje 4 (La Molina)
        var session3 = new TrackingSession(
            tripId: 4, 
            vehicleId: 4, 
            initialLat: -12.0800, 
            initialLng: -76.9500, 
            speed: 55.0
        );

        // Añadir a la Base de Datos
        db.TrackingSessions.AddRange(session1, session2, session3);
        await db.SaveChangesAsync();
    }
    
    private static async Task SeedTripsAsync(AppDbContext db)
{
    if (await db.Trips.AnyAsync()) return;

    var trips = new List<Trip>();

    // ─────────────────────────────────────────────
    // TRIP 1 — InProgress · San Isidro Morning · 2/3 stops
    // ─────────────────────────────────────────────
    var t1 = new Trip(
        "TRP-1001", "San Isidro Morning Route", "KW-118", "Elena Castillo",
        "Lima Norte School", "San Isidro", TripShift.Morning,
        "06:45", "07:45", 18);
    t1.Start();
    t1.UpdateStudentsCount(12);
    var t1s1 = new RouteStop("Calle Pino 42", "San Isidro", 1, "06:45"); t1s1.MarkAsReached();
    var t1s2 = new RouteStop("Av. Javier Prado", "San Isidro", 2, "07:00"); t1s2.MarkAsReached();
    var t1s3 = new RouteStop("Lima Norte School", "San Isidro", 3, "07:45");
    t1.AddStop(t1s1); t1.AddStop(t1s2); t1.AddStop(t1s3);
    t1.AddIncidentLog(new TripIncidentLog("All students boarded on time at first stop."));
    trips.Add(t1);

    // ─────────────────────────────────────────────
    // TRIP 2 — Delayed · Miraflores Morning · 1/3 stops
    // ─────────────────────────────────────────────
    var t2 = new Trip(
        "TRP-1002", "Miraflores School Route", "KW-204", "Carlos Ruiz",
        "San Isidro International", "Miraflores", TripShift.Morning,
        "07:00", "08:15", 20);
    t2.MarkDelayed();
    t2.UpdateStudentsCount(18);
    var t2s1 = new RouteStop("Parque Kennedy", "Miraflores", 1, "07:00"); t2s1.MarkAsReached();
    var t2s2 = new RouteStop("Av. Larco", "Miraflores", 2, "07:15");
    var t2s3 = new RouteStop("San Isidro International", "Miraflores", 3, "08:15");
    t2.AddStop(t2s1); t2.AddStop(t2s2); t2.AddStop(t2s3);
    t2.AddIncidentLog(new TripIncidentLog("Heavy traffic on Av. Arequipa. 15 min delay."));
    trips.Add(t2);

    // ─────────────────────────────────────────────
    // TRIP 3 — Completed · Surco Afternoon · 3/3 stops
    // ─────────────────────────────────────────────
    var t3 = new Trip(
        "TRP-1003", "Surco Afternoon Route", "KW-305", "Ana Torres",
        "Lima Norte School", "Surco", TripShift.Afternoon,
        "15:30", "16:45", 18);
    t3.Complete();
    t3.UpdateStudentsCount(15);
    var t3s1 = new RouteStop("Lima Norte School", "Surco", 1, "15:30"); t3s1.MarkAsReached();
    var t3s2 = new RouteStop("Av. Benavides", "Surco", 2, "16:00"); t3s2.MarkAsReached();
    var t3s3 = new RouteStop("Calle Pino 42", "Surco", 3, "16:45"); t3s3.MarkAsReached();
    t3.AddStop(t3s1); t3.AddStop(t3s2); t3.AddStop(t3s3);
    t3.AddIncidentLog(new TripIncidentLog("All students dropped off safely."));
    trips.Add(t3);

    // ─────────────────────────────────────────────
    // TRIP 4 — Scheduled · La Molina Morning · 0/2 stops
    // ─────────────────────────────────────────────
    var t4 = new Trip(
        "TRP-1004", "La Molina Morning Route", "KW-401", "Luis Paredes",
        "San Isidro International", "La Molina", TripShift.Morning,
        "06:30", "07:30", 18);
    t4.UpdateStudentsCount(0);
    t4.AddStop(new RouteStop("La Molina Park", "La Molina", 1, "06:30"));
    t4.AddStop(new RouteStop("San Isidro International", "La Molina", 2, "07:30"));
    trips.Add(t4);

    // ─────────────────────────────────────────────
    // TRIP 5 — Cancelled · San Borja Afternoon
    // ─────────────────────────────────────────────
    var t5 = new Trip(
        "TRP-1005", "San Borja Afternoon Route", "KW-118", "Elena Castillo",
        "Lima Norte School", "San Borja", TripShift.Afternoon,
        "15:45", "17:00", 18);
    t5.Cancel();
    t5.AddStop(new RouteStop("San Borja Sur", "San Borja", 1, "15:45"));
    t5.AddStop(new RouteStop("Lima Norte School", "San Borja", 2, "17:00"));
    t5.AddIncidentLog(new TripIncidentLog("Trip cancelled due to mechanical failure."));
    trips.Add(t5);

    // ─────────────────────────────────────────────
    // TRIP 6 — InProgress · Surco Morning · 1/3 stops
    // ─────────────────────────────────────────────
    var t6 = new Trip(
        "TRP-1006", "Surco Morning Express", "KW-401", "Luis Paredes",
        "Lima Norte School", "Surco", TripShift.Morning,
        "06:50", "07:55", 16);
    t6.Start();
    t6.UpdateStudentsCount(14);
    var t6s1 = new RouteStop("Av. Benavides", "Surco", 1, "06:50"); t6s1.MarkAsReached();
    t6.AddStop(t6s1);
    t6.AddStop(new RouteStop("Av. Arequipa", "Surco", 2, "07:15"));
    t6.AddStop(new RouteStop("Lima Norte School", "Surco", 3, "07:55"));
    trips.Add(t6);

    // ─────────────────────────────────────────────
    // TRIP 7 — Delayed · Miraflores Afternoon · 2/3 stops
    // ─────────────────────────────────────────────
    var t7 = new Trip(
        "TRP-1007", "Miraflores Afternoon Return", "KW-204", "Carlos Ruiz",
        "San Isidro International", "Miraflores", TripShift.Afternoon,
        "16:00", "17:10", 20);
    t7.MarkDelayed();
    t7.UpdateStudentsCount(17);
    var t7s1 = new RouteStop("San Isidro International", "Miraflores", 1, "16:00"); t7s1.MarkAsReached();
    var t7s2 = new RouteStop("Av. Larco", "Miraflores", 2, "16:25"); t7s2.MarkAsReached();
    t7.AddStop(t7s1); t7.AddStop(t7s2);
    t7.AddStop(new RouteStop("Parque Kennedy", "Miraflores", 3, "17:10"));
    t7.AddIncidentLog(new TripIncidentLog("Parent pickup delayed. 10 min delay."));
    trips.Add(t7);

    // ─────────────────────────────────────────────
    // TRIP 8 — Completed · San Isidro Morning · 3/3
    // ─────────────────────────────────────────────
    var t8 = new Trip(
        "TRP-1008", "San Isidro Morning", "KW-118", "Elena Castillo",
        "Lima Norte School", "San Isidro", TripShift.Morning,
        "06:45", "07:45", 18);
    t8.Complete();
    t8.UpdateStudentsCount(17);
    var t8s1 = new RouteStop("Calle Pino 42", "San Isidro", 1, "06:45"); t8s1.MarkAsReached();
    var t8s2 = new RouteStop("Av. Javier Prado", "San Isidro", 2, "07:00"); t8s2.MarkAsReached();
    var t8s3 = new RouteStop("Lima Norte School", "San Isidro", 3, "07:45"); t8s3.MarkAsReached();
    t8.AddStop(t8s1); t8.AddStop(t8s2); t8.AddStop(t8s3);
    trips.Add(t8);

    // ─────────────────────────────────────────────
    // TRIP 9 — Scheduled · La Molina Afternoon
    // ─────────────────────────────────────────────
    var t9 = new Trip(
        "TRP-1009", "La Molina Afternoon", "KW-401", "Luis Paredes",
        "San Isidro International", "La Molina", TripShift.Afternoon,
        "16:15", "17:30", 18);
    t9.AddStop(new RouteStop("La Molina Park", "La Molina", 1, "16:15"));
    t9.AddStop(new RouteStop("San Isidro International", "La Molina", 2, "17:30"));
    trips.Add(t9);

    // ─────────────────────────────────────────────
    // TRIP 10 — Completed · Surco Afternoon · 3/3
    // ─────────────────────────────────────────────
    var t10 = new Trip(
        "TRP-1010", "Surco Afternoon Return", "KW-305", "Ana Torres",
        "Lima Norte School", "Surco", TripShift.Afternoon,
        "15:30", "16:45", 18);
    t10.Complete();
    t10.UpdateStudentsCount(16);
    var t10s1 = new RouteStop("Lima Norte School", "Surco", 1, "15:30"); t10s1.MarkAsReached();
    var t10s2 = new RouteStop("Av. Benavides", "Surco", 2, "16:00"); t10s2.MarkAsReached();
    var t10s3 = new RouteStop("Calle Pino 42", "Surco", 3, "16:45"); t10s3.MarkAsReached();
    t10.AddStop(t10s1); t10.AddStop(t10s2); t10.AddStop(t10s3);
    trips.Add(t10);

    // ─────────────────────────────────────────────
    // TRIP 11 — Cancelled · Miraflores Morning
    // ─────────────────────────────────────────────
    var t11 = new Trip(
        "TRP-1011", "Miraflores Morning", "KW-204", "Carlos Ruiz",
        "San Isidro International", "Miraflores", TripShift.Morning,
        "07:00", "08:15", 20);
    t11.Cancel();
    t11.AddStop(new RouteStop("Parque Kennedy", "Miraflores", 1, "07:00"));
    t11.AddStop(new RouteStop("San Isidro International", "Miraflores", 2, "08:15"));
    t11.AddIncidentLog(new TripIncidentLog("Trip cancelled due to driver unavailability."));
    trips.Add(t11);

    // ─────────────────────────────────────────────
    // TRIP 12 — InProgress · San Borja Morning · 1/3
    // ─────────────────────────────────────────────
    var t12 = new Trip(
        "TRP-1012", "San Borja Morning", "KW-305", "Ana Torres",
        "Lima Norte School", "San Borja", TripShift.Morning,
        "06:55", "07:50", 18);
    t12.Start();
    t12.UpdateStudentsCount(9);
    var t12s1 = new RouteStop("San Borja Sur", "San Borja", 1, "06:55"); t12s1.MarkAsReached();
    t12.AddStop(t12s1);
    t12.AddStop(new RouteStop("Av. Aviación", "San Borja", 2, "07:20"));
    t12.AddStop(new RouteStop("Lima Norte School", "San Borja", 3, "07:50"));
    trips.Add(t12);

    db.Trips.AddRange(trips);
    await db.SaveChangesAsync();
}
    
    private static async Task SeedAssignmentsAsync(AppDbContext db)
{
    if (await db.Assignments.AnyAsync()) return; // Idempotente

    // 1. Asignación Validada (Lista para operar)
    var a1 = new Assignment(
        studentCode: "STU-001",
        studentName: "Lucía Vargas",
        grade: "4th Grade",
        guardianName: "Rosa Vargas",
        routeCode: "TRP-1001",
        routeName: "San Isidro Morning Route",
        vehiclePlate: "KW-118",
        driverName: "Elena Castillo",
        shift: AssignmentShift.Morning,
        pickupPoint: "Calle Pino 42, San Isidro",
        pickupWindow: "06:45 - 06:55",
        capacityUsage: 65,
        notes: "Student has all authorizations in order.",
        validationScore: 98,
        validation: AssignmentValidation.Ready,
        status: AssignmentStatus.Validated
    );
    a1.ValidateAssignment(); // Refuerza el estado Validated

    // 2. Asignación Pendiente (Falta validación)
    var a2 = new Assignment(
        studentCode: "STU-002",
        studentName: "Mateo Flores",
        grade: "5th Grade",
        guardianName: "Carlos Flores",
        routeCode: "TRP-1002",
        routeName: "Miraflores School Route",
        vehiclePlate: "KW-204",
        driverName: "Carlos Ruiz",
        shift: AssignmentShift.Morning,
        pickupPoint: "Av. Larco 123, Miraflores",
        pickupWindow: "07:00 - 07:10",
        capacityUsage: 90,
        notes: "Pending parent authorization signature.",
        validationScore: 70,
        validation: AssignmentValidation.Ready,
        status: AssignmentStatus.Pending
    );

    // 3. Asignación en Conflicto (Choque de horario)
    var a3 = new Assignment(
        studentCode: "STU-003",
        studentName: "Sofía Rojas",
        grade: "3rd Grade",
        guardianName: "María Rojas",
        routeCode: "TRP-1003",
        routeName: "Surco Afternoon Route",
        vehiclePlate: "KW-305",
        driverName: "Ana Torres",
        shift: AssignmentShift.Afternoon,
        pickupPoint: "Av. Benavides 456, Surco",
        pickupWindow: "15:30 - 15:40",
        capacityUsage: 80,
        notes: "",
        validationScore: 60,
        validation: AssignmentValidation.ScheduleConflict,
        status: AssignmentStatus.Conflict
    );
    a3.MarkAsConflict("Schedule overlaps with the student's extracurricular activity.");

    // 4. Asignación Inactiva (Retirada temporal)
    var a4 = new Assignment(
        studentCode: "STU-004",
        studentName: "Diego Mendoza",
        grade: "2nd Grade",
        guardianName: "Laura Mendoza",
        routeCode: "TRP-1004",
        routeName: "La Molina Morning Route",
        vehiclePlate: "KW-401",
        driverName: "Luis Paredes",
        shift: AssignmentShift.Morning,
        pickupPoint: "La Molina Park",
        pickupWindow: "06:30 - 06:40",
        capacityUsage: 0,
        notes: "Student is on vacation for two weeks.",
        validationScore: 90,
        validation: AssignmentValidation.Inactive,
        status: AssignmentStatus.Inactive
    );
    a4.Deactivate();

    // 5. Una asignación más validada para que las métricas se vean mejor
    var a5 = new Assignment(
        studentCode: "STU-005",
        studentName: "Camila Torres",
        grade: "6th Grade",
        guardianName: "Jorge Torres",
        routeCode: "TRP-1006",
        routeName: "Surco Morning Express",
        vehiclePlate: "KW-401",
        driverName: "Luis Paredes",
        shift: AssignmentShift.Morning,
        pickupPoint: "Av. Arequipa 789, Surco",
        pickupWindow: "06:50 - 07:00",
        capacityUsage: 75,
        notes: "All documents verified.",
        validationScore: 100,
        validation: AssignmentValidation.Ready,
        status: AssignmentStatus.Validated
    );
    a5.ValidateAssignment();

    db.Assignments.AddRange(a1, a2, a3, a4, a5);
    await db.SaveChangesAsync();
}

private static async Task SeedAnalyticsAsync(AppDbContext db)
{
    if (await db.Reports.AnyAsync()) return; // Idempotente

    // 1. Reporte de Puntualidad
    var punctualityReport = new Report(ReportType.Punctuality, "Current Week");
    punctualityReport.Generate();
    punctualityReport.AddMetric(new Metric("On-Time Arrivals", 91.5m, "%"));
    punctualityReport.AddMetric(new Metric("Average Delay", 7.2m, "min"));
    punctualityReport.AddKpi(new KPI("KPI-P01", "Maintain On-Time Rate > 90%", 90m, 91.5m));
    punctualityReport.AddKpi(new KPI("KPI-P02", "Average Delay < 10 min", 10m, 7.2m));

    // 2. Reporte de Asistencia
    var attendanceReport = new Report(ReportType.Attendance, "Current Month");
    attendanceReport.Generate();
    attendanceReport.AddMetric(new Metric("Students Transported", 2450m, "students"));
    attendanceReport.AddMetric(new Metric("Attendance Rate", 96.8m, "%"));
    attendanceReport.AddKpi(new KPI("KPI-A01", "Attendance > 95%", 95m, 96.8m));

    // 3. Reporte de Rendimiento
    var performanceReport = new Report(ReportType.Performance, "Current Operational Day");
    performanceReport.Generate();
    performanceReport.AddMetric(new Metric("Completed Trips", 184m, "trips"));
    performanceReport.AddMetric(new Metric("Fleet Usage", 88m, "%"));
    performanceReport.AddKpi(new KPI("KPI-F01", "Fleet Usage > 85%", 85m, 88m));

    // 4. Reporte de Incidentes
    var incidentReport = new Report(ReportType.Incidents, "Current Month");
    incidentReport.Generate();
    incidentReport.AddMetric(new Metric("Total Incidents", 5m, "incidents"));
    incidentReport.AddMetric(new Metric("Incident Rate", 1.8m, "%"));
    incidentReport.AddKpi(new KPI("KPI-I01", "Incident Rate < 2%", 2m, 1.8m));

    // 5. Reporte de Viajes
    var journeyReport = new Report(ReportType.Journey, "Current Week");
    journeyReport.Generate();
    journeyReport.AddMetric(new Metric("Total Journeys", 120m, "journeys"));
    journeyReport.AddMetric(new Metric("Average Journey Time", 45m, "min"));

    db.Reports.AddRange(
        punctualityReport, 
        attendanceReport, 
        performanceReport, 
        incidentReport, 
        journeyReport);

    await db.SaveChangesAsync();
}

private static async Task SeedAttendanceAsync(AppDbContext db)
{
    if (await db.Attendances.AnyAsync()) return;

    var records = new List<AttendanceEntity>
    {
        new(1, 1, "ST-001", "María Vega", "4th Grade", "María López",
            "Miraflores School Route", "KW-204", "Carlos Pérez",
            "Calle Pino 42", "Colegio San Agustín", "07:15"),
            
        new(2, 1, "ST-002", "Diego Ruiz", "5th Grade", "Juan Ruiz",
            "San Isidro Morning Route", "KW-118", "María Gómez",
            "Av. Robles 115", "Colegio Reina de los Ángeles", "07:25"),
            
        new(3, 2, "ST-003", "Valeria Cruz", "1st Secondary", "Elena Cruz",
            "Surco Pickup Route", "KW-076", "Luis Torres",
            "Javier Prado checkpoint", "Colegio Markham", "07:40"),
            
        new(4, 2, "ST-004", "Mateo Lara", "2nd Grade", "Rosa Lara",
            "Miraflores School Route", "KW-204", "Carlos Pérez",
            "Plaza Norte", "Colegio San Agustín", "07:20"),
            
        new(5, 3, "ST-005", "Ana Méndez", "4th Grade", "Carlos Méndez",
            "San Isidro Morning Route", "KW-118", "María Gómez",
            "Col. Las Flores", "Colegio Reina de los Ángeles", "07:25"),
    };

    records[0].MarkDropOff(); 
    records[1].MarkDropOff();
    records[2].MarkBoarding("Javier Prado check.");
    records[4].MarkAbsent("Guardian notified about absence.", false);

    db.Attendances.AddRange(records);
    await db.SaveChangesAsync();
}

private static async Task SeedRoutesAsync(AppDbContext db)
{
    if (await db.SchoolRoutes.AnyAsync()) return; // Idempotente

    // ─────────────────────────────────────────────
    // RUTA 1 — Miraflores School Route
    // ─────────────────────────────────────────────
    var route1 = new SchoolRoute(
        "RT-001", "Miraflores School Route", "Miraflores", "Lima Norte School",
        "Morning service", "06:45", "07:45", "Carlos Pérez", "KW-204", 16, 18,
        12, 96, 94, "58 min", RouteStatus.Active, "2026-07-06T06:45:00", "2026-07-04", false, "#1b83c9"
    );
    route1.Coordinates.AddRange(new List<RouteCoordinate>
    {
        new() { Lat = -12.1195, Lng = -77.0308 },
        new() { Lat = -12.1178, Lng = -77.0288 },
        new() { Lat = -12.1156, Lng = -77.0265 },
        new() { Lat = -12.1130, Lng = -77.0240 },
        new() { Lat = -12.1105, Lng = -77.0215 },
        new() { Lat = -12.1080, Lng = -77.0190 },
        new() { Lat = -12.1055, Lng = -77.0165 }
    });
    route1.Checkpoints.AddRange(new List<RouteCheckpoint>
    {
        new() { Name = "Calle Pino 42", Lat = -12.1195, Lng = -77.0308, Type = "pickup" },
        new() { Name = "Av. Pardo", Lat = -12.1156, Lng = -77.0265, Type = "checkpoint" },
        new() { Name = "Óvalo Gutierrez", Lat = -12.1105, Lng = -77.0215, Type = "checkpoint" },
        new() { Name = "Lima Norte School", Lat = -12.1055, Lng = -77.0165, Type = "school" }
    });
    route1.SchoolCoordinates.Lat = -12.1055;
    route1.SchoolCoordinates.Lng = -77.0165;

    // ─────────────────────────────────────────────
    // RUTA 2 — San Isidro Morning Route
    // ─────────────────────────────────────────────
    var route2 = new SchoolRoute(
        "RT-002", "San Isidro Morning Route", "San Isidro", "Santa María School",
        "Morning service", "06:50", "07:55", "María Gómez", "KW-118", 13, 15,
        10, 91, 88, "64 min", RouteStatus.Scheduled, "2026-07-06T06:50:00", "2026-07-03", false, "#7c3aed"
    );
    route2.Coordinates.AddRange(new List<RouteCoordinate>
    {
        new() { Lat = -12.0975, Lng = -77.0365 },
        new() { Lat = -12.0940, Lng = -77.0335 },
        new() { Lat = -12.0905, Lng = -77.0305 },
        new() { Lat = -12.0870, Lng = -77.0275 },
        new() { Lat = -12.0835, Lng = -77.0245 },
        new() { Lat = -12.0800, Lng = -77.0215 }
    });
    route2.Checkpoints.AddRange(new List<RouteCheckpoint>
    {
        new() { Name = "Av. Robles 115", Lat = -12.0975, Lng = -77.0365, Type = "pickup" },
        new() { Name = "Javier Prado", Lat = -12.0905, Lng = -77.0305, Type = "checkpoint" },
        new() { Name = "Av. Salaverry", Lat = -12.0870, Lng = -77.0275, Type = "checkpoint" },
        new() { Name = "Santa María School", Lat = -12.0800, Lng = -77.0215, Type = "school" }
    });
    route2.SchoolCoordinates.Lat = -12.0800;
    route2.SchoolCoordinates.Lng = -77.0215;

    // ─────────────────────────────────────────────
    // RUTA 3 — Surco Pickup Route
    // ─────────────────────────────────────────────
    var route3 = new SchoolRoute(
        "RT-003", "Surco Pickup Route", "Santiago de Surco", "Cambridge School",
        "Morning service", "06:35", "07:50", "Luis Torres", "KW-076", 20, 22,
        15, 84, 76, "75 min", RouteStatus.Review, "2026-07-06T06:35:00", "2026-06-28", true, "#f59e0b"
    );
    route3.Coordinates.AddRange(new List<RouteCoordinate>
    {
        new() { Lat = -12.1461, Lng = -76.9961 },
        new() { Lat = -12.1420, Lng = -77.0010 },
        new() { Lat = -12.1378, Lng = -77.0060 },
        new() { Lat = -12.1336, Lng = -77.0110 },
        new() { Lat = -12.1294, Lng = -77.0160 },
        new() { Lat = -12.1252, Lng = -77.0210 },
        new() { Lat = -12.1210, Lng = -77.0260 }
    });
    route3.Checkpoints.AddRange(new List<RouteCheckpoint>
    {
        new() { Name = "Caminos del Inca", Lat = -12.1461, Lng = -76.9961, Type = "pickup" },
        new() { Name = "Benavides", Lat = -12.1378, Lng = -77.0060, Type = "checkpoint" },
        new() { Name = "Cambridge School", Lat = -12.1210, Lng = -77.0260, Type = "school" }
    });
    route3.SchoolCoordinates.Lat = -12.1210;
    route3.SchoolCoordinates.Lng = -77.0260;

    // ─────────────────────────────────────────────
    // RUTA 4 — La Molina Afternoon Route
    // ─────────────────────────────────────────────
    var route4 = new SchoolRoute(
        "RT-004", "La Molina Afternoon Route", "La Molina", "Newton College",
        "Afternoon return", "15:10", "16:15", "Andrea Rojas", "KW-311", 11, 17,
        9, 94, 91, "62 min", RouteStatus.Active, "2026-07-05T15:10:00", "2026-07-02", false, "#10b981"
    );
    route4.Coordinates.AddRange(new List<RouteCoordinate>
    {
        new() { Lat = -12.0792, Lng = -76.9451 },
        new() { Lat = -12.0760, Lng = -76.9520 },
        new() { Lat = -12.0728, Lng = -76.9590 },
        new() { Lat = -12.0696, Lng = -76.9660 },
        new() { Lat = -12.0664, Lng = -76.9730 }
    });
    route4.Checkpoints.AddRange(new List<RouteCheckpoint>
    {
        new() { Name = "Av. La Molina", Lat = -12.0792, Lng = -76.9451, Type = "pickup" },
        new() { Name = "Molicentro", Lat = -12.0728, Lng = -76.9590, Type = "checkpoint" },
        new() { Name = "Newton College", Lat = -12.0664, Lng = -76.9730, Type = "school" }
    });
    route4.SchoolCoordinates.Lat = -12.0664;
    route4.SchoolCoordinates.Lng = -76.9730;

    db.SchoolRoutes.AddRange(route1, route2, route3, route4);

    // ─────────────────────────────────────────────
    // RESEÑAS (Reviews)
    // ─────────────────────────────────────────────
    db.RouteReviews.AddRange(
        new RouteReview
        {
            RouteCode = "RT-003", RouteName = "Surco Pickup Route",
            Title = "Route optimization required",
            Description = "The route has exceeded the expected duration during the last three services.",
            DueDate = "2026-07-08", Priority = "high"
        },
        new RouteReview
        {
            RouteCode = "RT-002", RouteName = "San Isidro Morning Route",
            Title = "Stop sequence review",
            Description = "Two stops can be reordered to reduce waiting time and fuel consumption.",
            DueDate = "2026-07-12", Priority = "medium"
        }
    );

    // ─────────────────────────────────────────────
    // ACTIVIDADES (Activities)
    // ─────────────────────────────────────────────
    db.RouteActivities.AddRange(
        new RouteActivity
        {
            Time = "6:45 AM", Title = "Route dispatch confirmed",
            Description = "RT-001 started with 16 assigned students and vehicle KW-204.",
            RouteName = "Miraflores School Route", Status = "completed"
        },
        new RouteActivity
        {
            Time = "7:12 AM", Title = "Coverage checkpoint updated",
            Description = "RT-002 confirmed the second checkpoint near Javier Prado.",
            RouteName = "San Isidro Morning Route", Status = "active"
        },
        new RouteActivity
        {
            Time = "8:05 AM", Title = "Optimization suggestion generated",
            Description = "RT-003 requires review due to accumulated delays and additional stops.",
            RouteName = "Surco Pickup Route", Status = "pending"
        }
    );

    await db.SaveChangesAsync();
}

private static async Task SeedIncidentsAsync(AppDbContext db)
{
    if (await db.Incidents.AnyAsync()) return;

    var inc1 = new Incident(
        "INC-001", "Minor incident follow-up", 
        "KW-204 reported a minor student boarding issue that requires company admin review.",
        IncidentType.Behavior, IncidentSeverity.Critical, IncidentStatus.Escalated,
        "Miraflores School Route", "KW-204", "Carlos Pérez", "Lima Norte School", 
        "Miraflores", "Carlos Pérez", 18, 2, "Maria Vega"
    );

    var inc2 = new Incident(
        "INC-002", "Route delay escalation", 
        "KW-118 exceeded the accepted delay threshold during the morning route.",
        IncidentType.Delay, IncidentSeverity.High, IncidentStatus.InReview,
        "San Isidro Morning Route", "KW-118", "María Gómez", "Santa Maria School", 
        "San Isidro", "System monitor", 12, 1
    );

    db.Incidents.AddRange(inc1, inc2);

    db.IncidentReviews.AddRange(
        new IncidentReview { Title = "Critical incident escalation", Description = "INC-001 requires company administrator follow-up before closing the operational day.", Severity = "critical", IncidentCode = "INC-001", DueDate = "2026-07-08" },
        new IncidentReview { Title = "Delay report validation", Description = "INC-002 must be validated against tracking and attendance records.", Severity = "high", IncidentCode = "INC-002", DueDate = "2026-07-08" }
    );

    db.IncidentActivities.AddRange(
        new IncidentActivity { Time = "8:10 AM", Title = "Incident escalation requested", Description = "INC-001 was escalated to company administration.", Status = "active" },
        new IncidentActivity { Time = "7:45 AM", Title = "Delay evidence attached", Description = "Tracking evidence was linked to INC-002.", Status = "completed" }
    );

    await db.SaveChangesAsync();
}
    
}