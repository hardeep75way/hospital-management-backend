using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Hospital_Management.Domain.Entities;
using Hospital_Management.Infrastructure.Repositories;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize(Roles = "Patient")]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly IPatientRepository _patientRepository;

    public AppointmentController(IAppointmentService appointmentService, IPatientRepository patientRepository)
    {
        _appointmentService = appointmentService;
        _patientRepository = patientRepository;
    }

    [HttpPost]
    public async Task<IActionResult> BookAppointment([FromBody] CreateAppointmentRequestDto request)
    {
        var patientIdClaim = User.FindFirst("UserId");
        if (patientIdClaim == null)
        {
            return Unauthorized("Patient ID not found in token");
        }

        if (!Guid.TryParse(patientIdClaim.Value, out var userId))
        {
            return BadRequest("Invalid patient ID");
        }

        try
        {
            var patient = await _patientRepository.GetByUserIdAsync(userId);
            request.PatientId = patient.Id;
        }
        catch (KeyNotFoundException)
        {
            var patientName = User.FindFirst(ClaimTypes.Name)?.Value ?? "Patient";
            var patientEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                Name = patientName,
                Email = patientEmail,
                UserId = userId
            };

            await _patientRepository.AddAsync(patient);
            request.PatientId = patient.Id;
        }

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

        if (!Guid.TryParse(patientIdClaim.Value, out var userId))
        {
            return BadRequest("Invalid patient ID");
        }

        Guid patientId;
        try
        {
            var patient = await _patientRepository.GetByUserIdAsync(userId);
            patientId = patient.Id;
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Patient with UserId {userId} not found");
        }

        var appointments = await _appointmentService.GetPatientAppointmentsAsync(patientId);
        if (appointments.Count == 0 && patientId != userId)
        {
            var legacyAppointments = await _appointmentService.GetPatientAppointmentsAsync(userId);
            return Ok(legacyAppointments);
        }

        return Ok(appointments);
    }
}
