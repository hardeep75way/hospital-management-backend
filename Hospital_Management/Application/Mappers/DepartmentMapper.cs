using Hospital_Management.Application.DTOs;
using Hospital_Management.Domain.Entities;

namespace Hospital_Management.Application.Mappers;

public static class DepartmentMapper
{
    public static Department ToEntity(CreateDepartmentRequestDto dto)
    {
        return new Department
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description
        };
    }

    public static void UpdateEntity(Department department, UpdateDepartmentRequestDto dto)
    {
        department.Name = dto.Name;
        department.Description = dto.Description;
    }

    public static DepartmentResponseDto ToResponseDto(Department department)
    {
        int doctorCount = 0;
        
        if (department.Doctors != null)
        {
            doctorCount = department.Doctors.Count;
        }
        
        return new DepartmentResponseDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            DoctorCount = doctorCount,
            CreatedAt = department.CreatedAt
        };
    }

    public static List<DepartmentResponseDto> ToResponseDtoList(IEnumerable<Department> departments)
    {
        var result = new List<DepartmentResponseDto>();
        
        foreach (var department in departments)
        {
            result.Add(ToResponseDto(department));
        }
        
        return result;
    }
}
