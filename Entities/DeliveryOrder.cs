using Deli.Entities;
using Microsoft.EntityFrameworkCore;

namespace Deli.Entities
{
    public class DeliveryOrder : BaseEntity<Guid>
    {
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public AppUser Delivery { get; set; }
        public Guid DeliveryId { get; set; }

        [DeleteBehavior(DeleteBehavior.Cascade)]
        public Order Order { get; set; }
        public Guid OrderId { get; set; }
    }
}
