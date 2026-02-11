namespace Hospital_Management.Application.DTOs;

public class CreateDoctorRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
}
