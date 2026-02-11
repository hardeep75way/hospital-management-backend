using Hospital_Management.Application.DTOs;

namespace Hospital_Management.Application.Validators;

public static class DepartmentValidator
{
    public static ValidationResult ValidateCreate(CreateDepartmentRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return ValidationResult.Failure("Department name is required");
        }

        if (dto.Name.Length > 200)
        {
            return ValidationResult.Failure("Department name cannot exceed 200 characters");
        }

        if (dto.Description != null && dto.Description.Length > 500)
        {
            return ValidationResult.Failure("Description cannot exceed 500 characters");
        }

        return ValidationResult.Success();
    }

    public static ValidationResult ValidateUpdate(UpdateDepartmentRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return ValidationResult.Failure("Department name is required");
        }

        if (dto.Name.Length > 200)
        {
            return ValidationResult.Failure("Department name cannot exceed 200 characters");
        }

        if (dto.Description != null && dto.Description.Length > 500)
        {
            return ValidationResult.Failure("Description cannot exceed 500 characters");
        }

        return ValidationResult.Success();
    }
}
