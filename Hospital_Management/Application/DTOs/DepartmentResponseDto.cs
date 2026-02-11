namespace Hospital_Management.Application.DTOs;

public class DepartmentResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DoctorCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
