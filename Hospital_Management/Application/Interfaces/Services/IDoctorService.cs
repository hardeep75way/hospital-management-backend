using Hospital_Management.Application.DTOs;

namespace Hospital_Management.Application.Interfaces;

public interface IDoctorService
{
    Task<DoctorResponseDto> CreateDoctorAsync(CreateDoctorRequestDto request);
    Task<DoctorResponseDto> GetDoctorByIdAsync(Guid id);
    Task<List<DoctorResponseDto>> GetAllDoctorsAsync();
    Task<DoctorResponseDto> UpdateDoctorAsync(Guid id, UpdateDoctorRequestDto request);
    Task DeleteDoctorAsync(Guid id);
    Task<List<DoctorResponseDto>> GetDoctorsBySpecializationAsync(string specialization);
    Task<List<DoctorResponseDto>> GetDoctorsByDepartmentAsync(Guid departmentId);
    Task<ExcelUploadResultDto> UploadDoctorsExcelAsync(Stream fileStream);
}
