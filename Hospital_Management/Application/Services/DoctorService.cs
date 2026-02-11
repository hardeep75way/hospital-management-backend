using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Hospital_Management.Application.Mappers;
using Hospital_Management.Application.Validators;
using Hospital_Management.Infrastructure.Repositories;

namespace Hospital_Management.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IExcelService _excelService;
    private readonly ILogger<DoctorService> _logger;

    public DoctorService(
        IDoctorRepository doctorRepository,
        IDepartmentRepository departmentRepository,
        IExcelService excelService,
        ILogger<DoctorService> logger)
    {
        _doctorRepository = doctorRepository;
        _departmentRepository = departmentRepository;
        _excelService = excelService;
        _logger = logger;
    }

    public async Task<DoctorResponseDto> CreateDoctorAsync(CreateDoctorRequestDto request)
    {
        var validationResult = DoctorValidator.ValidateCreate(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Doctor creation validation failed: {Error}", validationResult.ErrorMessage);
            throw new Exception(validationResult.ErrorMessage);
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

        var doctor = DoctorMapper.ToEntity(request);
        await _doctorRepository.AddAsync(doctor);

        _logger.LogInformation("Doctor created: {DoctorId}", doctor.Id);

        var savedDoctor = await _doctorRepository.GetByIdWithDepartmentAsync(doctor.Id);
        return DoctorMapper.ToResponseDto(savedDoctor);
    }

    public async Task<DoctorResponseDto> GetDoctorByIdAsync(Guid id)
    {
        var doctor = await _doctorRepository.GetByIdWithDepartmentAsync(id);
        return DoctorMapper.ToResponseDto(doctor);
    }

    public async Task<List<DoctorResponseDto>> GetAllDoctorsAsync()
    {
        var doctors = await _doctorRepository.GetAllWithDepartmentAsync();
        return DoctorMapper.ToResponseDtoList(doctors);
    }

    public async Task<DoctorResponseDto> UpdateDoctorAsync(Guid id, UpdateDoctorRequestDto request)
    {
        var validationResult = DoctorValidator.ValidateUpdate(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Doctor update validation failed: {Error}", validationResult.ErrorMessage);
            throw new Exception(validationResult.ErrorMessage);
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

        var doctor = await _doctorRepository.GetByIdAsync(id);
        DoctorMapper.UpdateEntity(doctor, request);

        await _doctorRepository.UpdateAsync(doctor);
        _logger.LogInformation("Doctor updated: {DoctorId}", doctor.Id);

        var updatedDoctor = await _doctorRepository.GetByIdWithDepartmentAsync(id);
        return DoctorMapper.ToResponseDto(updatedDoctor);
    }

    public async Task DeleteDoctorAsync(Guid id)
    {
        await _doctorRepository.DeleteAsync(id);
        _logger.LogInformation("Doctor deleted: {DoctorId}", id);
    }

    public async Task<List<DoctorResponseDto>> GetDoctorsBySpecializationAsync(string specialization)
    {
        var doctors = await _doctorRepository.GetBySpecializationAsync(specialization);
        return DoctorMapper.ToResponseDtoList(doctors);
    }

    public async Task<List<DoctorResponseDto>> GetDoctorsByDepartmentAsync(Guid departmentId)
    {
        var doctors = await _doctorRepository.GetByDepartmentAsync(departmentId);
        return DoctorMapper.ToResponseDtoList(doctors);
    }

    public async Task<ExcelUploadResultDto> UploadDoctorsExcelAsync(Stream fileStream)
    {
        return await _excelService.ProcessDoctorExcelAsync(fileStream);
    }
}
