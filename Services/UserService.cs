using AutoMapper;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.User;
using Deli.DATA.GenericDataUpdate;
using Deli.DATA.User;
using Deli.Entities;
using Deli.Interface;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using OneSignalApi.Model;
using Deli.Repository;
using Google.Apis.Auth;

namespace Deli.Services
{
    public interface IUserService
    {
        Task<(UserDto? user, string? error)> LoginForDelivery(DeliveryLoginForm form, string language);
        Task<(UserDto? user, string? error)> Login(LoginForm loginForm, string language);
        Task<(AppUser? user, string? error)> DeleteUser(Guid id, string language);
        Task<(UserDto? UserDto, string? error)> CreateAdmin(CreateAdminForm registerForm, string language);
        Task<(UserDto? UserDto, string? error)> Register(RegisterForm registerForm, string language);
        Task<(AppUser? user, string? error)> UpdateUser(UpdateUserForm updateUserForm, Guid id, string language);

        Task<(UserDto? user, string? error)> GetUserById(Guid id, string language);


        Task<(List<UserDto>? user, int? totalCount, string? error)> GetAll(UserFilter filter, string language);
        Task<(UserDto? user, string? error)> GetMyProfile(Guid id, string language);
        Task<(UserDto? user, string? error)> OTPverification(string? email, string? otp, string language);
        Task<(UserDto? user, string? error)> AddAddressToUser(Guid userId, Guid addressId, string language);
        Task<(NewsSubscribedUser? newssubscribeduser, string? error)> SubscribeToNews(Guid userId,string email, string language);
        Task<(NewsSubscribedUser? newssubscribeduser, string? error)> UnSubscribeToNews(Guid userId,string email, string language);
        Task<(EmailSendingResultDto emailSendingResultDto , string? error)> SendEmailToAllSubscribedUsers( string subject, string body,string language,Guid SenderId);
        Task<(UserDto? user , string? error)> SignInWithGoogle(string idToken, string language);
        Task<(EmailSendingResultDto emailSendingResultDto , string? error)> SendEmailToAllUsers( string subject, string body,string language);
        Task<(object obj,string? error)> RequestResetPassword(string email, string language);
        Task<(UserDto user, string error)> ResetPassword(string email, string OTP, string newPassword, string language);
        Task<(UserDto user, string error)> UpdatePassword(UpdatePasswordForm form,Guid UserId,string Language);
        Task<(UserDto? user, string? error)> CreateDelivery(DeliveryForm form, string language);
        Task<(UserDto? user, string? error)> UpdateDelivery(Guid id, DeliveryGuyUpdate update, string language);
        Task<(UserDto? user, string? error)> PayFinancialStatement (Guid deliveryId, decimal amount, string language,Guid userId);
        Task<(object obj, string? error)> ResendOTP(string email, string language);
        Task<(object obj,string? error)> RequestResetPasswordForDelivery(string phone, string language);
        Task<(object obj,string? error)> CheckResetPasswordOtpDelivery(string phone, string OTP, string language);
        Task<(UserDto user, string error)> ResetPasswordDelivery(string phone, string OTP, string newPassword, string language);
        Task<(object obj, string? error)> ResendOTPDelivery(string phoneNumber, string language);



    }

    public class UserService : IUserService
    {
        private readonly IRepositoryWrapper _repositoryWrapper;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        private readonly GoogleTokenInfo _googleTokenInfo;
        private readonly EmailService _emailService;
        private readonly bool _skipEmailOtp;


