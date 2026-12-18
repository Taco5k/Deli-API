using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using AutoMapper;
using Deli;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

public class EmailService

{
    private readonly IRepositoryWrapper _repositoryWrapper;
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IRepositoryWrapper repositoryWrapper, IConfiguration config, ILogger<EmailService> logger)
    {
        _repositoryWrapper = repositoryWrapper;
        _config = config;
        _logger = logger;
    }
   
  
    public async Task SendEmail(string? toEmail, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(_config["Smtp:Host"]) || string.IsNullOrWhiteSpace(_config["Smtp:From"]))
        {
            _logger.LogWarning("SMTP is not configured, skipping email \"{Subject}\" to {Email}", subject, toEmail);
            return;
        }

        var smtpClient = new SmtpClient(_config["Smtp:Host"])
        {
            Port = int.Parse(_config["Smtp:Port"] ?? "587"),
            Credentials = new NetworkCredential(_config["Smtp:Username"], _config["Smtp:Password"]),
            EnableSsl = true,
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_config["Smtp:From"]!),
            Subject = subject,
            Body = body,
            IsBodyHtml = true,
        };
        mailMessage.To.Add(toEmail);

        await smtpClient.SendMailAsync(mailMessage);
    }
  
    public async Task<bool> SendEmailForCreatedOrder(string toEmail, Order order, string addressName)
{
    var appSettings = await _repositoryWrapper.Appsettings.GetAll();
    var appsetting = appSettings.data.FirstOrDefault();
    var subject = "Order Created";

    // HTML body for the email
    var emailBody = $@"
    <html>
    <body style='font-family: Arial, sans-serif;'>
        <div style='direction: rtl; text-align: right;'>
            <p>مرحباً {order.FullName}،</p>
            <p>شكراً لطلبك من Deli:</p>
            <p><strong>رقم طلبك:</strong> {order.OrderNumber}</p>
            <p><strong>تم وضع الطلب بتاريخ:</strong> {order.CreationDate.ToString()}</p>

            <p><strong>معلومات الشحن:</strong></p>
            <p>{order.FullName}<br />{addressName}<br />
            <span style='direction: ltr;'>{order.PhoneNumber}</span></p>

            <p>يمكنك التحقق من حالة الطلب وتفاصيله من خلال تسجيل الدخول إلى حسابك.</p>

            <p>إذا كان لديك أي استفسار حول طلبك، يمكنك مراسلتنا عبر البريد الإلكتروني 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
             أو الاتصال بنا على <span style='unicode-bidi: bidi-override; direction: ltr;'>{appsetting.DeliPhoneNumber}</span>.</p>

            <p>شكراً لك،<br />Deli</p>
        </div>

        <hr />

        <div style='direction: ltr; text-align: left;'>
            <p>Hello {order.FullName},</p>
            <p>Thank you for your order from Deli:</p>
            <p><strong>Your Order #:</strong> {order.OrderNumber}</p>
            <p><strong>Placed on:</strong> {order.CreationDate.ToString()}</p>

            <p><strong>Shipping info:</strong></p>
            <p>{order.FullName}<br />{addressName}<br />{order.PhoneNumber}</p>

            <p>You can check the status and the details of your order by logging into your account.</p>

            <p>If you have any questions about your order, you can email us at 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
            or call us at {appsetting.DeliPhoneNumber}.</p>

            <p>Thank you,<br />Deli</p>
        </div>
    </body>
    </html>
    ";

    await SendEmail(toEmail, subject, emailBody);
    return true;
}
    public async Task<bool> SendEmailForRejectedOrder(string toEmail, Order order, string addressName)
    {
        var appSettings = await _repositoryWrapper.Appsettings.GetAll();
        var appsetting = appSettings.data.FirstOrDefault();
        var subject = "Order Rejected";

        var emailBody = $@"
    <html>
    <body style='font-family: Arial, sans-serif;'>
        <div style='direction: rtl; text-align: right;'>
            <p>مرحباً {order.FullName}،</p>
            <p>نأسف لإبلاغك أن طلبك رقم {order.OrderNumber} قد تم رفضه.</p>

            <p>إذا كان لديك أي استفسار، يمكنك مراسلتنا عبر البريد الإلكتروني 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
             أو الاتصال بنا على <span style='unicode-bidi: bidi-override; direction: ltr;'>{appsetting.DeliPhoneNumber}</span>.</p>

            <p>شكراً لك،<br />Deli</p>
        </div>

        <hr />

        <div style='direction: ltr; text-align: left;'>
            <p>Hello {order.FullName},</p>
            <p>We regret to inform you that your order #{order.OrderNumber} has been rejected.</p>

            <p>If you have any questions, you can email us at 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
            or call us at {appsetting.DeliPhoneNumber}.</p>

            <p>Thank you,<br />Deli</p>
        </div>
    </body>
    </html>
    ";

        await SendEmail(toEmail, subject, emailBody);
        return true;
    }
    public async Task<bool> SendEmailForOrderDelivering(string toEmail, Order order, string addressName)
    {
        var appSettings = await _repositoryWrapper.Appsettings.GetAll();
        var appsetting = appSettings.data.FirstOrDefault();
        var subject = "Order Delivering";

        var emailBody = $@"
    <html>
    <body style='font-family: Arial, sans-serif;'>
        <div style='direction: rtl; text-align: right;'>
            <p>مرحباً {order.FullName}،</p>
            <p>طلبك رقم {order.OrderNumber} في الطريق إليك ويتم تسليمه.</p>

            <p>معلومات الشحن:</p>
            <p>{order.FullName}<br />{addressName}<br />
            <span style='direction: ltr;'>{order.PhoneNumber}</span></p>

            <p>إذا كان لديك أي استفسار، يمكنك مراسلتنا عبر البريد الإلكتروني 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
             أو الاتصال بنا على <span style='unicode-bidi: bidi-override; direction: ltr;'>{appsetting.DeliPhoneNumber}</span>.</p>

            <p>شكراً لك،<br />Deli</p>
        </div>

        <hr />

        <div style='direction: ltr; text-align: left;'>
            <p>Hello {order.FullName},</p>
            <p>Your order #{order.OrderNumber} is on its way to you and is being delivered.</p>

            <p>Shipping info:</p>
            <p>{order.FullName}<br />{addressName}<br />{order.PhoneNumber}</p>

            <p>If you have any questions, you can email us at 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
            or call us at {appsetting.DeliPhoneNumber}.</p>

            <p>Thank you,<br />Deli</p>
        </div>
    </body>
    </html>
    ";

        await SendEmail(toEmail, subject, emailBody);
        return true;
    }
    public async Task<bool> SendEmailForCompletedOrder(string toEmail, Order order, string addressName)
    {
        var appSettings = await _repositoryWrapper.Appsettings.GetAll();
        var appsetting = appSettings.data.FirstOrDefault();
        var subject = "Order Completed";

        var emailBody = $@"
    <html>
    <body style='font-family: Arial, sans-serif;'>
        <div style='direction: rtl; text-align: right;'>
            <p>مرحباً {order.FullName}،</p>
            <p>نشكرك على طلبك. تم تسليم طلبك رقم {order.OrderNumber} بنجاح.</p>

            <p>إذا كان لديك أي استفسار حول طلبك، يمكنك مراسلتنا عبر البريد الإلكتروني 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
             أو الاتصال بنا على <span style='unicode-bidi: bidi-override; direction: ltr;'>{appsetting.DeliPhoneNumber}</span>.</p>

            <p>شكراً لك،<br />Deli</p>
        </div>

        <hr />

        <div style='direction: ltr; text-align: left;'>
            <p>Hello {order.FullName},</p>
            <p>Thank you for your order. Your order #{order.OrderNumber} has been successfully delivered.</p>

            <p>If you have any questions about your order, you can email us at 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
            or call us at {appsetting.DeliPhoneNumber}.</p>

            <p>Thank you,<br />Deli</p>
        </div>
    </body>
    </html>
    ";

        await SendEmail(toEmail, subject, emailBody);
        return true;
    }
