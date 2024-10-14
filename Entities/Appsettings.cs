namespace Deli.Entities
{
    public class Appsettings : BaseEntity<Guid>
    {
        public string? Twitterlink { get; set; } = "";
        public string? Instalink { get; set; } = "";
        public string? Facebooklink { get; set; }= "";
        public string? Linkedinlink { get; set; }= "";
        public string? Tiktoklink { get; set; }= "";
        public string DeliPhoneNumber { get; set; }= "";
        public string DeliEmail { get; set; }= "";
        public string DeliAddress { get; set; }= "";
        public string? DeliArAddress { get; set; }= "";
        public double? Latitude { get; set; }= 0;
        public double? Longitude { get; set; }= 0;
        public decimal OtherGovernorateDeliveryPrice { get; set; } = 8000;
        public decimal SameGovernorateDeliveryPrice { get; set; } = 5000;
        public string? EnWelcomeEmailSubject { get; set; }= "Welcome to Deli!";
        public string? EnWelcomeEmailBody { get; set; }
            = " $\"<div style='direction: ltr; text-align: left; font-family:" +
              " Tahoma, Arial, sans-serif;'>\" +\n    $\"<p>Dear {newUser.FullName},</p>\" +\n" +
              "    $\"<p>Welcome to Deli, your trusted partner for working equipment!</p>\" +\n " +
              "   $\"<p>We are thrilled to have you on board. Explore our wide range of products tailored to meet your needs.</p>\" +\n " +
              "   $\"<p>If you have any questions or need assistance, don't hesitate to reach out. We're here to help.</p>\" +\n " +
              "   $\"<p>Thank you for choosing Deli. We look forward to serving you!</p>\" +\n    $\"<p>Best regards,<br>The Deli Team</p>\" +\n    $\"</div>\"";
        
        public string? ArWelcomeEmailSubject { get; set; }= "مرحبًا بك في دلي!";
        public string? ArWelcomeEmailBody { get; set; }
            = "  $\"<div style='direction: rtl; text-align: right; font-family:" + " Tahoma, Arial, sans-serif;'>\" +\n" +
              "    $\"<p>عزيزي/عزيزتي {newUser.FullName}،</p>\" +\n" +
              "    $\"<p>مرحب\u064bا بك في دلي، شريكك الموثوق للمعدات العملية!</p>\" +\n" +
              "    $\"<p>نحن سعداء بانضمامك إلينا. استكشف مجموعة واسعة من المنتجات التي تلبي احتياجاتك.</p>\" +\n" +
              "    $\"<p>إذا كانت لديك أي استفسارات أو تحتاج إلى مساعدة، لا تتردد في التواصل معنا. نحن هنا لخدمتك.</p>\" +\n " +
              "   $\"<p>شكر\u064bا لاختيارك دلي. نتطلع لخدمتك!</p>\" +\n    $\"<p>مع تحيات،<br>فريق دلي</p>\" +\n    $\"</div>\"";
        public bool IsOrdersLocked { get; set; } = false;
    }
}
