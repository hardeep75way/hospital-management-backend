namespace Hospital_Management.Domain.Entities;

public class Doctor : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public Guid UserId { get; set; }
    
    public Department? Department { get; set; }
    public User? User { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
