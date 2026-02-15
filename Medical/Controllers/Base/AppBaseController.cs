using Medical.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Medical.Controllers.Base;

[ApiController]
public abstract class AppBaseController : ControllerBase
{
    protected IActionResult ApiResponse<T>(ResponseResult<T> result)
    {
        return StatusCode(result.StatusCode, result);
    }
}