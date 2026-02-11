using Hospital_Management.Domain.Entities;
using Hospital_Management.Domain.Enums;
using Hospital_Management.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Infrastructure.Repositories;

public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(HospitalDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Appointment>> GetByDoctorAsync(Guid doctorId)
    {
        return await _dbSet
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Include(a => a.Department)
            .Where(a => a.DoctorId == doctorId)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByPatientAsync(Guid patientId)
    {
        return await _dbSet
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Include(a => a.Department)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByDoctorAndDateAsync(Guid doctorId, DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);

        return await _dbSet
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Include(a => a.Department)
            .Where(a => a.DoctorId == doctorId && a.AppointmentDateTime >= startOfDay && a.AppointmentDateTime < endOfDay)
            .OrderBy(a => a.AppointmentDateTime)
            .ToListAsync();
    }

    public async Task<bool> HasConflictAsync(Guid doctorId, DateTime appointmentDateTime)
    {
        return await _dbSet
            .Where(a => a.DoctorId == doctorId && 
                   a.AppointmentDateTime == appointmentDateTime && 
                   a.Status != AppointmentStatus.Cancelled)
            .AnyAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByDoctorAndStatusAsync(Guid doctorId, AppointmentStatus status)
    {
        return await _dbSet
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Include(a => a.Department)
            .Where(a => a.DoctorId == doctorId && a.Status == status)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();
    }

    public async Task<Appointment> GetByIdWithDetailsAsync(Guid id)
    {
        var appointment = await _dbSet
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Include(a => a.Department)
            .FirstOrDefaultAsync(a => a.Id == id);
        
        if (appointment == null)
        {
            throw new KeyNotFoundException($"Appointment with ID {id} not found");
        }
        
        return appointment;
    }

    public async Task<IEnumerable<Appointment>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .Include(a => a.Department)
            .ToListAsync();
    }
}
