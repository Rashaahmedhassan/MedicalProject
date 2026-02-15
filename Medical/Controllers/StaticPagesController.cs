using Medical.Application.DTOs.StaticPage;
using Medical.Application.Services.Interface;
using Medical.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Medical.Controllers;

[Route("api/[controller]")]
public class StaticPagesController : AppBaseController
{
    private readonly IStaticPageService _service;

    public StaticPagesController(IStaticPageService service)
    {
        _service = service;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] StaticPageCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (dto.PageTypeId <= 0)
            return BadRequest("PageTypeId is required");

        var result = await _service.CreateAsync(dto);
        return ApiResponse(result);
    }

   
    [HttpGet("active/{pageType:int}")]
    public async Task<IActionResult> GetActiveByType(int pageType)
    {
        if (pageType <= 0)
            return BadRequest("Invalid Page Type");

        var result = await _service.GetActiveByTypeAsync(pageType);
        return ApiResponse(result);
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] StaticPageUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (id <= 0)
            return BadRequest("Invalid Id");

        if (dto.PageTypeId <= 0)
            return BadRequest("PageTypeId is required");


        var result = await _service.UpdateAsync(dto);
        return ApiResponse(result);
    }

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid Id");

        var result = await _service.DeleteAsync(id);
        return ApiResponse(result);
    }
}
