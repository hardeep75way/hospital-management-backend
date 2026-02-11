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

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return ValidationResult.Failure("Email is required");
        }

        if (!IsValidEmail(dto.Email))
        {
            return ValidationResult.Failure("Invalid email format");
        }

        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            return ValidationResult.Failure("Password is required");
        }

        if (dto.Password.Length < 6)
        {
            return ValidationResult.Failure("Password must be at least 6 characters long");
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

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
