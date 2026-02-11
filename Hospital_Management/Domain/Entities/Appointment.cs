using Hospital_Management.Domain.Enums;

namespace Hospital_Management.Domain.Entities;

public class Appointment : BaseEntity
{
    public Guid DoctorId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DepartmentId { get; set; }
    public DateTime AppointmentDateTime { get; set; }
    public AppointmentStatus Status { get; set; }
    
    public Doctor? Doctor { get; set; }
    public Patient? Patient { get; set; }
    public Department? Department { get; set; }
}
