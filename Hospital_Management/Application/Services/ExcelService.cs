using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Hospital_Management.Application.Validators;
using Hospital_Management.Domain.Entities;
using Hospital_Management.Domain.Enums;
using Hospital_Management.Infrastructure.Data;
using Hospital_Management.Infrastructure.Repositories;
using OfficeOpenXml;

namespace Hospital_Management.Application.Services;

public class ExcelService : IExcelService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUserRepository _userRepository;
    private readonly HospitalDbContext _context;
    private readonly ILogger<ExcelService> _logger;

    public ExcelService(
        IDepartmentRepository departmentRepository,
        IUserRepository userRepository,
        HospitalDbContext context,
        ILogger<ExcelService> logger)
    {
        _departmentRepository = departmentRepository;
        _userRepository = userRepository;
        _context = context;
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
                errors.Add("Invalid header format. Expected columns: Name, Email, Password, Specialization, DepartmentName");
                result.Errors = errors;
                result.TotalRows = 0;
                result.SuccessCount = 0;
                result.FailureCount = 0;
                return result;
            }

            var expectedHeaders = new[] { "Name", "Email", "Password", "Specialization", "DepartmentName" };
            for (int col = 1; col <= expectedHeaders.Length; col++)
            {
                var headerValue = worksheet.Cells[1, col].Value?.ToString();
                if (!string.Equals(headerValue, expectedHeaders[col - 1], StringComparison.Ordinal))
                {
                    errors.Add("Invalid header format. Expected columns: Name, Email, Password, Specialization, DepartmentName");
                    result.Errors = errors;
                    result.TotalRows = 0;
                    result.SuccessCount = 0;
                    result.FailureCount = 0;
                    return result;
                }
            }

            for (int row = 2; row <= rowCount; row++)
            {
                totalRows++;
                
                try
                {
                    var name = worksheet.Cells[row, 1].Value?.ToString()?.Trim();
                    var email = worksheet.Cells[row, 2].Value?.ToString()?.Trim();
                    var password = worksheet.Cells[row, 3].Value?.ToString()?.Trim();
                    var specialization = worksheet.Cells[row, 4].Value?.ToString()?.Trim();
                    var departmentName = worksheet.Cells[row, 5].Value?.ToString()?.Trim();

                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                        string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(specialization) ||
                        string.IsNullOrWhiteSpace(departmentName))
                    {
                        errors.Add($"Row {row}: Missing required fields");
                        continue;
                    }

                    var doctorDto = new CreateDoctorRequestDto
                    {
                        Name = name,
                        Email = email,
                        Password = password,
                        Specialization = specialization,
                        DepartmentId = Guid.Empty
                    };

                    Domain.Entities.Department department;
                    try
                    {
                        department = await _departmentRepository.GetByNameAsync(departmentName);
                    }
                    catch (KeyNotFoundException)
                    {
                        errors.Add($"Row {row}: Department '{departmentName}' not found");
                        continue;
                    }

                    doctorDto.DepartmentId = department.Id;

                    var validationResult = DoctorValidator.ValidateCreate(doctorDto);
                    if (!validationResult.IsValid)
                    {
                        errors.Add($"Row {row}: {validationResult.ErrorMessage}");
                        continue;
                    }

                    bool emailExists = await _userRepository.EmailExistsAsync(doctorDto.Email);
                    if (emailExists)
                    {
                        errors.Add($"Row {row}: Email '{doctorDto.Email}' already exists");
                        continue;
                    }

                    await using var transaction = await _context.Database.BeginTransactionAsync();
                    try
                    {
                        var user = new User
                        {
                            Id = Guid.NewGuid(),
                            Name = doctorDto.Name,
                            Email = doctorDto.Email,
                            PasswordHash = BCrypt.Net.BCrypt.HashPassword(doctorDto.Password),
                            Role = UserRole.Doctor
                        };

                        await _context.Users.AddAsync(user);

                        var doctor = Application.Mappers.DoctorMapper.ToEntity(doctorDto, user.Id);
                        await _context.Doctors.AddAsync(doctor);

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        successCount++;
                        _logger.LogInformation("Doctor imported from Excel: {DoctorId}", doctor.Id);
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        errors.Add($"Row {row}: {ex.Message}");
                        _logger.LogError(ex, "Error processing row {Row}", row);
                    }
                    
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
