namespace Hospital_Management.Application.DTOs;

public class UpdateDoctorRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
}
