using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Hospital_Management.Application.Mappers;
using Hospital_Management.Application.Validators;
using Hospital_Management.Domain.Enums;
using Hospital_Management.Infrastructure.Repositories;

namespace Hospital_Management.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ILogger<AppointmentService> _logger;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IDoctorRepository doctorRepository,
        IPatientRepository patientRepository,
        IDepartmentRepository departmentRepository,
        ILogger<AppointmentService> logger)
    {
        _appointmentRepository = appointmentRepository;
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
        _departmentRepository = departmentRepository;
        _logger = logger;
    }

    public async Task<AppointmentResponseDto> BookAppointmentAsync(CreateAppointmentRequestDto request)
    {
        var validationResult = AppointmentValidator.ValidateCreate(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Appointment booking validation failed: {Error}", validationResult.ErrorMessage);
            throw new Exception(validationResult.ErrorMessage);
        }

        try
        {
            await _doctorRepository.GetByIdAsync(request.DoctorId);
        }
        catch (KeyNotFoundException)
        {
            _logger.LogWarning("Doctor {DoctorId} not found", request.DoctorId);
            throw new Exception($"Doctor with ID {request.DoctorId} not found");
        }

        try
        {
            await _patientRepository.GetByIdAsync(request.PatientId);
        }
        catch (KeyNotFoundException)
        {
            _logger.LogWarning("Patient {PatientId} not found", request.PatientId);
            throw new Exception($"Patient with ID {request.PatientId} not found");
        }

        try
        {
            await _departmentRepository.GetByIdAsync(request.DepartmentId);
        }
        catch (KeyNotFoundException)
        {
            _logger.LogWarning("Department {DepartmentId} not found", request.DepartmentId);
            throw new Exception($"Department with ID {request.DepartmentId} not found");
        }

        bool hasConflict = await _appointmentRepository.HasConflictAsync(request.DoctorId, request.AppointmentDateTime);
        if (hasConflict)
        {
            _logger.LogWarning("Double booking attempt for Doctor {DoctorId} at {DateTime}", request.DoctorId, request.AppointmentDateTime);
            throw new Exception($"Doctor already has an appointment at {request.AppointmentDateTime}");
        }

        var appointment = AppointmentMapper.ToEntity(request);
        await _appointmentRepository.AddAsync(appointment);

        _logger.LogInformation("Appointment booked: {AppointmentId}", appointment.Id);

        var savedAppointment = await _appointmentRepository.GetByIdWithDetailsAsync(appointment.Id);
        return AppointmentMapper.ToResponseDto(savedAppointment);
    }

    public async Task<List<AppointmentResponseDto>> GetPatientAppointmentsAsync(Guid patientId)
    {
        var appointments = await _appointmentRepository.GetByPatientAsync(patientId);
        return AppointmentMapper.ToResponseDtoList(appointments);
    }

    public async Task<List<AppointmentResponseDto>> GetDoctorAppointmentsAsync(Guid doctorId)
    {
        var appointments = await _appointmentRepository.GetByDoctorAsync(doctorId);
        return AppointmentMapper.ToResponseDtoList(appointments);
    }

    public async Task<List<AppointmentResponseDto>> GetDoctorAppointmentsByDateAsync(Guid doctorId, DateTime date)
    {
        var appointments = await _appointmentRepository.GetByDoctorAndDateAsync(doctorId, date);
        return AppointmentMapper.ToResponseDtoList(appointments);
    }

    public async Task<List<AppointmentResponseDto>> GetDoctorAppointmentsByStatusAsync(Guid doctorId, AppointmentStatus status)
    {
        var appointments = await _appointmentRepository.GetByDoctorAndStatusAsync(doctorId, status);
        return AppointmentMapper.ToResponseDtoList(appointments);
    }
}
