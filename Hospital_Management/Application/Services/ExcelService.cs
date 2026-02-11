using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Hospital_Management.Application.Validators;
using Hospital_Management.Infrastructure.Repositories;
using OfficeOpenXml;

namespace Hospital_Management.Application.Services;

public class ExcelService : IExcelService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ILogger<ExcelService> _logger;

    public ExcelService(
        IDoctorRepository doctorRepository,
        IDepartmentRepository departmentRepository,
        ILogger<ExcelService> logger)
    {
        _doctorRepository = doctorRepository;
        _departmentRepository = departmentRepository;
        _logger = logger;
        
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public async Task<ExcelUploadResultDto> ProcessDoctorExcelAsync(Stream fileStream)
    {
        var result = new ExcelUploadResultDto();
        var errors = new List<string>();
        int successCount = 0;
        int totalRows = 0;

        try
        {
            using var package = new ExcelPackage(fileStream);
            
            if (package.Workbook.Worksheets.Count == 0)
            {
                _logger.LogWarning("Excel file has no worksheets");
                throw new Exception("Excel file has no worksheets");
            }

            var worksheet = package.Workbook.Worksheets[0];
            int rowCount = worksheet.Dimension.Rows;
            
            var headerRow = worksheet.Cells[1, 1].Value;
            if (headerRow == null || headerRow.ToString() != "Name")
            {
                errors.Add("Invalid header format. Expected columns: Name, Specialization, DepartmentName");
                result.Errors = errors;
                result.TotalRows = 0;
                result.SuccessCount = 0;
                result.FailureCount = 0;
                return result;
            }

            for (int row = 2; row <= rowCount; row++)
            {
                totalRows++;
                
                try
                {
                    var name = worksheet.Cells[row, 1].Value;
                    var specialization = worksheet.Cells[row, 2].Value;
                    var departmentName = worksheet.Cells[row, 3].Value;

                    if (name == null || specialization == null || departmentName == null)
                    {
                        errors.Add($"Row {row}: Missing required fields");
                        continue;
                    }

                    var doctorDto = new CreateDoctorRequestDto
                    {
                        Name = name.ToString(),
                        Specialization = specialization.ToString(),
                        DepartmentId = Guid.Empty
                    };

                    var validationResult = DoctorValidator.ValidateCreate(doctorDto);
                    if (!validationResult.IsValid)
                    {
                        errors.Add($"Row {row}: {validationResult.ErrorMessage}");
                        continue;
                    }

                    Domain.Entities.Department department;
                    try
                    {
                        department = await _departmentRepository.GetByNameAsync(departmentName.ToString());
                    }
                    catch (KeyNotFoundException)
                    {
                        errors.Add($"Row {row}: Department '{departmentName}' not found");
                        continue;
                    }

                    doctorDto.DepartmentId = department.Id;

                    var doctor = Application.Mappers.DoctorMapper.ToEntity(doctorDto);
                    await _doctorRepository.AddAsync(doctor);
                    
                    successCount++;
                    _logger.LogInformation("Doctor imported from Excel: {DoctorId}", doctor.Id);
                }
                catch (Exception ex)
                {
                    errors.Add($"Row {row}: {ex.Message}");
                    _logger.LogError(ex, "Error processing row {Row}", row);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Excel file");
            throw new Exception($"Error processing Excel file: {ex.Message}");
        }

        result.TotalRows = totalRows;
        result.SuccessCount = successCount;
        result.FailureCount = totalRows - successCount;
        result.Errors = errors;

        _logger.LogInformation("Excel upload completed: {Total} total, {Success} success, {Failures} failures", 
            totalRows, successCount, result.FailureCount);

        return result;
    }
}
