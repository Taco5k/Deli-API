using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Deli.DATA.DTOs.User;
using Deli.Entities;
using Deli.Extensions;
using Deli.Interface;
using Microsoft.IdentityModel.Tokens;

namespace Deli.Services;

public class TokenService : ITokenService
{
    private readonly SymmetricSecurityKey _key;

    public TokenService(IConfiguration config)
    {
        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["TokenKey"]));
    }

    //public string CreateToken(UserDto user, Role role)
    public string CreateToken(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
         //   new(ClaimTypes.Role, user.StaticRole.ToString())
        };
        if (user.RoleId != null && user.RoleId != Guid.Empty)
            claims.Add(new Claim("DynamicRoleId", user.RoleId.ToString()));

        var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.Now.AddDays(30),
            SigningCredentials = creds
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }
}