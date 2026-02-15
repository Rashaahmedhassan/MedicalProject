using Medical.Application.DTOs.Admin.Doctor;
using Medical.Application.Services.Interface;
using Medical.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
//[Authorize(Roles = "Admin")]
public class AdminDoctorController : AppBaseController
{
    private readonly IAdminDoctorService _service;

    public AdminDoctorController(IAdminDoctorService service)
    {
        _service = service;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateDoctorDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return ApiResponse(result);
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return ApiResponse(result);
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(UpdateDoctorDto dto)
    {
        var result = await _service.UpdateAsync(dto);
        return ApiResponse(result);
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return ApiResponse(result);
    }
}
