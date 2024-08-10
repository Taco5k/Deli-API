namespace Deli.Entities
{
    public class Appsettings : BaseEntity<Guid>
    {
        public string? Twitterlink { get; set; } = "";
        public string? Instalink { get; set; } = "";
        public string? Facebooklink { get; set; }= "";
        public string? Linkedinlink { get; set; }= "";
        public string DeliPhoneNumber { get; set; }= "";
        public string DeliEmail { get; set; }= "";
        public string DeliAddress { get; set; }= "";
        public string? DeliArAddress { get; set; }= "";
        public int? Latitude { get; set; }= 0;
        public int? Longitude { get; set; }= 0;
        public decimal OtherGovernorateDeliveryPrice { get; set; } = 8000;
        public decimal SameGovernorateDeliveryPrice { get; set; } = 5000;
    }
}
