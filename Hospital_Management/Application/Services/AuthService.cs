using Hospital_Management.Application.DTOs;
using Hospital_Management.Application.Interfaces;
using Hospital_Management.Application.Mappers;
using Hospital_Management.Application.Validators;
using Hospital_Management.Domain.Entities;
using Hospital_Management.Domain.Enums;
using Hospital_Management.Helpers;
using Hospital_Management.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Hospital_Management.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPatientRepository patientRepository,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _patientRepository = patientRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var validationResult = AuthValidator.ValidateLogin(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Login validation failed: {Error}", validationResult.ErrorMessage);
            throw new BusinessException(validationResult.ErrorMessage);
        }

        User user;
        try
        {
            user = await _userRepository.GetByEmailAsync(request.Email);
        }
        catch (KeyNotFoundException)
        {
            _logger.LogWarning("Login failed: User not found with email {Email}", request.Email);
            throw new BusinessException("Invalid email or password");
        }

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            _logger.LogWarning("Login failed: Invalid password for email {Email}", request.Email);
            throw new BusinessException("Invalid email or password");
        }

        var token = GenerateJwtToken(user);
        _logger.LogInformation("User {UserId} logged in successfully", user.Id);

        return UserMapper.ToLoginResponseDto(user, token);
    }

    public async Task<LoginResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var validationResult = AuthValidator.ValidateRegister(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Registration validation failed: {Error}", validationResult.ErrorMessage);
            throw new BusinessException(validationResult.ErrorMessage);
        }

        if (request.Role != UserRole.Patient)
        {
            _logger.LogWarning("Registration blocked for non-patient role: {Role}", request.Role);
            throw new BusinessException("Only patients can register");
        }

        bool emailExists = await _userRepository.EmailExistsAsync(request.Email);
        if (emailExists)
        {
            _logger.LogWarning("Registration failed: Email {Email} already exists", request.Email);
            throw new BusinessException("Email already exists");
        }

        request.Role = UserRole.Patient;
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var user = UserMapper.ToEntity(request, passwordHash);

        await _userRepository.AddAsync(user);
        _logger.LogInformation("New user registered: {UserId}", user.Id);

        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            Name = user.Name,
            Email = user.Email,
            UserId = user.Id
        };

        await _patientRepository.AddAsync(patient);
        _logger.LogInformation("Patient profile created: {PatientId}", patient.Id);

        var token = GenerateJwtToken(user);

        return UserMapper.ToLoginResponseDto(user, token);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtKey = _configuration["Jwt:Key"];
        if (string.IsNullOrEmpty(jwtKey))
        {
            throw new InvalidOperationException("JWT Key is not configured");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("UserId", user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
