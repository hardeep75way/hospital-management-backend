using Hospital_Management.Domain.Entities;
using Hospital_Management.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();

        var hasDepartments = await context.Departments.AnyAsync();
        var hasDoctors = await context.Doctors.AnyAsync();
        var hasPatients = await context.Patients.AnyAsync();
        var hasAppointments = await context.Appointments.AnyAsync();

        var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == "admin@hospital.local");
        if (adminUser == null)
        {
            adminUser = new User
            {
                Id = Guid.NewGuid(),
                Name = "System Admin",
                Email = "admin@hospital.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin
            };

            await context.Users.AddAsync(adminUser);
        }

        var patientUser = await context.Users.FirstOrDefaultAsync(u => u.Email == "jane.patient@hospital.local");
        if (patientUser == null)
        {
            patientUser = new User
            {
                Id = Guid.NewGuid(),
                Name = "Jane Patient",
                Email = "jane.patient@hospital.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Patient123!"),
                Role = UserRole.Patient
            };

            await context.Users.AddAsync(patientUser);
        }

        var doctorUserA = await context.Users.FirstOrDefaultAsync(u => u.Email == "marcus.hale@hospital.local");
        if (doctorUserA == null)
        {
            doctorUserA = new User
            {
                Id = Guid.NewGuid(),
                Name = "Dr. Marcus Hale",
                Email = "marcus.hale@hospital.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor123!"),
                Role = UserRole.Doctor
            };

            await context.Users.AddAsync(doctorUserA);
        }

        var doctorUserB = await context.Users.FirstOrDefaultAsync(u => u.Email == "priya.rao@hospital.local");
        if (doctorUserB == null)
        {
            doctorUserB = new User
            {
                Id = Guid.NewGuid(),
                Name = "Dr. Priya Rao",
                Email = "priya.rao@hospital.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor123!"),
                Role = UserRole.Doctor
            };

            await context.Users.AddAsync(doctorUserB);
        }

        var cardiology = await context.Departments.FirstOrDefaultAsync(d => d.Name == "Cardiology");
        var pediatrics = await context.Departments.FirstOrDefaultAsync(d => d.Name == "Pediatrics");
        var orthopedics = await context.Departments.FirstOrDefaultAsync(d => d.Name == "Orthopedics");

        if (!hasDepartments)
        {
            cardiology ??= new Department
            {
                Id = Guid.NewGuid(),
                Name = "Cardiology",
                Description = "Heart and vascular care"
            };
            pediatrics ??= new Department
            {
                Id = Guid.NewGuid(),
                Name = "Pediatrics",
                Description = "Child health services"
            };
            orthopedics ??= new Department
            {
                Id = Guid.NewGuid(),
                Name = "Orthopedics",
                Description = "Bone and joint care"
            };

            await context.Departments.AddRangeAsync(cardiology, pediatrics, orthopedics);
        }

        Doctor? doctorA = null;
        Doctor? doctorB = null;
        if (!hasDoctors && cardiology != null && pediatrics != null && doctorUserA != null && doctorUserB != null)
        {
            doctorA = new Doctor
            {
                Id = Guid.NewGuid(),
                Name = "Dr. Marcus Hale",
                Specialization = "Cardiology",
                DepartmentId = cardiology.Id,
                UserId = doctorUserA.Id
            };
            doctorB = new Doctor
            {
                Id = Guid.NewGuid(),
                Name = "Dr. Priya Rao",
                Specialization = "Pediatrics",
                DepartmentId = pediatrics.Id,
                UserId = doctorUserB.Id
            };

            await context.Doctors.AddRangeAsync(doctorA, doctorB);
        }

        Patient? patient = null;
        if (!hasPatients && patientUser != null)
        {
            patient = new Patient
            {
                Id = Guid.NewGuid(),
                Name = "Jane Patient",
                Email = "jane.patient@hospital.local",
                UserId = patientUser.Id
            };

            await context.Patients.AddAsync(patient);
        }

        if (!hasAppointments && doctorA != null && patient != null && cardiology != null)
        {
            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                DoctorId = doctorA.Id,
                PatientId = patient.Id,
                DepartmentId = cardiology.Id,
                AppointmentDateTime = DateTime.UtcNow.AddDays(2),
                Status = AppointmentStatus.Scheduled
            };

            await context.Appointments.AddAsync(appointment);
        }

        await context.SaveChangesAsync();
    }
}
