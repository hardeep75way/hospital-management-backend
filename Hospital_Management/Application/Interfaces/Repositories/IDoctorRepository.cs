using Hospital_Management.Domain.Entities;

namespace Hospital_Management.Infrastructure.Repositories;

public interface IDoctorRepository : IRepository<Doctor>
{
    Task<IEnumerable<Doctor>> GetBySpecializationAsync(string specialization);
    Task<IEnumerable<Doctor>> GetByDepartmentAsync(Guid departmentId);
    Task<Doctor> GetByIdWithDepartmentAsync(Guid id);
    Task<IEnumerable<Doctor>> GetAllWithDepartmentAsync();
    Task<Doctor> GetByUserIdAsync(Guid userId);
}
