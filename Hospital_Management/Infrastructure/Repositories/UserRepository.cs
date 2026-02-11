using Hospital_Management.Domain.Entities;
using Hospital_Management.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(HospitalDbContext context) : base(context)
    {
    }

    public async Task<User> GetByEmailAsync(string email)
    {
        var user = await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with email '{email}' not found");
        }
        return user;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbSet.AnyAsync(u => u.Email == email);
    }
}
