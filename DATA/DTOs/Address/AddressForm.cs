namespace Deli.DATA.DTOs
{

    public class AddressForm 
    {
        public string? Name { get; set; }
        public string? FullAddress { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public Guid? GovernorateId { get; set; }

    }
}
