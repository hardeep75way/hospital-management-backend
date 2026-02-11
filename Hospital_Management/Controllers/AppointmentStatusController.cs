using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Hospital_Management.Domain.Enums;
using Hospital_Management.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize(Roles = "Doctor")]
public class AppointmentStatusController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly IDoctorRepository _doctorRepository;

    public AppointmentStatusController(IAppointmentService appointmentService, IDoctorRepository doctorRepository)
    {
        _appointmentService = appointmentService;
        _doctorRepository = doctorRepository;
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateAppointmentStatusRequestDto request)
    {
        if (!Enum.IsDefined(typeof(AppointmentStatus), request.Status))
        {
            return BadRequest("Invalid status");
        }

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

        var appointment = await _appointmentService.UpdateAppointmentStatusAsync(id, doctorId, request.Status);
        return Ok(appointment);
    }
}
