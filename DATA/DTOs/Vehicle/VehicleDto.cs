namespace Deli.DATA.DTOs
{
    public class VehicleDto : BaseDto<Guid>
    {
        public Guid? GovernorateId { get; set; }
        public string? GovernorateName { get; set; }
    
        public string? Number { get; set; }
        public string? Model { get; set; }
        public string? ChassicNumber { get; set; }
        public string? Color { get; set; }
    }
}
