using System.ComponentModel.DataAnnotations.Schema;

namespace Deli.Entities
{
    public class Address : BaseEntity<Guid>
    {
        public Governorate? Governorate { get; set; }
        public Guid? GovernorateId { get; set; }
        public string? PhoneNumber { get; set; }
        public Guid? StateId { get; set; }
        public State? State { get; set; }
        public AppUser? User { get; set; }
        [ForeignKey(nameof(UserId))]
        public Guid? UserId { get; set; }
        
        public string? Name { get; set; }
        public string? FullAddress { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
