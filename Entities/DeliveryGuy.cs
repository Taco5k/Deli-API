namespace Deli.Entities
{
    public class DeliveryGuy : BaseEntity<Guid>
    {
            public string? FullName { get; set; }
            public string? PhoneNumber { get; set; }
            public string? Image { get; set; }
            public List<Transfer>? Transfer { get; set; }
            public Guid? VehicleId { get; set; }
            public Vehicle? Vehicle { get; set; }
            
            
    }
}
