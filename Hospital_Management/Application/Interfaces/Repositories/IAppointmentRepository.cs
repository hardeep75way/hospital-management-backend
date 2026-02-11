using Hospital_Management.Domain.Entities;
using Hospital_Management.Domain.Enums;

namespace Hospital_Management.Infrastructure.Repositories;

public interface IAppointmentRepository : IRepository<Appointment>
{
    Task<IEnumerable<Appointment>> GetByDoctorAsync(Guid doctorId);
    Task<IEnumerable<Appointment>> GetByPatientAsync(Guid patientId);
    Task<IEnumerable<Appointment>> GetByDoctorAndDateAsync(Guid doctorId, DateTime date);
    Task<bool> HasConflictAsync(Guid doctorId, DateTime appointmentDateTime);
    Task<IEnumerable<Appointment>> GetByDoctorAndStatusAsync(Guid doctorId, AppointmentStatus status);
    Task<Appointment> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Appointment>> GetAllWithDetailsAsync();
}
