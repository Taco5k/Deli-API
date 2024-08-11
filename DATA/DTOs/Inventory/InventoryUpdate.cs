namespace Deli.DATA.DTOs
{

    public class InventoryUpdate
    {
        public string? Name { get; set; }
        public string? ArName { get; set; }
        public Guid? GovernorateId { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
