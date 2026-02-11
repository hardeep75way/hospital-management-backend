using Hospital_Management.Domain.Entities;

namespace Hospital_Management.Infrastructure.Repositories;

public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient> GetByEmailAsync(string email);
    Task<Patient> GetByUserIdAsync(Guid userId);
}
