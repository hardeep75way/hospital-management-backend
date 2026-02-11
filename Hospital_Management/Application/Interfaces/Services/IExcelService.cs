using Hospital_Management.Application.DTOs;

namespace Hospital_Management.Application.Interfaces;

public interface IExcelService
{
    Task<ExcelUploadResultDto> ProcessDoctorExcelAsync(Stream fileStream);
}