        public UserService(IRepositoryWrapper repositoryWrapper, IMapper mapper, ITokenService tokenService , GoogleTokenInfo googleServices, EmailService emailService, IConfiguration config)
        {
            // Demo deployments have no SMTP, so new accounts are activated without the email OTP
            _skipEmailOtp = config.GetValue<bool>("Auth:SkipEmailOtp");
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
            _tokenService = tokenService;
            _googleTokenInfo = googleServices;
            _emailService = emailService;
        }
        public async Task<(UserDto? user, string? error)> LoginForDelivery(DeliveryLoginForm form, string language)
        {
            var user = await _repositoryWrapper.User.Get(e => e.PhoneNumber == form.PhoneNumber);
            if (user == null)
                return (null, ErrorResponseException.GenerateLocalizedResponse("error in either PhoneNumber or password", "خطأ في رقم الهاتف او الرقم السري", language));

            if (!BCrypt.Net.BCrypt.Verify(form.Password, user.Password))
                return (null,  ErrorResponseException.GenerateLocalizedResponse("error in either PhoneNumber or password", "خطأ في رقم الهاتف او الرقم السري", language));

            

            var dto = await _repositoryWrapper.User.Get<UserDto>(e => e.Id == user.Id);
            dto.Token = _tokenService.CreateToken(user);
            return (dto, null);
        }
       

