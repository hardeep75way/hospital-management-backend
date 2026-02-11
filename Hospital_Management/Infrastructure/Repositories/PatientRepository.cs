using Hospital_Management.Domain.Entities;
using Hospital_Management.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Infrastructure.Repositories;

public class PatientRepository : Repository<Patient>, IPatientRepository
{
    public PatientRepository(HospitalDbContext context) : base(context)
    {
    }

    public async Task<Patient> GetByEmailAsync(string email)
    {
        var patient = await _dbSet.FirstOrDefaultAsync(p => p.Email == email);
        if (patient == null)
        {
            throw new KeyNotFoundException($"Patient with email '{email}' not found");
        }
        return patient;
    }

    public async Task<Patient> GetByUserIdAsync(Guid userId)
    {
        var patient = await _dbSet
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);
        
        if (patient == null)
        {
            throw new KeyNotFoundException($"Patient with UserId {userId} not found");
        }
        
        return patient;
    }
}
