using Hospital_Management.Domain.Entities;

namespace Hospital_Management.Infrastructure.Repositories;

public interface IDepartmentRepository : IRepository<Department>
{
    Task<Department> GetByNameAsync(string name);
    Task<Department> GetByIdWithDoctorsAsync(Guid id);
}
