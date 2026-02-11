using Hospital_Management.Application.DTOs;
using Hospital_Management.Domain.Entities;

namespace Hospital_Management.Application.Mappers;

public static class UserMapper
{
    public static User ToEntity(RegisterRequestDto dto, string passwordHash)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = passwordHash,
            Role = dto.Role
        };
    }

    public static LoginResponseDto ToLoginResponseDto(User user, string token)
    {
        return new LoginResponseDto
        {
            Token = token,
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }
}
