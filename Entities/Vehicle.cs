using System.ComponentModel.DataAnnotations.Schema;
using Deli.Entities;
using Microsoft.EntityFrameworkCore;

namespace Deli.Entities
{
    public class Vehicle : BaseEntity<Guid>
    {
        [DeleteBehavior(DeleteBehavior.SetNull)]
        public Governorate? Governorate { get; set; }
        public Guid? GovernorateId { get; set; }


        public string? Number { get; set; }
        public string? Model { get; set; }
        public string? ChassicNumber { get; set; }
        public string? Color { get; set; }
        [ForeignKey(nameof(UserId))]
        public Guid? UserId { get; set; }
        public AppUser? User { get; set; }
        public Guid? DeliveryGuyId { get; set; }
        public DeliveryGuy? DeliveryGuy { get; set; }
        public bool IsOwned { get; set; }
    }

}
