using Hospital_Management.Application.DTOs;
using Hospital_Management.Domain.Entities;
using Hospital_Management.Domain.Enums;

namespace Hospital_Management.Application.Mappers;

public static class AppointmentMapper
{
    public static Appointment ToEntity(CreateAppointmentRequestDto dto)
    {
        return new Appointment
        {
            Id = Guid.NewGuid(),
            DoctorId = dto.DoctorId,
            PatientId = dto.PatientId,
            DepartmentId = dto.DepartmentId,
            AppointmentDateTime = dto.AppointmentDateTime,
            Status = AppointmentStatus.Scheduled
        };
    }

    public static AppointmentResponseDto ToResponseDto(Appointment appointment)
    {
        string doctorName = string.Empty;
        string patientName = string.Empty;
        string departmentName = string.Empty;
        
        if (appointment.Doctor != null)
        {
            doctorName = appointment.Doctor.Name;
        }
        
        if (appointment.Patient != null)
        {
            patientName = appointment.Patient.Name;
        }
        
        if (appointment.Department != null)
        {
            departmentName = appointment.Department.Name;
        }
        
        return new AppointmentResponseDto
        {
            Id = appointment.Id,
            DoctorId = appointment.DoctorId,
            DoctorName = doctorName,
            PatientId = appointment.PatientId,
            PatientName = patientName,
            DepartmentId = appointment.DepartmentId,
            DepartmentName = departmentName,
            AppointmentDateTime = appointment.AppointmentDateTime,
            Status = appointment.Status,
            CreatedAt = appointment.CreatedAt
        };
    }

    public static List<AppointmentResponseDto> ToResponseDtoList(IEnumerable<Appointment> appointments)
    {
        var result = new List<AppointmentResponseDto>();
        
        foreach (var appointment in appointments)
        {
            result.Add(ToResponseDto(appointment));
        }
        
        return result;
    }
}
