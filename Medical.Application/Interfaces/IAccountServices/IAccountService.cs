using Medical.Application.DTOs.AccountData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Interfaces.IAccountServices
{
    public interface IAccountService
    {

          Task<UserDTO> RegisterAsync(RegisterDTO registerDTO);
          Task<LoginResultDTO> LoginAsync(LoginDTO dto);
          Task SendOtpAsync(ForgotPasswordDto forgotPasswordDto);
          Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
          Task<AuthResultDto> GoogleLoginAsync(GoogleLoginDto googleLoginDto);


    }
}
