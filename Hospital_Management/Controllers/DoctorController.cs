using Hospital_Management.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management.Controllers;

[ApiController]
[Route("api/doctors")]
public class DoctorController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<IActionResult> SearchDoctors([FromQuery] string? specialization, [FromQuery] Guid? departmentId)
    {
        if (!string.IsNullOrEmpty(specialization))
        {
            var doctorsBySpec = await _doctorService.GetDoctorsBySpecializationAsync(specialization);
            return Ok(doctorsBySpec);
        }

        if (departmentId.HasValue && departmentId.Value != Guid.Empty)
        {
            var doctorsByDept = await _doctorService.GetDoctorsByDepartmentAsync(departmentId.Value);
            return Ok(doctorsByDept);
        }

        var allDoctors = await _doctorService.GetAllDoctorsAsync();
        return Ok(allDoctors);
    }
}
