
using Medical.Application.DTOs.UserprofileDtos;
using Medical.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace Medical.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfilesController : ControllerBase
    {
       
        private readonly IUserProfilesServices _userProfilesServices;


        public UserProfilesController(IUserProfilesServices userProfilesServices)
        {
        
            _userProfilesServices = userProfilesServices;
           
        }
        [HttpGet("GetUserProfile")]
        public async Task<IActionResult> GetUserProfile()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
                return Unauthorized(new { masg = "Yuo must log in" });
            var result = await _userProfilesServices.GetUserAsync(userid);
            return Ok(result);
        }

        [HttpGet("GetCountDoctor")]
        public async Task<IActionResult> GetCountDoctor()
        {

          var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
             if (userid == null)
               return Unauthorized(new {masg= "Yuo must log in" });
                
            var result =await _userProfilesServices.ConuDoctorsAsync(userid);
            return Ok(new
            {
                ConutDoctor = result
            });
        }
        [HttpPost("ChagePassword")]
        public async Task<IActionResult> ChagePassword( ChangePasswordDtos dtos)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
                return Unauthorized(new { masg = "Yuo must log in" });
            var result = await _userProfilesServices.ChangePasswordAsync(userid, dtos);
            return Ok(result);

        }
        [HttpGet("GetAllLanguage")]
        public async Task<IActionResult> GetAllLanguage()
        {
            var laugauge = await _userProfilesServices.GetLangaugeAsync();
            return Ok(laugauge);
        }
        [HttpPut("ChooseLagauge")]
       public async Task<IActionResult> ChooseLagauge( ChooseLangaugeDto dtos)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
            {
                return Unauthorized(new { masge = "Yuo must login" });
            }
            var result = await _userProfilesServices.ChooseLanguageAsync(dtos.LangaugeId , userid);
            return Ok(result);
        }
        [HttpPut("UpdateUserProfile")]
      public async Task<IActionResult> UpdateUserProfile([FromBody]UpdateUserProfileDtos dtos)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
            {
                return Unauthorized(new { masg = "Yuo Mut BY LogIn" });
            }
            var result =await _userProfilesServices.UpdateUserPrefileAsync(userid, dtos);
            return Ok(result);
        }
        [HttpPut("UpdateUserProfileImage")]
        public async Task<IActionResult> UpdateUserProfileImage( [FromForm] UpdateUserProfileImageDtos dtos)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
            {
                return Unauthorized(new { masg = "Yuo Mut BY LogIn" });
            }
            var result = await _userProfilesServices.UpdateUserProfileImageAsync(userid, dtos);
            return Ok(result);
        }
        [HttpPut("DeleteImgeUserProfile")]
        public async Task<IActionResult> DeleteImgeUserProfile()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
            {
                return Unauthorized(new { masg = "Yuo Mut BY LogIn" });
            }
            var result = await _userProfilesServices.DeleteImageUserProfileAsync(userid);
            return Ok(result);
        }
    }
}
