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

        var hasUsers = await context.Users.AnyAsync();
        var hasDepartments = await context.Departments.AnyAsync();
        var hasDoctors = await context.Doctors.AnyAsync();
        var hasPatients = await context.Patients.AnyAsync();
        var hasAppointments = await context.Appointments.AnyAsync();

        User? adminUser = null;
        User? patientUser = null;
        Department? cardiology = null;
        Department? pediatrics = null;
        Department? orthopedics = null;
        Doctor? doctorA = null;
        Doctor? doctorB = null;
        Patient? patient = null;

        if (!hasUsers)
        {
            adminUser = new User
            {
                Id = Guid.NewGuid(),
                Name = "System Admin",
                Email = "admin@hospital.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin
            };

            patientUser = new User
            {
                Id = Guid.NewGuid(),
                Name = "Jane Patient",
                Email = "jane.patient@hospital.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Patient123!"),
                Role = UserRole.Patient
            };

            await context.Users.AddRangeAsync(adminUser, patientUser);
        }

        if (!hasDepartments)
        {
            cardiology = new Department
            {
                Id = Guid.NewGuid(),
                Name = "Cardiology",
                Description = "Heart and vascular care"
            };
            pediatrics = new Department
            {
                Id = Guid.NewGuid(),
                Name = "Pediatrics",
                Description = "Child health services"
            };
            orthopedics = new Department
            {
                Id = Guid.NewGuid(),
                Name = "Orthopedics",
                Description = "Bone and joint care"
            };

            await context.Departments.AddRangeAsync(cardiology, pediatrics, orthopedics);
        }

        if (!hasDoctors && cardiology != null && pediatrics != null)
        {
            doctorA = new Doctor
            {
                Id = Guid.NewGuid(),
                Name = "Dr. Marcus Hale",
                Specialization = "Cardiology",
                DepartmentId = cardiology.Id
            };
            doctorB = new Doctor
            {
                Id = Guid.NewGuid(),
                Name = "Dr. Priya Rao",
                Specialization = "Pediatrics",
                DepartmentId = pediatrics.Id
            };

            await context.Doctors.AddRangeAsync(doctorA, doctorB);
        }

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