public async Task<bool> SendEmailForAcceptedOrder(string toEmail, Order order, string addressName)
{
    var appSettings = await _repositoryWrapper.Appsettings.GetAll();
    var appsetting = appSettings.data.FirstOrDefault();
    var subject = "Order Accepted";

    var emailBody = $@"
    <html>
    <body style='font-family: Arial, sans-serif;'>
        <div style='direction: rtl; text-align: right;'>
            <p>مرحباً {order.FullName}،</p>
            <p>تم قبول طلبك رقم {order.OrderNumber} من Deli.</p>
            <p><strong>تم وضع الطلب بتاريخ:</strong> {order.CreationDate.ToString()}</p>

            <p><strong>معلومات الشحن:</strong></p>
            <p>{order.FullName}<br />{addressName}<br />
            <span style='direction: ltr;'>{order.PhoneNumber}</span></p>

            <p>يمكنك التحقق من حالة الطلب وتفاصيله من خلال تسجيل الدخول إلى حسابك.</p>

            <p>إذا كان لديك أي استفسار حول طلبك، يمكنك مراسلتنا عبر البريد الإلكتروني 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
             أو الاتصال بنا على <span style='unicode-bidi: bidi-override; direction: ltr;'>{appsetting.DeliPhoneNumber}</span>.</p>

            <p>شكراً لك،<br />Deli</p>
        </div>

        <hr />

        <div style='direction: ltr; text-align: left;'>
            <p>Hello {order.FullName},</p>
            <p>Your order #{order.OrderNumber} has been accepted by Deli.</p>
            <p><strong>Placed on:</strong> {order.CreationDate.ToString()}</p>

            <p><strong>Shipping info:</strong></p>
            <p>{order.FullName}<br />{addressName}<br />{order.PhoneNumber}</p>

            <p>You can check the status and details of your order by logging into your account.</p>

            <p>If you have any questions about your order, you can email us at 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
            or call us at {appsetting.DeliPhoneNumber}.</p>

            <p>Thank you,<br />Deli</p>
        </div>
    </body>
    </html>
    ";

    await SendEmail(toEmail, subject, emailBody);
    return true;
}
public async Task<bool> SendPasswordResetEmailWithOTP(string toEmail, string fullName, string otpCode)
{
    var appSettings = await _repositoryWrapper.Appsettings.GetAll();
    var appsetting = appSettings.data.FirstOrDefault();
    var subject = "Password Reset Request";

    var emailBody = $@"
    <html>
    <body style='font-family: Arial, sans-serif;'>
        <div style='direction: rtl; text-align: right;'>
            <p>مرحباً {fullName}،</p>
            <p>لقد تلقينا طلبًا لإعادة تعيين كلمة المرور الخاصة بك في Deli.</p>
            <p><strong>رمز التحقق (OTP) الخاص بك هو:</strong> {otpCode}</p>
            <p>يرجى إدخال هذا الرمز في التطبيق لإعادة تعيين كلمة المرور الخاصة بك.</p>
            
            <p>إذا لم تطلب إعادة تعيين كلمة المرور، يمكنك تجاهل هذا البريد الإلكتروني.</p>

            <p>إذا كان لديك أي استفسار، يمكنك مراسلتنا عبر البريد الإلكتروني 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
   أو الاتصال بنا على <span style='unicode-bidi: bidi-override; direction: ltr;'>{appsetting.DeliPhoneNumber}</span>.</p>
            <p>شكراً لك،<br />Deli</p>
        </div>

        <hr />

        <div style='direction: ltr; text-align: left;'>
            <p>Hello {fullName},</p>
            <p>We received a request to reset your password at Deli.</p>
            <p><strong>Your One-Time Password (OTP) is:</strong> {otpCode}</p>
            <p>Please enter this code in the app to reset your password.</p>

            <p>If you did not request a password reset, you can safely ignore this email.</p>

            <p>If you have any questions, feel free to contact us at 
            <a href='mailto:{appsetting.DeliEmail}'>{appsetting.DeliEmail}</a> 
            or call us at {appsetting.DeliPhoneNumber}.</p>

            <p>Thank you,<br />Deli</p>
        </div>
    </body>
    </html>
    ";

    await SendEmail(toEmail, subject, emailBody);
    return true;
}

}