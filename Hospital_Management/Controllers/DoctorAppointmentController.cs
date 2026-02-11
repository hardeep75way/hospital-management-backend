using Hospital_Management.Application.Interfaces;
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

    public DoctorAppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyAppointments([FromQuery] DateTime? date, [FromQuery] AppointmentStatus? status)
    {
        var doctorIdClaim = User.FindFirst("UserId");
        if (doctorIdClaim == null)
        {
            return Unauthorized("Doctor ID not found in token");
        }

        Guid doctorId;
        bool parsed = Guid.TryParse(doctorIdClaim.Value, out doctorId);
        if (!parsed)
        {
            return BadRequest("Invalid doctor ID");
        }

        if (date.HasValue)
        {
            var appointmentsByDate = await _appointmentService.GetDoctorAppointmentsByDateAsync(doctorId, date.Value);
            return Ok(appointmentsByDate);
        }

        if (status.HasValue)
        {
            var appointmentsByStatus = await _appointmentService.GetDoctorAppointmentsByStatusAsync(doctorId, status.Value);
            return Ok(appointmentsByStatus);
        }

        var appointments = await _appointmentService.GetDoctorAppointmentsAsync(doctorId);
        return Ok(appointments);
    }
}
