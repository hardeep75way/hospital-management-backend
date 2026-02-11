using Hospital_Management.Application.DTOs;

namespace Hospital_Management.Application.Validators;

public static class DoctorValidator
{
    private static readonly List<string> ValidSpecializations = new List<string>
    {
        "Cardiology",
        "Neurology",
        "Orthopedics",
        "Pediatrics",
        "Dermatology",
        "General Medicine",
        "Psychiatry",
        "Oncology"
    };

    public static ValidationResult ValidateCreate(CreateDoctorRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return ValidationResult.Failure("Doctor name is required");
        }

        if (dto.Name.Length > 200)
        {
            return ValidationResult.Failure("Doctor name cannot exceed 200 characters");
        }

        if (string.IsNullOrWhiteSpace(dto.Specialization))
        {
            return ValidationResult.Failure("Specialization is required");
        }

        if (!ValidSpecializations.Contains(dto.Specialization))
        {
            return ValidationResult.Failure($"Invalid specialization. Allowed values: {string.Join(", ", ValidSpecializations)}");
        }

        if (dto.DepartmentId == Guid.Empty)
        {
            return ValidationResult.Failure("Department ID is required");
        }

        return ValidationResult.Success();
    }

    public static ValidationResult ValidateUpdate(UpdateDoctorRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return ValidationResult.Failure("Doctor name is required");
        }

        if (dto.Name.Length > 200)
        {
            return ValidationResult.Failure("Doctor name cannot exceed 200 characters");
        }

        if (string.IsNullOrWhiteSpace(dto.Specialization))
        {
            return ValidationResult.Failure("Specialization is required");
        }

        if (!ValidSpecializations.Contains(dto.Specialization))
        {
            return ValidationResult.Failure($"Invalid specialization. Allowed values: {string.Join(", ", ValidSpecializations)}");
        }

        if (dto.DepartmentId == Guid.Empty)
        {
            return ValidationResult.Failure("Department ID is required");
        }

        return ValidationResult.Success();
    }

    public static List<string> GetValidSpecializations()
    {
        return new List<string>(ValidSpecializations);
    }
}
