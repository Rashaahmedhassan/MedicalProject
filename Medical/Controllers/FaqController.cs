using Medical.Application.DTOs.FAQ;
using Medical.Application.Services.Interface;
using Medical.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Medical.Controllers;

[Route("api/[controller]")]
public class FaqController : AppBaseController
{
    private readonly IFaqService _service;

    public FaqController(IFaqService service)
    {
        _service = service;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] FaqCreateDto dto)
        => ApiResponse(await _service.CreateAsync(dto));

    [HttpGet("edit/{id:int}")]
    public async Task<IActionResult> Get(int id)
        => ApiResponse(await _service.GetByIdAsync(id));

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
        => ApiResponse(await _service.GetActiveAsync());

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id,FaqUpdateDto dto)
        => ApiResponse(await _service.UpdateAsync( id, dto));

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => ApiResponse(await _service.DeleteAsync(id));
}
