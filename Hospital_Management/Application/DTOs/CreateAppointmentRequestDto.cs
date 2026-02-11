namespace Hospital_Management.Application.DTOs;

public class CreateAppointmentRequestDto
{
    public Guid DoctorId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DepartmentId { get; set; }
    public DateTime AppointmentDateTime { get; set; }
}
