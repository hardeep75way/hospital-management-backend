using Hospital_Management.Domain.Entities;
using Hospital_Management.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Infrastructure.Repositories;

public class DepartmentRepository : Repository<Department>, IDepartmentRepository
{
    public DepartmentRepository(HospitalDbContext context) : base(context)
    {
    }

    public async Task<Department> GetByNameAsync(string name)
    {
        var department = await _dbSet.FirstOrDefaultAsync(d => d.Name == name);
        if (department == null)
        {
            throw new KeyNotFoundException($"Department with name '{name}' not found");
        }
        return department;
    }

    public async Task<Department> GetByIdWithDoctorsAsync(Guid id)
    {
        var department = await _dbSet
            .Include(d => d.Doctors)
            .FirstOrDefaultAsync(d => d.Id == id);
        
        if (department == null)
        {
            throw new KeyNotFoundException($"Department with ID {id} not found");
        }
        
        return department;
    }
}
