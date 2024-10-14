namespace Deli.DATA.DTOs
{

    public class AppsettingsForm 
    {
        public string? Twitterlink { get; set; }
        public string? Instalink { get; set; }
        public string? Facebooklink { get; set; }
        public string? Linkedinlink { get; set; }
        public string? Tiktoklink { get; set; }
        public string DeliPhoneNumber { get; set; }
        public string DeliEmail { get; set; }
        public string DeliAddress { get; set; }= "";
        public string? DeliArAddress { get; set; }= "";
        public string? EnWelcomeEmailSubject { get; set; }
        public string? EnWelcomeEmailBody { get; set; }
        public string? ArWelcomeEmailSubject { get; set; }
        public string? ArWelcomeEmailBody { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public decimal OtherGovernorateDeliveryPrice { get; set; }
        public decimal SameGovernorateDeliveryPrice { get; set; }
    }
}