        public async Task<(UserDto? user, string? error)> Login(LoginForm loginForm, string language)
        {

            var user = await _repositoryWrapper.User.Get(u => u.Email == loginForm.Email);
            if (user == null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Error in either email or password",
                        "خطأ في البريد الالكتروني او الرقم السري", language));
            if (!BCrypt.Net.BCrypt.Verify(loginForm.Password, user.Password))
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Error in either email or password",
                        "خطأ في البريد الالكتروني او الرقم السري", language));

            var userDto = _mapper.Map<UserDto>(user);
            if (user.OTPrequired == true)
            {
                userDto.Token = null;
                return (user != null ? userDto : null,
                    ErrorResponseException.GenerateLocalizedResponse("OTP required",
                        "الرجاء تأكيد الحساب من خلال ادخال الرمز المرسل الى البريد الالكتروني", language));
            }
            userDto.Token = _tokenService.CreateToken(user);
            var inventory = await _repositoryWrapper.Inventory.Get(i => i.Id == user.InventoryId);
            if(inventory!=null)
                ErrorResponseException.GenerateLocalizedResponse(inventory.Name, inventory.ArName, language);
            return (userDto, null);
        }

        public async Task<(AppUser? user, string? error)> DeleteUser(Guid id, string language)
        {
            var user = await _repositoryWrapper.User.Get(u => u.Id == id);
            if (user == null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير متوفر", language));
            await _repositoryWrapper.User.SoftDelete(id);
            if(user.VehicleId != null)
            {
                var vehicle = await _repositoryWrapper.Vehicle.Get(x => x.Id == user.VehicleId);
                vehicle.UserId = null;
                vehicle.User = null;
                vehicle.IsOwned = false;
                await _repositoryWrapper.Vehicle.Update(vehicle);
            }
            return (user, null);
        }

        public async Task<(UserDto? UserDto, string? error)> CreateAdmin(CreateAdminForm registerForm, string language)
        {
            var role = await _repositoryWrapper.Role.Get(r => r.Id == registerForm.RoleId);
            var user = await _repositoryWrapper.User.Get(u => u.Email == registerForm.Email);
            if (user != null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("User already exists", "المستخدم موجود بالفعل",
                        language));
            

            var newUser = new AppUser
            {
                Email = registerForm.Email,
                FullName = registerForm.FullName,
                Password = BCrypt.Net.BCrypt.HashPassword(registerForm.Password),
                OTPrequired = false,
               UserType = UserType.ADMIN,
                InventoryId = registerForm.InventoryId,
                OTP = GenerateOTP()
            };
            newUser.RoleId = role.Id;

            await _repositoryWrapper.User.CreateUser(newUser);


            var userDto = _mapper.Map<UserDto>(newUser);
            //userDto.Token = _tokenService.CreateToken(userDto, role);
            return (userDto, null);
        }

        public async Task<(UserDto? UserDto, string? error)> Register(RegisterForm registerForm, string language)
        {
            var user = await _repositoryWrapper.User.Get(u => u.Email == registerForm.Email);
            if (user != null && user.OTPrequired == false)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("User already exists", "المستخدم موجود بالفعل",
                        language));
            if (user != null && user.OTPrequired) await _repositoryWrapper.User.SoftDelete(user.Id);
            var Role = await _repositoryWrapper.Role.Get(r => r.Name == "User");

            var newUser = new AppUser
            {
                Email = registerForm.Email,
                FullName = registerForm.FullName,
                Password = BCrypt.Net.BCrypt.HashPassword(registerForm.Password),
                OTPrequired = !_skipEmailOtp,
                UserType = UserType.USER,
                RoleId = Role.Id,
                OTP = GenerateOTP(),
                OTPExpiration = DateTime.Now.AddMinutes(60)
                
            };




            await _repositoryWrapper.User.CreateUser(newUser);
            
            if (_skipEmailOtp)
                return (_mapper.Map<UserDto>(newUser), null);

            if(language!="ar")
                await _emailService.SendEmail(newUser.Email, 
                    "Your OTP for Deli Account Registration",
                    $"Dear {newUser.FullName},<br><br>Thank you for choosing Deli," +
                    " your trusted source for working equipment." +
                    " To complete your account registration," +
                    " please use the One-Time Password (OTP)" +
                    " provided below. This OTP is valid for a limited time," +
                    $" so be sure to enter it promptly.<br><br>Your OTP: {newUser.OTP}<br><br>If you did not request this registration," +
                    " please disregard this email.<br><br>We appreciate your business and look forward to serving you" +
                    ".<br>Best regards,<br>The Deli Team");
            else
            {
                await _emailService.SendEmail(newUser.Email, 
                    "رمز التحقق لتسجيل حسابك في دلي",
                    $"<div style='direction: rtl; text-align: right; font-family: Tahoma, Arial, sans-serif;'>" +
                    $"<p>عزيزي {newUser.FullName}،</p>" +
                    $"<p>شكراً لاختيارك  دلي، المصدر الموثوق للمعدات العملية.</p>" +
                    $"<p>لإكمال تسجيل حسابك، يرجى استخدام رمز التحقق الموجود أدناه.</p>" +
                    $"<p>هذا الرمز صالح لفترة محدودة، لذا يرجى إدخاله في أسرع وقت.</p>" +
                    $"<p><strong>رمز التحقق الخاص بك:</strong> {newUser.OTP}</p>" +
                    $"<p>إذا لم تطلب هذا التسجيل، يرجى تجاهل هذا البريد الإلكتروني.</p>" +
                    $"<p>نحن نقدر اختيارك ونتطلع لخدمتك.</p>" +
                    $"<p>مع تحيات،<br>فريق دلي</p>" +
                    $"</div>"
                );
            }
            var userDto = _mapper.Map<UserDto>(newUser);
            //userDto.Token = _tokenService.CreateToken(userDto, Role);
            return (userDto, null);
            
        }
    


    public async Task<(AppUser? user, string? error)> UpdateUser(UpdateUserForm updateUserForm, Guid id, string language)
        {
            
            var user = await _repositoryWrapper.User.Get(u => u.Id == id);
            var userRole= await _repositoryWrapper.Role.Get(r => r.Id == user.RoleId);
            if(userRole.Name=="User" && updateUserForm.InventoryId!=null)
                return (null,ErrorResponseException.GenerateLocalizedResponse("Only admins can have inventories", "فقط المشرفين يمكنهم امتلاك مخازن", language));
                
            if (user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير متوفر", language));


            user = _mapper.Map(updateUserForm, user);
            await _repositoryWrapper.User.Update(user);

            return (user, null);
        }

        public async Task<(UserDto? user, string? error)> GetUserById(Guid id, string language)
        {
            var userdto = await _repositoryWrapper.User.Get<UserDto>(u => u.Id == id);
            if (userdto == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير متوفر", language));
            var deliveryOrders = await _repositoryWrapper.Order.GetAll(o => o.DeliveryId == userdto.Id && o.OrderStatus == OrderStatus.Delivering);
            if(deliveryOrders.totalCount>0)   userdto.HasNoDeliveryOrders = false;
            return (userdto, null);
        }

        public async Task<(List<UserDto>? user, int? totalCount, string? error)> GetAll(UserFilter filter, string language)
        {

            var (users, totalCount) = await _repositoryWrapper.User.GetAll<UserDto>(
                x => (
                    (filter.FullName == null || x.FullName.Contains(filter.FullName)) &&
                    (filter.Email == null || x.Email.Contains(filter.Email)) &&
                    (filter.IsLocked == null || x.IsLocked.Equals(filter.IsLocked)) &&
                    (filter.UserType == null || x.UserType.Equals(filter.UserType)) &&
                    (filter.IsSubbedToNews == null || x.IsSubbedToNews.Equals(filter.IsSubbedToNews)) 
                ),
                filter.PageNumber, filter.PageSize);
            if (filter.SortBySuccessfulOrders == true)
            {
                users = users.OrderByDescending(u => u.SuccessfullOrders).ToList();
            }

            foreach (var user in users)
            {
                var originalInventory = await _repositoryWrapper.Inventory.Get(i => i.Id == user.InventoryId);
                if(originalInventory!=null)
                user.InventoryName=ErrorResponseException.GenerateLocalizedResponse(originalInventory.Name, originalInventory.ArName, language);
               var deliveryOrders = await _repositoryWrapper.Order.GetAll(o => o.DeliveryId == user.Id && o.OrderStatus == OrderStatus.Delivering);
               if(deliveryOrders.totalCount>0)   user.HasNoDeliveryOrders = false;
            }
            
          
            
            return (users, totalCount, null);
        }

        public async Task<(UserDto? user, string? error)> GetMyProfile(Guid id, string language)
        {
            var user = await _repositoryWrapper.User.Get<UserDto>(u => u.Id == id);
            if (user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير متوفر", language));
            var deliveryOrders = await _repositoryWrapper.Order.GetAll(o => o.DeliveryId == user.Id && o.OrderStatus == OrderStatus.Delivering);
            if(deliveryOrders.totalCount>0)   user.HasNoDeliveryOrders = false;
            return (user, null);
        }
        public async Task<(UserDto? user, string? error)> AddAddressToUser(Guid userId, Guid addressId, string language)
        {
            var user = await _repositoryWrapper.User.Get(u => u.Id == userId);
            if (user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير متوفر", language));
            var address = await _repositoryWrapper.Address.Get(a => a.Id == addressId);
            if (address == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Address not found", "العنوان غير متوفر", language));
            address.UserId = userId;
            await _repositoryWrapper.User.Update(user, user.Id);
            return (_mapper.Map<UserDto>(user), null);
        }
        

       public async Task<(UserDto? user, string? error)> OTPverification(string? email, string? otp, string language)
        {
            
            var user = await _repositoryWrapper.User.Get(u =>u.Email == email);
            if(user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("error in either email or otp", "خطأ في البريد الالكتروني او الرمز", language));
            if(user.OTPExpiration<DateTime.Now) return (null, ErrorResponseException.GenerateLocalizedResponse("OTP expired", "انتهت صلاحية الرمز", language));
            if (user.OTP == otp)
            {
                user.OTP = null;
                user.OTPrequired = false;
                user = await _repositoryWrapper.User.Update(user, user.Id);
                var userdto = _mapper.Map<UserDto>(user);
                userdto.Token = _tokenService.CreateToken(user);
                var appsettings = await _repositoryWrapper.Appsettings.GetAll();
                var appsetting=appsettings.data.FirstOrDefault();
                string? subject;
                string? body;
                if(language!="ar")
                {
                     subject = appsetting.EnWelcomeEmailSubject;
                     body = appsetting.EnWelcomeEmailBody;
                }
                else
                {
                     subject = appsetting.ArWelcomeEmailSubject;
                     body = appsetting.ArWelcomeEmailBody;
                }

                await _emailService.SendEmail(user.Email, subject, body);
                return (userdto, null);
            }

            
            return (null, ErrorResponseException.GenerateLocalizedResponse("error in either email or otp", "خطأ في البريد الالكتروني او الرمز", language));
        }
       public async Task<(NewsSubscribedUser? newssubscribeduser, string? error)> SubscribeToNews(Guid userId,string email, string language)
        {
            var user = await _repositoryWrapper.User.Get(u => u.Id == userId);
            if (user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير متوفر", language));
            var checknewsSubscribedUser = await _repositoryWrapper.NewsSubscribedUser.Get(u => u.UserId == userId);
            if (checknewsSubscribedUser != null) return (null, ErrorResponseException.GenerateLocalizedResponse("User already subscribed", "المستخدم مشترك بالفعل", language));
            checknewsSubscribedUser = await _repositoryWrapper.NewsSubscribedUser.Get(u => u.Email == email);            var newsSubscribedUser = new NewsSubscribedUser
            {
                UserId = userId,
                Email = email
            };
            await _repositoryWrapper.NewsSubscribedUser.Add(newsSubscribedUser);
            user.IsSubbedToNews = true;
            user.SubbedEmail = email;
            await _repositoryWrapper.User.Update(user, user.Id);
            return (newsSubscribedUser, null);
        }
       public async Task<(NewsSubscribedUser? newssubscribeduser, string? error)> UnSubscribeToNews(Guid userId,string email, string language)
        {
            var user = await _repositoryWrapper.User.Get(u => u.Id == userId);
            if (user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير متوفر", language));
            var newsSubscribedUser = await _repositoryWrapper.NewsSubscribedUser.Get(u => u.UserId == userId && u.Email == email);
            if (newsSubscribedUser == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not subscribed", "المستخدم غير مشترك", language));
            await _repositoryWrapper.NewsSubscribedUser.SoftDelete(newsSubscribedUser.Id);
            user.IsSubbedToNews = false;
            user.SubbedEmail = null;
            await _repositoryWrapper.User.Update(user, user.Id);
            return (newsSubscribedUser, null);
        }

       public async Task<(EmailSendingResultDto emailSendingResultDto , string? error)> SendEmailToAllSubscribedUsers( string subject, string body,string language,Guid SenderId)
        {
            var newsSubscribedUsers = await _repositoryWrapper.NewsSubscribedUser.GetAll();
            if (newsSubscribedUsers.totalCount == 0) return (null, ErrorResponseException.GenerateLocalizedResponse("No subscribed users", "لا يوجد مستخدمين مشتركين", language));
            foreach (var newsSubscribedUser in newsSubscribedUsers.data)
            {
                await _emailService.SendEmail(newsSubscribedUser.Email, subject, body);
            }
            await _repositoryWrapper.Email.Add(new Email
            {
                Body = body,
                Subject = subject,
                SenderId = SenderId,
            });
            
            return( new EmailSendingResultDto
            {
                Subject = subject,
                Body = body,
                NumOfUsersSentTo = newsSubscribedUsers.totalCount,
            }, null);
        }
       public async Task<(EmailSendingResultDto emailSendingResultDto , string? error)> SendEmailToAllUsers( string subject, string body,string language)
       {
           var users = await _repositoryWrapper.User.GetAll();
           if (users.totalCount == 0) return (null, ErrorResponseException.GenerateLocalizedResponse("No subscribed users", "لا يوجد مستخدمين مشتركين", language));
           foreach (var user in users.data)
           {
               await _emailService.SendEmail(user.Email, subject, body);
           }
           return( new EmailSendingResultDto
           {
               Subject = subject,
               Body = body,
               NumOfUsersSentTo = users.totalCount,
           }, null);
       }
      



        public string? GenerateOTP() 
        {
             var otp = System.Security.Cryptography.RandomNumberGenerator.GetInt32(10000, 100000).ToString();
            

            return otp;
        }
        
        public async Task<(object obj,string? error)> RequestResetPassword(string email, string language)
        {
            var user = await _repositoryWrapper.User.Get(e => e.Email == email);
            if(user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجود", language));
            user.ResetPasswordToken = GenerateOTP();
            user.ResetPasswordExpiration = DateTime.Now.AddMinutes(60);
            await _emailService.SendPasswordResetEmailWithOTP(user.Email,user.FullName , user.ResetPasswordToken);
            await _repositoryWrapper.User.Update(user, user.Id);
            return ( new{ Message=ErrorResponseException.GenerateLocalizedResponse("OTP sent successfully", "تم إرسال الرمز بنجاح", language)}, null);
        }
        public async Task<(UserDto user, string error)> ResetPassword(string email, string OTP, string newPassword, string language)
        {
            var user = await _repositoryWrapper.User.Get(e => e.Email == email);
            if(user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("either email or otp is incorrect", "البريد الالكتروني او الرمز غير صحيح", language));
            
            if (user.ResetPasswordToken != OTP) return (null, ErrorResponseException.GenerateLocalizedResponse("either email or otp is incorrect", "البريد الالكتروني او الرمز غير صحيح", language));
            if (user.ResetPasswordExpiration < DateTime.Now) return (null, ErrorResponseException.GenerateLocalizedResponse("OTP expired", "انتهت صلاحية الرمز", language));
            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.ResetPasswordToken = null;
            await _repositoryWrapper.User.Update(user, user.Id);
            return (_mapper.Map<UserDto>(user), null);
        }
        public async Task<(UserDto user, string error)> UpdatePassword(UpdatePasswordForm form,Guid UserId,string Language)
        {
            var user = await _repositoryWrapper.User.Get(e => e.Id == UserId);
            if (user == null)
            {
                return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجود", Language));
            }

            if (!BCrypt.Net.BCrypt.Verify(form.OldPassword, user.Password))
            {
                return (null, ErrorResponseException.GenerateLocalizedResponse("Old password is incorrect", "الرقم السري القديم غير صحيح", Language));
            }

            var hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(form.NewPassword);

            user.Password = hashedNewPassword;
            await _repositoryWrapper.User.Update(user, user.Id);

            var dto = await _repositoryWrapper.User.Get<UserDto>(e => e.Id == user.Id);
            return (dto, null);
        }

        public async Task<(UserDto? user , string? error)> SignInWithGoogle(string idToken, string language)
        {
            var accessToken = idToken;
            var (userInfo,error)= await _googleTokenInfo.GetUserInfoAsync(accessToken);
            if (error != null)
            {
                return (null, error);
            }
            var user = await _repositoryWrapper.User.Get(u => u.Email == userInfo.Email);
            if (user == null)
            {   
                var Role = await _repositoryWrapper.Role.Get(r => r.Name == "User");
                user = new AppUser
                {
                    Email = userInfo.Email,
                    FullName = userInfo.FullName,
                    Image = userInfo.PictureUrl,
                    OTPrequired = false,
                    UserType = UserType.USER,
                    
                    RoleId = Role.Id,
                };
                await _repositoryWrapper.User.CreateUser(user);
            }
            var userDto = _mapper.Map<UserDto>(user);
            userDto.Token = _tokenService.CreateToken(user);
            return (userDto, null);

        }
        public async Task<(UserDto? user, string? error)> CreateDelivery(DeliveryForm form, string language)
        {
          var vehicle =   await _repositoryWrapper.Vehicle.Get(e => e.Id == form.VehicleId);
          if(vehicle == null)
              return (null,ErrorResponseException.GenerateLocalizedResponse("Vehicle not found", "المركبة غير متوفرة",language));
            var userexist = await _repositoryWrapper.User.Get(u => u.PhoneNumber == form.PhoneNumber);
            if (userexist != null)
                return (null,ErrorResponseException.GenerateLocalizedResponse("User already exists", "المستخدم موجود بالفعل", language));
            
            
            var user = _mapper.Map<AppUser>(form);
            user.Password = BCrypt.Net.BCrypt.HashPassword(form.Password);
            user.UserType = UserType.DELIVERY;
            user.OTPrequired = false;
            var Role = await _repositoryWrapper.Role.Get(r => r.Name == "Delivery");
            user.RoleId = Role.Id;
            await _repositoryWrapper.User.Add(user);
            vehicle.UserId = user.Id;
            await _repositoryWrapper.Vehicle.Update(vehicle);
            var dto = await _repositoryWrapper.User.Get<UserDto>(e => e.Id == user.Id);
            var wallet = new Wallet
            {
                WalletName = user.FullName,
                WalletOwnerId = user.Id,
                Balance = 0,
                walletType = WalletType.Delivery
                
            };
            await _repositoryWrapper.Wallet.Add(wallet);
            return (dto, null);
        }
        public async Task<(UserDto? user, string? error)> UpdateDelivery(Guid id, DeliveryGuyUpdate update, string language)
        {
            var delivery = await _repositoryWrapper.User.Get(e => e.Id == id && !e.Deleted);
            if (delivery == null)
                return (null,ErrorResponseException.GenerateLocalizedResponse("Delivery not found", "المندوب غير متوفر", language));
            
            _mapper.Map(update,delivery);
            await _repositoryWrapper.User.Update(delivery);

            var dto = await _repositoryWrapper.User.Get<UserDto>(e => e.Id == id);
            return (dto, null);
        }
            //catch (Exception)
           // {
            //    // The token could not be validated
            //    return (null,ErrorResponseException.GenerateLocalizedResponse("Invalid token", "الرمز غير صالح", language));
           // }
            public async Task<(UserDto? user, string? error)> PayFinancialStatement (Guid deliveryId, decimal amount, string language,Guid userId)
           {
               var user= await _repositoryWrapper.User.Get(e => e.Id == userId);
                if(user==null)
                     return (null,ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير متوفر", language));
                var inventory = await _repositoryWrapper.Inventory.Get(e => e.Id == user.InventoryId);
                if(inventory == null)
                     return (null,ErrorResponseException.GenerateLocalizedResponse("Inventory not found", "المخزن غير متوفر", language));
                var InventoryWallet = await _repositoryWrapper.Wallet.Get(e => e.WalletOwnerId == inventory.Id);
                if(InventoryWallet == null)
                     return (null,ErrorResponseException.GenerateLocalizedResponse("Wallet not found", "المحفظة غير متوفرة", language));
               var wallet = await _repositoryWrapper.Wallet.Get(e => e.WalletOwnerId == deliveryId);
                if (wallet == null)
                     return (null,ErrorResponseException.GenerateLocalizedResponse("Wallet not found", "المحفظة غير متوفرة", language));
                if(wallet.Balance<amount)  //todo check if this is needed
                    return (null,ErrorResponseException.GenerateLocalizedResponse("Insufficient balance", "الرصيد غير كافي", language));
                wallet.Balance -= amount;
               InventoryWallet.Balance += amount;
                await _repositoryWrapper.Wallet.Update(wallet);
                await _repositoryWrapper.Wallet.Update(InventoryWallet);
                var transaction = new Transaction
                {
                    Amount = amount,
                    TransactionType = TransactionType.FromDelegatorToInventory,
                    FromWalletId = wallet.Id,
                    ToWalletId = InventoryWallet.Id,
                    CreationDate = DateTime.Now,
                    Description = $"Payment for {user.FullName} financial statement"
                };
                await _repositoryWrapper.Transaction.Add(transaction);
                var dto = await _repositoryWrapper.User.Get<UserDto>(e => e.Id == deliveryId);
                
                return (dto, null);
                
           }
           public async Task<(object obj, string? error)> ResendOTP(string email, string language)
           {
               var user = await _repositoryWrapper.User.Get(e => e.Email == email);
               if(user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجود", language));
               if(user.OTPrequired == false) return (null, ErrorResponseException.GenerateLocalizedResponse("User already verified", "المستخدم مفعل بالفعل", language));
               if(language!="ar")
                   await _emailService.SendEmail(user.Email, 
                       "Your OTP for Deli Account Registration",
                       $"Dear {user.FullName},<br><br>Thank you for choosing Deli," +
                       " your trusted source for working equipment." +
                       " To complete your account registration," +
                       " please use the One-Time Password (OTP)" +
                       " provided below. This OTP is valid for a limited time," +
                       $" so be sure to enter it promptly.<br><br>Your OTP: {user.OTP}<br><br>If you did not request this registration," +
                       " please disregard this email.<br><br>We appreciate your business and look forward to serving you" +
                       ".<br>Best regards,<br>The Deli Team");
               else
               {
                   await _emailService.SendEmail(user.Email, 
                       "رمز التحقق لتسجيل حسابك في دلي",
                       $"<div style='direction: rtl; text-align: right; font-family: Tahoma, Arial, sans-serif;'>" +
                       $"<p>عزيزي {user.FullName}،</p>" +
                       $"<p>شكراً لاختيارك  دلي، المصدر الموثوق للمعدات العملية.</p>" +
                       $"<p>لإكمال تسجيل حسابك، يرجى استخدام رمز التحقق الموجود أدناه.</p>" +
                       $"<p>هذا الرمز صالح لفترة محدودة، لذا يرجى إدخاله في أسرع وقت.</p>" +
                       $"<p><strong>رمز التحقق الخاص بك:</strong> {user.OTP}</p>" +
                       $"<p>إذا لم تطلب هذا التسجيل، يرجى تجاهل هذا البريد الإلكتروني.</p>" +
                       $"<p>نحن نقدر اختيارك ونتطلع لخدمتك.</p>" +
                       $"<p>مع تحيات،<br>فريق دلي</p>" +
                       $"</div>"
                   );
               }
               return ( new{ Message=ErrorResponseException.GenerateLocalizedResponse("OTP sent successfully", "تم إرسال الرمز بنجاح", language)}, null);
           }
           public async Task<(object obj,string? error)> RequestResetPasswordForDelivery(string phone, string language)
           {
               var user = await _repositoryWrapper.User.Get(e => e.PhoneNumber == phone);
               if(user == null ||user.UserType!=UserType.DELIVERY) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجود", language));
              
               user.ResetPasswordToken = GenerateOTP();
               user.ResetPasswordExpiration = DateTime.Now.AddMinutes(10);
               await _repositoryWrapper.User.Update(user, user.Id);
               return ( new{ Message=ErrorResponseException.GenerateLocalizedResponse("OTP sent successfully", "تم إرسال الرمز بنجاح", language)}, null);
           }
        
           public async Task<(UserDto user, string error)> ResetPasswordDelivery(string phone, string OTP, string newPassword, string language)
           {
               var user = await _repositoryWrapper.User.Get(e => e.PhoneNumber == phone);
                if(user == null||user.UserType!=UserType.DELIVERY) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in either phone number or OTP", "خطأ في رقم الهاتف أو الرمز", language));
            
               if (user.ResetPasswordToken != OTP) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in either phone number or OTP", "خطأ في رقم الهاتف أو الرمز", language));
               if (user.ResetPasswordExpiration < DateTime.Now) return (null, ErrorResponseException.GenerateLocalizedResponse("OTP is expired", "انتهى صلاحية الرمز", language));
               user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
               user.ResetPasswordToken = null;
               await _repositoryWrapper.User.Update(user);
               return (_mapper.Map<UserDto>(user), null);
           }
           public async Task<(object obj, string? error)> CheckResetPasswordOtpDelivery(string phone, string OTP, string language)
           { 
               var user = await _repositoryWrapper.User.Get(e => e.PhoneNumber == phone);
               if (user == null||user.UserType!=UserType.DELIVERY) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in either phone number or OTP", "خطأ في رقم الهاتف أو الرمز", language));
               if(user.ResetPasswordExpiration < DateTime.Now) return (null, ErrorResponseException.GenerateLocalizedResponse("OTP is expired", "انتهى صلاحية الرمز", language));
               if (user.ResetPasswordToken != OTP) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in either phone number or OTP", "خطأ في رقم الهاتف أو الرمز", language));
               return (new { Message=ErrorResponseException.GenerateLocalizedResponse("OTP is correct", "الرمز صحيح", language)}, null);
           }
           public async Task<(object obj, string? error)> ResendOTPDelivery(string phoneNumber, string language)
           {
               var user = await _repositoryWrapper.User.Get(e => e.PhoneNumber == phoneNumber);
                if(user == null||user.UserType!=UserType.DELIVERY) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجود", language));
               
                   user.ResetPasswordToken = GenerateOTP();
                   user.ResetPasswordExpiration = DateTime.Now.AddMinutes(10);
                   await _repositoryWrapper.User.Update(user, user.Id);
                   return (new { Message=ErrorResponseException.GenerateLocalizedResponse("OTP sent successfully", "تم إرسال الرمز بنجاح", language)}, null);
                   
           }
        }

    }
