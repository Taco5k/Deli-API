using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class TransferDto : BaseDto<Guid>
    {
        public List<OrderItemTransferDto> ItemOrders { get; set; }
        public Priority Priority { get; set; }
        public string? Note { get; set; }
        public Guid? ToInventoryId { get; set; }
        public string? ToInventoryName { get; set; }
        public Guid? FromInventoryId { get; set; }
        public string? FromInventoryName { get; set; }
        public Guid? UserId { get; set; }
        public TransferStatus Status { get; set; }
        public Guid? DeliveryGuyId { get; set; }
    }
}
