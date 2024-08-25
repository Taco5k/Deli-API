
using Deli.Controllers;
using Deli.DATA;
using Deli.DATA.DTOs.User;
using Deli.Helpers;
using Deli.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Deli.Controllers{

    [ServiceFilter(typeof(AuthorizeActionFilter))]
    public class AuthController : BaseController{
        private readonly IUserService _userService;

        public AuthController(IUserService userService) {
            _userService = userService;
        }

        [HttpPost("/api/CreateAdmin")]
        public async Task<ActionResult> CreateAdmin(CreateAdminForm registerForm) =>
            Ok(await _userService.CreateAdmin(registerForm, Language));
        [AllowAnonymous]
        [HttpPost("/api/Register")]
        public async Task<ActionResult> Register(RegisterForm registerForm) =>
            Ok(await _userService.Register(registerForm, Language));
        [AllowAnonymous]
        [HttpPost("/api/Login")]
        public async Task<ActionResult> Login(LoginForm loginForm) => Ok(await _userService.Login(loginForm, Language));
        
        [HttpPost("/api/SubscribeToNews/{email}")]
        public async Task<ActionResult> SubscribeToNews(string email) => Ok(await _userService.SubscribeToNews(Id,email,Language));
        [HttpPost("/api/UnSubscribeToNews{email}")]
        public async Task<ActionResult> UnSubscribeToNews(string email) => Ok(await _userService.UnSubscribeToNews(Id,email,Language));
        
        [HttpPost("/api/SendEmailToAllSubscribedUsers")]
        public async Task<ActionResult> SendEmailToSubscribedToNewsUsers(string subject, string body) =>
            Ok(await _userService.SendEmailToAllSubscribedUsers(subject, body, Language)); 
        [HttpPost("/api/SendEmailToAllUsers")]
        public async Task<ActionResult> SendEmailToAllUsers(string subject, string body) =>
            Ok(await _userService.SendEmailToAllUsers(subject, body, Language));
        [AllowAnonymous]
        [HttpPost("login-facebook")]
        public async Task<IActionResult> LoginWithFacebook(FacebookLoginDto facebookLoginDto)
        {
            var (user, error) = await _userService.LoginWithFacebook(facebookLoginDto.FacebookId, facebookLoginDto.AccessToken, "en");
            if (error != null)
            {
                return BadRequest(error);
            }
            return Ok(user);
        }
        [AllowAnonymous]
        [HttpPost("OTPverification")]
        public async Task<ActionResult> OTPverification(string email, string otp) =>
            Ok(await _userService.OTPverification(email, otp,Language));
        [AllowAnonymous]
        [HttpPost("SignInWithGoogle/{idToken}")]
        public async Task<ActionResult> SignInWithGoogle(string idToken) =>
            Ok(await _userService.SignInWithGoogle(idToken,Language));
    }
}