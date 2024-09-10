using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class TransferForm 
    {
       public List<OrderItemForm> ItemOrders { get; set; }
       public Guid? ToInventoryId { get; set; }
       public Guid? FromInventoryId { get; set; }
        public Priority Priority { get; set; }
        public string? Note { get; set; }
        public List<Guid>? OrderIds { get; set; }
    }
}
