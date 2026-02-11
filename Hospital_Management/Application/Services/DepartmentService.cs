using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Hospital_Management.Application.Mappers;
using Hospital_Management.Application.Validators;
using Hospital_Management.Infrastructure.Repositories;

namespace Hospital_Management.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ILogger<DepartmentService> _logger;

    public DepartmentService(
        IDepartmentRepository departmentRepository,
        ILogger<DepartmentService> logger)
    {
        _departmentRepository = departmentRepository;
        _logger = logger;
    }

    public async Task<DepartmentResponseDto> CreateDepartmentAsync(CreateDepartmentRequestDto request)
    {
        var validationResult = DepartmentValidator.ValidateCreate(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Department creation validation failed: {Error}", validationResult.ErrorMessage);
            throw new Exception(validationResult.ErrorMessage);
        }

        var department = DepartmentMapper.ToEntity(request);
        await _departmentRepository.AddAsync(department);

        _logger.LogInformation("Department created: {DepartmentId}", department.Id);

        return DepartmentMapper.ToResponseDto(department);
    }

    public async Task<DepartmentResponseDto> GetDepartmentByIdAsync(Guid id)
    {
        var department = await _departmentRepository.GetByIdWithDoctorsAsync(id);
        return DepartmentMapper.ToResponseDto(department);
    }

    public async Task<List<DepartmentResponseDto>> GetAllDepartmentsAsync()
    {
        var departments = await _departmentRepository.GetAllAsync();
        return DepartmentMapper.ToResponseDtoList(departments);
    }

    public async Task<DepartmentResponseDto> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequestDto request)
    {
        var validationResult = DepartmentValidator.ValidateUpdate(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Department update validation failed: {Error}", validationResult.ErrorMessage);
            throw new Exception(validationResult.ErrorMessage);
        }

        var department = await _departmentRepository.GetByIdAsync(id);
        DepartmentMapper.UpdateEntity(department, request);

        await _departmentRepository.UpdateAsync(department);
        _logger.LogInformation("Department updated: {DepartmentId}", department.Id);

        var updatedDepartment = await _departmentRepository.GetByIdWithDoctorsAsync(id);
        return DepartmentMapper.ToResponseDto(updatedDepartment);
    }

    public async Task DeleteDepartmentAsync(Guid id)
    {
        await _departmentRepository.DeleteAsync(id);
        _logger.LogInformation("Department deleted: {DepartmentId}", id);
    }
}
