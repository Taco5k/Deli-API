using Deli.Controllers;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.User;
using Deli.Services;
using Deli.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Deli.DATA.DTOs.User;
using Deli.Entities;
using Deli.Helpers;
using Deli.Helpers.OneSignal;
using Deli.Services;
using Deli.Utils;
using Tweetinvi.Models;

namespace Deli.Controllers;
[ServiceFilter(typeof(AuthorizeActionFilter))]

public class UsersController : BaseController{
    private readonly IUserService _userService;

    
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }
    [AllowAnonymous]
    [HttpGet("/api/Users/{id}")]
    public async Task<ActionResult> GetById(Guid id) => OkObject(await _userService.GetUserById(id,Language));

    [HttpPut("/api/Users/{id}")]
    public async Task<ActionResult> Update(UpdateUserForm updateUserForm, Guid id) =>
        Ok(await _userService.UpdateUser(updateUserForm, id,Language));

    [HttpDelete("/api/Users/{id}")]
    public async Task<ActionResult> Delete(Guid id) => Ok(await _userService.DeleteUser(id,Language));

    [AllowAnonymous]
    [HttpGet("/api/Users")]
    public async Task<ActionResult<Respons<UserDto>>> GetAll([FromQuery] UserFilter filter) =>
        Ok(await _userService.GetAll(filter,Language), filter.PageNumber, filter.PageSize);
   // [HttpPost("AddAddressToUser/{addressId}")]
   // public async Task<ActionResult> AddAddressToUser( Guid addressId) =>
     //   Ok(await _userService.AddAddressToUser(Id, addressId,Language));
     
    [HttpGet("/api/MyProfile")]
    public async Task<ActionResult> GetMyProfile() => OkObject(await _userService.GetMyProfile(Id,Language));
    [HttpPost("sendNotification")]
    public async Task<ActionResult> SendNotification(string title, string description, string to)
    {
        var notification = new Notification
        {
            Title = title,
            Description = description,
            Date = DateTime.Now,
            CreatedAt = DateTime.Now
        };
        var result = OneSignal.SendNoitications(notification, to);
        return Ok(result);
    }
    [HttpPost("createDelivery")]
    public async Task<ActionResult> CreateDelivery(DeliveryGuyForm createDeliveryForm) =>
        Ok(await _userService.CreateDelivery(createDeliveryForm,Language));
   
        
    
    
    
}