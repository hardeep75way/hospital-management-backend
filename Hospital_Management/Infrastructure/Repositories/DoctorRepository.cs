using Hospital_Management.Domain.Entities;
using Hospital_Management.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Infrastructure.Repositories;

public class DoctorRepository : Repository<Doctor>, IDoctorRepository
{
    public DoctorRepository(HospitalDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Doctor>> GetBySpecializationAsync(string specialization)
    {
        return await _dbSet
            .Include(d => d.Department)
            .Where(d => d.Specialization == specialization)
            .ToListAsync();
    }

    public async Task<IEnumerable<Doctor>> GetByDepartmentAsync(Guid departmentId)
    {
        return await _dbSet
            .Include(d => d.Department)
            .Where(d => d.DepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<Doctor> GetByIdWithDepartmentAsync(Guid id)
    {
        var doctor = await _dbSet
            .Include(d => d.Department)
            .FirstOrDefaultAsync(d => d.Id == id);
        
        if (doctor == null)
        {
            throw new KeyNotFoundException($"Doctor with ID {id} not found");
        }
        
        return doctor;
    }

    public async Task<IEnumerable<Doctor>> GetAllWithDepartmentAsync()
    {
        return await _dbSet
            .Include(d => d.Department)
            .ToListAsync();
    }

    public async Task<Doctor> GetByUserIdAsync(Guid userId)
    {
        var doctor = await _dbSet
            .Include(d => d.Department)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor == null)
        {
            throw new KeyNotFoundException($"Doctor with UserId {userId} not found");
        }

        return doctor;
    }
}
