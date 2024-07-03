
using Deli.DATA.DTOs.User;
using Deli.Entities;

namespace Deli.Interface;

public interface ITokenService
{
    string CreateToken(UserDto user, Role role);
}