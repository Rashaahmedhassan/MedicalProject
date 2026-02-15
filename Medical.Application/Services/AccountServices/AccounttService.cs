using Google.Apis.Auth;
using Medical.Application.DTOs.AccountData;
using Medical.Application.Interfaces.IAccountServices;
using Medical.Domain.Entities;
using Medical.Domain.Identity;
using Medical.Domain.IRepositories;
using Medical.Domain.ITokenServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;


namespace Medical.Application.Services.AccountServices
{
    public class AccounttService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGenericRepository<UserProfile> _genericUserProfile;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IGenericRepository<OtpCode> _genericOtp;
        private readonly IEmailService _emailService;
        private readonly string _googleClientId;
        public AccounttService(UserManager<ApplicationUser> userManager,
            IGenericRepository<UserProfile> genericUserProfile,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService,
            IGenericRepository<OtpCode> genericOtp,
             IEmailService emailService, IConfiguration configuration)
        {
            _userManager = userManager;
            _genericUserProfile = genericUserProfile;
            _signInManager = signInManager;
           _tokenService = tokenService;
           _genericOtp = genericOtp;
            _emailService = emailService;
            _googleClientId = configuration["GoogleAuth:ClientId"]!;
        }

        public async Task<LoginResultDTO> LoginAsync(LoginDTO dto)
        {
            var user = await _userManager.Users
            .Include(u => u.UserProfile)
            .FirstOrDefaultAsync(u =>
                u.Email == dto.EmailOrPhone ||
                u.UserProfile!.Phone == dto.EmailOrPhone);
            if (user == null)
                {
                return new LoginResultDTO
                {
                    IsSuccess = false,
                    Message = "Invalid email or phone number"
                };
            }
            var isPasswordValid = _signInManager.PasswordSignInAsync(user,
                dto.Password, true,true);
            if (!isPasswordValid.Result.Succeeded)
                {
                return new LoginResultDTO
                {
                    IsSuccess = false,
                    Message = "Invalid password"
                };
            }
            return new LoginResultDTO
            {
                IsSuccess = true,
                Message = "Login successful",
                Token =await  _tokenService.CreateTokenAsync(user, _userManager)
            };
        }


        public async Task<UserDTO> RegisterAsync(RegisterDTO dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                return new UserDTO
                {
                    IsRegistered = false,
                    Message = "Email already exists"
                };
            }

            var user = new ApplicationUser
            {
                UserName = dto.Email.Split('@')[0],
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber
            };

            var createUserResult = await _userManager.CreateAsync(user, dto.Password);

            if (!createUserResult.Succeeded)
            {
                return new UserDTO
                {
                    IsRegistered = false,
                    Message = "Registration failed",
                    Errors = createUserResult.Errors.Select(e => e.Description)
                };
            }


            try
            {
                var profile = new UserProfile
                {
                    ApplicationUserId = user.Id,
                    FullName = dto.Name,
                    Email = dto.Email,
                    Phone = dto.PhoneNumber,
                    IsActive = true
                };

                await _genericUserProfile.CreateAsync(profile);
                await _genericUserProfile.CommitAsync();
            }
            catch
            {
                await _userManager.DeleteAsync(user);

                return new UserDTO
                {
                    IsRegistered = false,
                    Message = "Registration failed while creating user profile"
                };
            }

            return new UserDTO
            {
                IsRegistered = true,
                Message = "User registered successfully"
            };
        }


        public async Task SendOtpAsync(ForgotPasswordDto forgotPasswordDto)
        {
            var user = await _userManager.FindByEmailAsync(forgotPasswordDto.EmailOrPhone);
            if (user == null) throw new Exception("User not found");


            var otp = GenerateOtp.GenerateOtpCode();

            var otpEntity = new OtpCode
            {
                Id = Guid.NewGuid().ToString(),
                Code = otp,
                ApplicationUserId = user.Id,
                ExpirationTime = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
            };
            try
            {
                await _genericOtp.CreateAsync(otpEntity);
                await _genericOtp.CommitAsync();
            }
            catch (Exception)
            {

                throw new Exception("Failed to save OTP code.");
            }



            await _emailService.SendAsync(
                forgotPasswordDto.EmailOrPhone,
                "Reset Password OTP",
                $"Your OTP is {otp}. Valid for 5 minutes."
            );
        }


        private async Task<OtpCode?> VerifyAndGetOtpAsync(ApplicationUser user,string emailOrPhone, string otp)
        {
            //var user = await _userManager.FindByEmailAsync(emailOrPhone);
            //if (user == null)
            //    throw new Exception("User not found");

            var otpRecords = await _genericOtp.GetAsync(
                filter: x =>
                    x.ApplicationUserId == user.Id &&
                    !x.IsUsed &&
                    x.ExpirationTime > DateTime.UtcNow &&
                    x.Code == otp,
                includes: null,
                tracked: true
            );

            var otpRecord = otpRecords.OrderByDescending(x => x.CreatedAt).FirstOrDefault();

            if (otpRecord == null)
                throw new Exception("Invalid OTP");

            otpRecord.IsUsed = true;
            await _genericOtp.CommitAsync();

            return otpRecord;
        }

        //public async Task<bool> VerifyOtpAsync(VerifyOtpDto verifyOtpDto)
        //{
        //    try
        //    {
        //        await VerifyAndGetOtpAsync(verifyOtpDto.EmailOrPhone, verifyOtpDto.Otp);
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        public async Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            var user = await _userManager.FindByEmailAsync(resetPasswordDto.Email);
            if (user == null)
                throw new Exception("User not found");

            await VerifyAndGetOtpAsync(user,resetPasswordDto.Email, resetPasswordDto.Otp);

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, token, resetPasswordDto.NewPassword);
            if (!result.Succeeded)
                throw new Exception(result.Errors.First().Description);
        }

        public async Task<AuthResultDto> GoogleLoginAsync( GoogleLoginDto googleLoginDto)
        {
               var payload = await GoogleJsonWebSignature.ValidateAsync(
                googleLoginDto.IdToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] {_googleClientId }
                });

            var email = payload.Email;
            var name = payload.Name;

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user);

                if (!result.Succeeded)
                    throw new Exception("Google registration failed");

                await _genericUserProfile.CreateAsync(new UserProfile
                {
                    ApplicationUserId = user.Id,
                    FullName = name,
                    Email = email,
                    IsActive = true
                });
            }

            var token = await _tokenService.CreateTokenAsync(user,_userManager);

            return new AuthResultDto
            {
                Token = token,
                Email = email,
                Name = name
            };
        }
    }


}
        
   
