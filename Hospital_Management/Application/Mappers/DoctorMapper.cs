using Hospital_Management.Application.DTOs;
using Hospital_Management.Domain.Entities;

namespace Hospital_Management.Application.Mappers;

public static class DoctorMapper
{
    public static Doctor ToEntity(CreateDoctorRequestDto dto, Guid userId)
    {
        return new Doctor
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Specialization = dto.Specialization,
            DepartmentId = dto.DepartmentId,
            UserId = userId
        };
    }

    public static void UpdateEntity(Doctor doctor, UpdateDoctorRequestDto dto)
    {
        doctor.Name = dto.Name;
        doctor.Specialization = dto.Specialization;
        doctor.DepartmentId = dto.DepartmentId;
    }

    public static DoctorResponseDto ToResponseDto(Doctor doctor)
    {
        string departmentName = string.Empty;
        
        if (doctor.Department != null)
        {
            departmentName = doctor.Department.Name;
        }
        
        return new DoctorResponseDto
        {
            Id = doctor.Id,
            Name = doctor.Name,
            Specialization = doctor.Specialization,
            DepartmentId = doctor.DepartmentId,
            DepartmentName = departmentName,
            CreatedAt = doctor.CreatedAt
        };
    }

    public static List<DoctorResponseDto> ToResponseDtoList(IEnumerable<Doctor> doctors)
    {
        var result = new List<DoctorResponseDto>();
        
        foreach (var doctor in doctors)
        {
            result.Add(ToResponseDto(doctor));
        }
        
        return result;
    }
}
