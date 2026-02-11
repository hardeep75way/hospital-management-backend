using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize(Roles = "Patient")]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpPost]
    public async Task<IActionResult> BookAppointment([FromBody] CreateAppointmentRequestDto request)
    {
        var appointment = await _appointmentService.BookAppointmentAsync(request);
        return CreatedAtAction(nameof(GetMyAppointments), appointment);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyAppointments()
    {
        var patientIdClaim = User.FindFirst("UserId");
        if (patientIdClaim == null)
        {
            return Unauthorized("Patient ID not found in token");
        }

        Guid patientId;
        bool parsed = Guid.TryParse(patientIdClaim.Value, out patientId);
        if (!parsed)
        {
            return BadRequest("Invalid patient ID");
        }

        var appointments = await _appointmentService.GetPatientAppointmentsAsync(patientId);
        return Ok(appointments);
    }
}
