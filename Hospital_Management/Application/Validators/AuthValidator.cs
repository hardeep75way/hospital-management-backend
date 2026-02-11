using Hospital_Management.Application.DTOs;
using Hospital_Management.Domain.Enums;

namespace Hospital_Management.Application.Validators;

public static class AuthValidator
{
    public static ValidationResult ValidateLogin(LoginRequestDto dto)
    {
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

        return ValidationResult.Success();
    }

    public static ValidationResult ValidateRegister(RegisterRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return ValidationResult.Failure("Name is required");
        }

        if (dto.Name.Length > 200)
        {
            return ValidationResult.Failure("Name cannot exceed 200 characters");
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

        if (dto.Role != UserRole.Patient)
        {
            return ValidationResult.Failure("Only patients can register");
        }

        return ValidationResult.Success();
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
