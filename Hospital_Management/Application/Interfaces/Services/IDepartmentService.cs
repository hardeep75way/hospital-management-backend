using Hospital_Management.Application.DTOs;

namespace Hospital_Management.Application.Interfaces;

public interface IDepartmentService
{
    Task<DepartmentResponseDto> CreateDepartmentAsync(CreateDepartmentRequestDto request);
    Task<DepartmentResponseDto> GetDepartmentByIdAsync(Guid id);
    Task<List<DepartmentResponseDto>> GetAllDepartmentsAsync();
    Task<DepartmentResponseDto> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequestDto request);
    Task DeleteDepartmentAsync(Guid id);
}
