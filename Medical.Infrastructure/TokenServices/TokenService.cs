using AutoMapper.Configuration;
using Medical.Domain.Identity;
using Medical.Domain.ITokenServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace Medical.Infrastructure.TokenServices
{
    public class TokenService : ITokenService
    {
        private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;
        public TokenService(Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _configuration = configuration; 
        }
        public async Task<string> CreateTokenAsync(ApplicationUser user, UserManager<ApplicationUser> userManager)
        {
            var AuthClaim = new List<Claim>()
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.GivenName,user.UserName),
                new Claim(ClaimTypes.NameIdentifier,user.Id)
            };
            var securtykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var Roles = await userManager.GetRolesAsync(user);
            foreach (var item in Roles)
                AuthClaim.Add(new Claim(ClaimTypes.Role, item));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                expires: DateTime.Now.AddMinutes(120),
                claims: AuthClaim,
                signingCredentials: new SigningCredentials(securtykey, SecurityAlgorithms.HmacSha256Signature)
                );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
