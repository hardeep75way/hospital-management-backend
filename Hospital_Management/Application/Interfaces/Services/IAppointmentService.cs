using Hospital_Management.Application.DTOs;
using Hospital_Management.Domain.Enums;

namespace Hospital_Management.Application.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentResponseDto> BookAppointmentAsync(CreateAppointmentRequestDto request);
    Task<List<AppointmentResponseDto>> GetPatientAppointmentsAsync(Guid patientId);
    Task<List<AppointmentResponseDto>> GetDoctorAppointmentsAsync(Guid doctorId);
    Task<List<AppointmentResponseDto>> GetDoctorAppointmentsByDateAsync(Guid doctorId, DateTime date);
    Task<List<AppointmentResponseDto>> GetDoctorAppointmentsByStatusAsync(Guid doctorId, AppointmentStatus status);
    Task<AppointmentResponseDto> UpdateAppointmentStatusAsync(Guid appointmentId, Guid doctorId, AppointmentStatus status);
}
