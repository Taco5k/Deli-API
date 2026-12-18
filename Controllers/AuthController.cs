
using Deli.Controllers;
using Deli.DATA;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.User;
using Deli.DATA.User;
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
        [Authorize]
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
        [AllowAnonymous]
        [HttpPost("/api/LoginForDelivery")]
        public async Task<ActionResult> LoginForDelivery(DeliveryLoginForm loginForm) =>
            Ok(await _userService.LoginForDelivery(loginForm, Language));
        [Authorize]
        [HttpPost("/api/createDelivery")]
        public async Task<ActionResult> CreateDelivery(DeliveryForm createDeliveryForm) =>
            Ok(await _userService.CreateDelivery(createDeliveryForm,Language));
        [AllowAnonymous]
        [HttpPost("/api/SubscribeToNews/{email}")]
        public async Task<ActionResult> SubscribeToNews(string email) => Ok(await _userService.SubscribeToNews(Id,email,Language));
        [Authorize]
        [HttpPost("/api/UnSubscribeToNews{email}")]
        public async Task<ActionResult> UnSubscribeToNews(string email) => Ok(await _userService.UnSubscribeToNews(Id,email,Language));
        [Authorize]
        [HttpPost("/api/SendEmailToAllSubscribedUsers")]
        public async Task<ActionResult> SendEmailToSubscribedToNewsUsers([FromBody] SendEmailForm email) =>
            Ok(await _userService.SendEmailToAllSubscribedUsers(email.Subject, email.Body, Language,Id)); 
        // [Authorize]
        // [HttpPost("/api/SendEmailToAllUsers")]
        // public async Task<ActionResult> SendEmailToAllUsers([FromBody] SendEmailForm email) =>
        //     Ok(await _userService.SendEmailToAllUsers(email.Subject, email.Body, Language));

        [AllowAnonymous]
        [HttpPost("OTPverification")]
        public async Task<ActionResult> OTPverification(string email, string otp) =>
            Ok(await _userService.OTPverification(email, otp,Language));
        [AllowAnonymous]
        [HttpPost("SignInWithGoogle/{idToken}")]
        public async Task<ActionResult> SignInWithGoogle(string idToken) =>
            Ok(await _userService.SignInWithGoogle(idToken,Language));
        [AllowAnonymous]
        [HttpPost("RequestPasswordReset/{Email}")]
        public async Task<ActionResult> RequestPasswordReset(string Email) =>
            Ok(await _userService.RequestResetPassword(Email,Language));
        [AllowAnonymous]
        [HttpPut("ResetPassword/{Email}/{OTP}")]
        public async Task<ActionResult> ResetPassword(string Email, string OTP, [FromBody] ResetPasswordForm form) =>
            Ok(await _userService.ResetPassword(Email, OTP, form.NewPassword,Language));
        [Authorize]
        [HttpPut("UpdatePassword")]
        [ProducesResponseType(200)]
        public async Task<ActionResult<UserDto>> UpdatePassword([FromBody] UpdatePasswordForm form)
        {
            return Ok(await _userService.UpdatePassword(form, Id,Language));
        }
        [AllowAnonymous]
        [HttpPost("ResendOTP/{Email}")]
        public async Task<ActionResult> ResendOTP(string Email) =>
            Ok(await _userService.ResendOTP(Email,Language));
        
        [AllowAnonymous]
        [HttpPost("RequestPasswordResetForDelivery/{PhoneNumber}")]
        public async Task<ActionResult> RequestPasswordResetForDelivery(string PhoneNumber) =>
            Ok(await _userService.RequestResetPasswordForDelivery(PhoneNumber,Language));
        [AllowAnonymous]
        [HttpPost("ResendOTPForDelivery/{PhoneNumber}")]
        public async Task<ActionResult> ResendOTPForDelivery(string PhoneNumber) =>
            Ok(await _userService.ResendOTPDelivery(PhoneNumber,Language));

        /// <summary>
        /// Resets the password for the specified phone number.
        /// </summary>
        /// <remarks>
        /// Required Static Roles: None
        /// 
        /// This endpoint resets the password for the specified phone number using the provided OTP and new password.
        /// </remarks>
        /// <returns>A task that represents the asynchronous operation. The task result contains an ActionResult.</returns>
        [AllowAnonymous]
        [HttpPost("CheckResetPasswordOTPForDelivery/{PhoneNumber}/{OTP}")]
        public async Task<ActionResult> CheckResetPasswordOTPForDelivery(string PhoneNumber, string OTP) =>
            Ok(await _userService.CheckResetPasswordOtpDelivery(PhoneNumber, OTP,Language));
        [AllowAnonymous]
        [HttpPut("ResetPasswordForDelivery/{PhoneNumber}/{OTP}")]
        public async Task<ActionResult> ResetPasswordForDelivery(string PhoneNumber, string OTP, [FromBody] ResetPasswordForm form) =>
            Ok(await _userService.ResetPasswordDelivery(PhoneNumber, OTP, form.NewPassword,Language));
    }
}//
