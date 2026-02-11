using Hospital_Management.Domain.Enums;

namespace Hospital_Management.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
