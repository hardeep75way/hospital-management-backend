using Hospital_Management.Domain.Enums;

namespace Hospital_Management.Application.DTOs;

public class UpdateAppointmentStatusRequestDto
{
    public AppointmentStatus Status { get; set; }
}
