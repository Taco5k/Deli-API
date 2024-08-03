using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class TransferDto
    {
        List<OrderItemForm> ItemOrders { get; set; }
        Priority Priority { get; set; }
        public string? Note { get; set; }
        public Guid? ToInventoryId { get; set; }
        public Guid? FromInventoryId { get; set; }
        public Guid? UserId { get; set; }
        public TransferStatus Status { get; set; }
    }
}
