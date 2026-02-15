using Medical.Application.DTOs.AccountData;
using Medical.Application.Interfaces.IAccountServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Medical.Controllers.AccountControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
         _accountService = accountService;
        }
        [HttpPost]
        public async Task<ActionResult> Registration(RegisterDTO registerDTO)
        {
            if(!ModelState.IsValid)
               return BadRequest(ModelState);
            var result = await _accountService.RegisterAsync(registerDTO);
            return Ok(result);
        }

        [HttpPost("Login")]
        public async Task<ActionResult> Login(LoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _accountService.LoginAsync(loginDto);
            return Ok(result);
        }
        [HttpPost("forgot")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            await _accountService.SendOtpAsync(dto);
            return Ok("OTP sent if email exists");
        }

        [HttpPost("reset")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            await _accountService.ResetPasswordAsync(dto);
            return Ok("Password reset successfully");
        }
        [HttpPost("google")]
        public async Task<IActionResult> GoogleLogin( [FromBody]GoogleLoginDto dto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _accountService.GoogleLoginAsync(dto);
            return Ok(result);
        }

    }
}
