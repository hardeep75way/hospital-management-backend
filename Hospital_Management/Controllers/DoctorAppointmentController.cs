using Hospital_Management.Application.Interfaces;
using Hospital_Management.Infrastructure.Repositories;
using Hospital_Management.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management.Controllers;

[ApiController]
[Route("api/doctor/appointments")]
[Authorize(Roles = "Doctor")]
public class DoctorAppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly IDoctorRepository _doctorRepository;

    public DoctorAppointmentController(IAppointmentService appointmentService, IDoctorRepository doctorRepository)
    {
        _appointmentService = appointmentService;
        _doctorRepository = doctorRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyAppointments([FromQuery] DateTime? date, [FromQuery] AppointmentStatus? status)
    {
        var doctorIdClaim = User.FindFirst("UserId");
        if (doctorIdClaim == null)
        {
            return Unauthorized("Doctor ID not found in token");
        }

        if (!Guid.TryParse(doctorIdClaim.Value, out var userId))
        {
            return BadRequest("Invalid doctor ID");
        }

        Guid doctorId;
        try
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId);
            doctorId = doctor.Id;
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Doctor with UserId {userId} not found");
        }

        if (date.HasValue)
        {
            var appointmentsByDate = await _appointmentService.GetDoctorAppointmentsByDateAsync(doctorId, date.Value);
            if (appointmentsByDate.Count == 0 && doctorId != userId)
            {
                var legacyByDate = await _appointmentService.GetDoctorAppointmentsByDateAsync(userId, date.Value);
                return Ok(legacyByDate);
            }
            return Ok(appointmentsByDate);
        }

        if (status.HasValue)
        {
            var appointmentsByStatus = await _appointmentService.GetDoctorAppointmentsByStatusAsync(doctorId, status.Value);
            if (appointmentsByStatus.Count == 0 && doctorId != userId)
            {
                var legacyByStatus = await _appointmentService.GetDoctorAppointmentsByStatusAsync(userId, status.Value);
                return Ok(legacyByStatus);
            }
            return Ok(appointmentsByStatus);
        }

        var appointments = await _appointmentService.GetDoctorAppointmentsAsync(doctorId);
        if (appointments.Count == 0 && doctorId != userId)
        {
            var legacyAppointments = await _appointmentService.GetDoctorAppointmentsAsync(userId);
            return Ok(legacyAppointments);
        }

        return Ok(appointments);
    }
}
