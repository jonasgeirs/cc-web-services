using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Cryptocop.Software.API.Models.Dtos;
using Cryptocop.Software.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Cryptocop.Software.API.Services.Implementations;

public class TokenService : ITokenService
{
    private readonly string _signingKey;
    private readonly string _validAuthority;
    private readonly string _validAudience;

    public TokenService(IConfiguration configuration)
    {
        var tokenAuthenticationConfigurationSection = configuration.GetSection("TokenAuthentication");
        _signingKey = tokenAuthenticationConfigurationSection.GetValue<string>("SigningKey") ?? "";
        _validAuthority = tokenAuthenticationConfigurationSection.GetValue<string>("Authority") ?? "";
        _validAudience = tokenAuthenticationConfigurationSection.GetValue<string>("Audience") ?? "";
    }
    public async Task<string> GenerateJwtTokenAsync(UserDto user)
    {
        var claims = new List<Claim>
        {
            new Claim("Email", user.Email),
            new Claim("FullName", user.FullName),
            new Claim("TokenId", user.TokenId.ToString()),
        };

        var claimsIdentity = new ClaimsIdentity(claims, JwtBearerDefaults.AuthenticationScheme);
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_signingKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            _validAuthority,
            _validAudience,
            claimsPrincipal.Claims,
            expires: DateTime.Now.AddMinutes(30),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}