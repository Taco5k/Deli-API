
using Deli.DATA.DTOs.User;
using Deli.Entities;
using OneSignalApi.Model;

namespace Deli.Interface;

public interface ITokenService
{
    string CreateToken(AppUser user);
}