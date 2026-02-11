using Hospital_Management.Application.DTOs;

namespace Hospital_Management.Application.Validators;

public static class AppointmentValidator
{
    public static ValidationResult ValidateCreate(CreateAppointmentRequestDto dto)
    {
        if (dto.DoctorId == Guid.Empty)
        {
            return ValidationResult.Failure("Doctor ID is required");
        }

        if (dto.PatientId == Guid.Empty)
        {
            return ValidationResult.Failure("Patient ID is required");
        }

        if (dto.DepartmentId == Guid.Empty)
        {
            return ValidationResult.Failure("Department ID is required");
        }

        if (dto.AppointmentDateTime == default(DateTime))
        {
            return ValidationResult.Failure("Appointment date and time is required");
        }

        if (dto.AppointmentDateTime <= DateTime.UtcNow)
        {
            return ValidationResult.Failure("Appointment date must be in the future");
        }

        return ValidationResult.Success();
    }
}
