namespace Deli.DATA.DTOs
{

    public class AddressDto :BaseDto<Guid>
    {
        public string? Name { get; set; }
        public string? FullAddress { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public Guid? GovernorateId { get; set; }
        public string? GovernorateName { get; set; } 
        public Guid? StateId { get; set; }
        public string? StateName { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
