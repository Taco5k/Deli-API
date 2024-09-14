using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class DeliveryGuyDto :BaseEntity<Guid>
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Image { get; set; }
        public Guid? VehicleId { get; set; }
        public VehicleDto? Vehicle { get; set; }
    }
}
